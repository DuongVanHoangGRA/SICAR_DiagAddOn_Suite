using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using SICAR_DiagAddOn.Data;

namespace SICAR_DiagAddOn.Communication
{
    /// <summary>
    /// Reconstructs cls_tcp.cls + kom_Sub_Init.bas + kom_Sub_Read.bas + kom_Sub_Write.bas:
    /// Implements the 512-byte PLC send/receive telegram protocol (DB997 COMM_HMI_DATA_DB / DB979 COMM_HMI_BUFFER_DB)
    /// with the 15-byte Bedienfeld (bf) / SPS (sps) header defined in lp_hmi.mdb [Kommunikation].
    /// </summary>
    public sealed class PlcTelegramConfig
    {
        public int HeaderLengthBytes { get; set; } = 15;
        public int SendDbNumber { get; set; } = 997;
        public int SendBufferLength { get; set; } = 512;
        public int ReceiveDbNumber { get; set; } = 997;
        public int ReceiveBufferLength { get; set; } = 512;

        public static PlcTelegramConfig FromDatabase(IEnumerable<PlcCommParameter> parameters, bool useTiaNumbering = true)
        {
            var cfg = new PlcTelegramConfig();
            if (parameters == null) return cfg;

            var map = parameters.ToDictionary(p => p.Name, p => useTiaNumbering ? p.S7TiaValue : p.S7ClassicValue, StringComparer.OrdinalIgnoreCase);
            if (map.TryGetValue("bf_H_Len_bei_Info_als_Byte", out string hLen) && int.TryParse(hLen, out int hl))
                cfg.HeaderLengthBytes = hl;
            if (map.TryGetValue("Sendpuf_DB", out string sDb) && int.TryParse(sDb, out int sdb))
                cfg.SendDbNumber = sdb;
            if (map.TryGetValue("Sendpuf_Len", out string sLen) && int.TryParse(sLen, out int sl))
                cfg.SendBufferLength = sl;
            if (map.TryGetValue("Empfpuf_DB", out string rDb) && int.TryParse(rDb, out int rdb))
                cfg.ReceiveDbNumber = rdb;
            if (map.TryGetValue("Empfpuf_Len", out string rLen) && int.TryParse(rLen, out int rl))
                cfg.ReceiveBufferLength = rl;

            return cfg;
        }
    }

    public sealed class PlcTcpClient : IDisposable
    {
        private TcpClient _client;
        private NetworkStream _stream;
        public PlcTelegramConfig Config { get; }

        public bool IsConnected => _client != null && _client.Connected;

        public PlcTcpClient(PlcTelegramConfig config)
        {
            Config = config ?? new PlcTelegramConfig();
        }

        public void Connect(string host, int port, int timeoutMs = 2000)
        {
            Disconnect();
            _client = new TcpClient();
            IAsyncResult ar = _client.BeginConnect(host, port, null, null);
            if (!ar.AsyncWaitHandle.WaitOne(timeoutMs))
            {
                _client.Close();
                throw new TimeoutException($"Timeout connecting to PLC {host}:{port}");
            }
            _client.EndConnect(ar);
            _stream = _client.GetStream();
            _stream.ReadTimeout = timeoutMs;
            _stream.WriteTimeout = timeoutMs;
        }

