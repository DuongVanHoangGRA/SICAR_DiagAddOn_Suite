# SICAR DiagAddOn Suite - Visual Studio Solution (V14.7.3)

Bộ Solution Visual Studio tái tạo và kiểm thử hai phần mềm chuẩn chẩn đoán **Siemens SICAR (`DiagAddOn` V14.7.3)** của dự án Body Shop `VF6NP`:

- **Solution:** `SICAR_DiagAddOn_Suite.sln` (Visual Studio Community / .NET Framework 4.8)

## Cấu trúc 3 Project trong Solution

1. **`DiagGen` (`DiagGen\DiagGen.csproj`)**
   - Dịch ngược và tái tạo 100% mã nguồn C# WinForms từ `DiagGen V14.7.3.0.exe` (gồm 28 tệp `.cs`, tài nguyên `.resx`, `DiagGen.DbDummy.xml`, bộ dịch mạch thang `XML2AWLSDF.cs` ~12,260 dòng và luồng chuyển đổi `FormMain.cs` ~9,720 dòng).
   - Đã nâng cấp `DiagGen\Resolver.cs` để tự động nhận diện đa phiên bản **TIA Portal Openness (V16, V17, V18, V19)** có sẵn trên máy thay vì bị khóa cứng ở V15.1.

2. **`SICAR_DiagAddOn` (`SICAR_DiagAddOn\SICAR_DiagAddOn.csproj` -> `SICAR_lp_cs.exe`)**
   - Tái tạo kiến trúc Runtime HMI chẩn đoán (x86 32-bit WinForms) từ bộ cài Inno Setup `SICAR_DiagAddOn V14.7.3.exe`.
   - Kèm theo đầy đủ 21 tệp tài nguyên gốc đã giải nén và xác thực **100% mã băm SHA-1** trong `RuntimeAssets\` (`S7Trans.dll`, `S7Symbolik.dll`, `lp_system.mdb`, `lp_hmi.mdb`, `File_management.mdb`, `lp_flex.bat/vbs`, cùng 3 trạm mẫu `application`, `sample`, `==RU=BSAC1_1`).
   - Gồm 5 phân hệ:
     - `Native\S7NativeInterop.cs`: Gọi trực tiếp (`__stdcall` P/Invoke) các hàm C++ gốc của `S7Trans.dll` và `S7Symbolik.dll`.
     - `Data\SicarDatabaseRepository.cs`: Truy vấn 5 CSDL Jet `.mdb` qua `Microsoft.Jet.OLEDB.4.0` (32-bit).
     - `Core\S7ProjectParser.cs`: Đọc `.ini`, `.sdf`, `.s7l` và đánh giá logic RLO (`VKE`) phát hiện điều kiện liên động bị thiếu (`IsMissingCondition`).
     - `Communication\PlcTcpTransport.cs`: Khung truyền TCP 512-byte (`DB997` / `DB979`, header 15-byte `bf`/`sps`) kèm bộ giả lập PLC Loopback `FB962`.
     - `Forms\Frm00Basis.cs`: Giao diện HMI công nghiệp đa tab + thanh phím mềm `F1..F12`.
   - Kèm kịch bản đóng gói bộ cài Inno Setup tái tạo tại `Installer\SICAR_DiagAddOn.iss`.

3. **`DiagAddOn.Tests` (`DiagAddOn.Tests\DiagAddOn.Tests.csproj`)**
   - Bộ kiểm thử tích hợp tự động (9 bài kiểm thử End-to-End cho cả `DiagGen` và `SICAR_DiagAddOn`).

## Hướng dẫn Build & Chạy Test

Mở `SICAR_DiagAddOn_Suite.sln` bằng **Visual Studio** (chọn cấu hình `Debug | x86` hoặc `Release | x86`), hoặc chạy bằng MSBuild trên PowerShell:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" .\SICAR_DiagAddOn_Suite.sln /p:Configuration=Release /p:Platform=x86
.\DiagAddOn.Tests\bin\Release\DiagAddOn.Tests.exe
```