        /// <summary>
        /// Builds and sends a 512-byte bf->sps request telegram (e.g. ReadDB990Info1, ReadSchrittkettenAnalyseDB995)
        /// and reads back the 512-byte sps->bf response telegram.
        /// </summary>
        public byte[] ExchangeTelegram(byte requestId, ushort targetDbNumber, ushort startOffset, byte[] payload = null)
        {
            if (!IsConnected)
                throw new InvalidOperationException("PLC TCP socket is not connected.");

            byte[] tx = new byte[Config.SendBufferLength];
            // 15-byte bf_sps header:
            // [0]: Telegram ID / Quell-Info, [1..2]: Target DB (BE), [3..4]: Offset (BE), [5..6]: Payload Len (BE), [7..14]: Header flags
            tx[0] = requestId;
            tx[1] = (byte)(targetDbNumber >> 8);
            tx[2] = (byte)(targetDbNumber & 0xFF);
            tx[3] = (byte)(startOffset >> 8);
            tx[4] = (byte)(startOffset & 0xFF);

            int pLen = payload != null ? Math.Min(payload.Length, tx.Length - Config.HeaderLengthBytes) : 0;
            tx[5] = (byte)(pLen >> 8);
            tx[6] = (byte)(pLen & 0xFF);
            tx[8] = (byte)Config.HeaderLengthBytes;

            if (pLen > 0)
                Buffer.BlockCopy(payload, 0, tx, Config.HeaderLengthBytes, pLen);

            _stream.Write(tx, 0, tx.Length);
            _stream.Flush();

            byte[] rx = new byte[Config.ReceiveBufferLength];
            int totalRead = 0;
            while (totalRead < rx.Length)
            {
                int n = _stream.Read(rx, totalRead, rx.Length - totalRead);
                if (n <= 0) throw new EndOfStreamException("PLC closed TCP connection prematurely.");
                totalRead += n;
            }
            return rx;
        }

        public void Disconnect()
        {
            try { _stream?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }
            _stream = null;
            _client = null;
        }

        public void Dispose() => Disconnect();
    }

    /// <summary>
    /// Built-in S7-1500 FB962 (COMM_HMI_DIAGADDON_FB) / DB997 loopback TCP simulator
    /// for offline HMI testing and automated integration tests.
    /// </summary>
    public sealed class PlcTcpLoopbackSimulator : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly Thread _worker;
        private volatile bool _running;
        public int Port { get; }
        public PlcTelegramConfig Config { get; }
        public ushort SimulatedActiveSequence { get; set; } = 1004; // ++ST010+Carriage
        public ushort SimulatedActiveStep { get; set; } = 12;

        public PlcTcpLoopbackSimulator(PlcTelegramConfig config = null)
        {
            Config = config ?? new PlcTelegramConfig();
            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            _running = true;
            _worker = new Thread(AcceptLoop) { IsBackground = true, Name = "FB962_PLC_Sim" };
            _worker.Start();
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    if (!_listener.Pending())
                    {
                        Thread.Sleep(15);
                        continue;
                    }
                    using (TcpClient client = _listener.AcceptTcpClient())
                    using (NetworkStream ns = client.GetStream())
                    {
                        byte[] rx = new byte[Config.SendBufferLength];
                        while (_running && client.Connected)
                        {
                            int read = 0;
                            while (read < rx.Length)
                            {
                                int n = ns.Read(rx, read, rx.Length - read);
                                if (n <= 0) return;
                                read += n;
                            }

                            byte reqId = rx[0];
                            ushort dbNo = (ushort)((rx[1] << 8) | rx[2]);
                            byte[] tx = new byte[Config.ReceiveBufferLength];
                            // Mirror sps header + simulated DB990 / DB995 / DB996 status payload
                            tx[0] = reqId;
                            tx[1] = rx[1];
                            tx[2] = rx[2];
                            tx[8] = (byte)Config.HeaderLengthBytes;
                            int h = Config.HeaderLengthBytes;
                            tx[h + 0] = (byte)(SimulatedActiveSequence >> 8);
                            tx[h + 1] = (byte)(SimulatedActiveSequence & 0xFF);
                            tx[h + 2] = (byte)(SimulatedActiveStep >> 8);
                            tx[h + 3] = (byte)(SimulatedActiveStep & 0xFF);
                            tx[h + 4] = (dbNo == 995 || dbNo == 996) ? (byte)0xA5 : (byte)0x01;

                            ns.Write(tx, 0, tx.Length);
                            ns.Flush();
                        }
                    }
                }
                catch
                {
                    if (!_running) break;
                }
            }
        }

        public void Dispose()
        {
            _running = false;
            try { _listener.Stop(); } catch { }
        }
    }
}
