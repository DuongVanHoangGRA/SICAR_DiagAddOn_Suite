# Báo Cáo Đọc & Dịch Ngược Bộ Phần Mềm `DiagAddOn` (V14.7.3)

Tài liệu này trình bày kết quả giải nén nhị phân, dịch ngược mã máy / mã trung gian (MSIL & x86 VB6/C++) và tái tạo kiến trúc của 2 phần mềm trong thư mục `D:\1.Project\1.VinFast_HaiPhong\2.Body_Shop\6.VF6NP\DiagAddOn`:

1. **[DiagGen V14.7.3.0.exe](file:///D:/1.Project/1.VinFast_HaiPhong/2.Body_Shop/6.VF6NP/DiagAddOn/DiagGen%20V14.7.3.0.exe)** (`585,216` bytes) — Công cụ **Engineering Time** viết bằng **.NET Framework 4.x (VB.NET / C# WinForms)** kết hợp **Siemens TIA Portal Openness API V15.1+**.
2. **[SICAR_DiagAddOn V14.7.3.exe](file:///D:/1.Project/1.VinFast_HaiPhong/2.Body_Shop/6.VF6NP/DiagAddOn/SICAR_DiagAddOn%20V14.7.3.exe)** (`4,043,269` bytes) — Bộ cài **Inno Setup 6.0.0 (Unicode, nén LZMA2)** đóng gói **25 tệp thành phần** của hệ thống **Runtime HMI Diagnostics (`SICAR_LP_CS` / `SICAR_lp_cs.exe`)** chạy song song với *SIMATIC WinCC Runtime Advanced* dưới xưởng Body Shop.

---

## 1. Kiến Trúc Tổng Thể & Mối Quan Hệ Giữa Hai Phần Mềm

Hai tệp `.exe` này không phải hai phần mềm rời rạc mà là **hai nửa (Engineering ↔ Runtime)** của giải pháp chuẩn chẩn đoán lỗi dây chuyền hàn thân vỏ ô tô **Siemens SICAR (`SEQ_DIAG` / `DiagAddOn`)**:

```mermaid
flowchart LR
    subgraph ENG["1. Máy Trạm Kỹ Thuật (Engineering PC)"]
        TIA["Siemens TIA Portal<br/>(S7-1500 PLC + WinCC HMI)"]
        DG["DiagGen V14.7.3.0.exe<br/>(.NET 4.x + TIA Openness)"]
        TIA <-->|"1. Export SimaticML XML<br/>4. Import *.db & TextList"| DG
    end

    subgraph PKG["2. Gói Dữ Liệu Trung Gian"]
        S7L["<Station>.s7l<br/>(STL/AWL + IF_2..IF_12 + Keywords)"]
        SDF["<Station>.sdf<br/>(Bảng Symbol CSV)"]
        DG -->|"2. Biên dịch LAD/STL XML<br/>sang chuẩn STEP 7 Classic"| S7L
        DG -->|"3. Chuyển đổi PLC Tags"| SDF
    end

    subgraph HMI["3. Máy Tính Vận Hành Trạm (Shopfloor HMI PC)"]
        SICAR["SICAR_lp_cs.exe (VB6 Runtime)<br/>(từ bộ cài SICAR_DiagAddOn V14.7.3.exe)"]
        DLL1["S7Symbolik.dll (C++)"]
        DLL2["S7Trans.dll (C++ / MFC)"]
        MDB["5 CSDL Jet (.mdb)<br/>lp_system, lp_hmi, <Station>.mdb"]
        WINCC["SIMATIC WinCC<br/>Runtime Advanced"]
        PLC["PLC S7-1500<br/>(FB962 / DB979 / DB990..999)"]

        S7L --> DLL2
        SDF --> DLL1
        DLL1 --> SICAR
        DLL2 -->|"GenerateVKE (Tính RLO thiếu điều kiện)"| SICAR
        MDB <--> SICAR
        SICAR <-->|"TCP/IP Socket (cls_tcp / mswinsck.ocx)<br/>Buffer 512B qua DB997 / DB979"| PLC
        SICAR <-->|"LP_flex.bat / LP_flex.vbs<br/>Chuyển cửa sổ hiển thị"| WINCC
    end
```

> [!IMPORTANT]
> **Lý do tồn tại kiến trúc cầu nối này:** Nhân hiển thị chẩn đoán trực tuyến `SICAR_lp_cs.exe` cùng hai thư viện phân tích lệnh PLC (`S7Trans.dll`, `S7Symbolik.dll`) vốn được Siemens FFM phát triển từ thời **STEP 7 Classic V5.x** (đọc mã nguồn STL `.s7l` và bảng symbol `.sdf`). Khi chuyển lên **TIA Portal (S7-1500)** với định dạng XML và ngôn ngữ thang (LAD/KOP), Siemens xây dựng `DiagGen V14.7.3.0.exe` dùng TIA Openness để trích xuất XML từ TIA Portal, dịch ngược đồ thị mạng dây (Parts & Wires) của LAD sang lệnh STL cổ điển (`.s7l`/`.sdf`) cho `SICAR_lp_cs.exe` đọc, đồng thời sinh ngược các khối DB chẩn đoán (`DB955..DB958`, `DB995`, `DB996`) nạp lại vào TIA Portal.

---

## 2. Dịch Ngược Phần Mềm 1: `DiagGen V14.7.3.0.exe`

### 2.1. Thông tin nhị phân & Môi trường biên dịch
- **Định dạng PE:** 32-bit MSIL (`.NET Framework 4.x`, Windows GUI, không mã hóa/obfuscate).
- **Thông tin phiên bản:** `ProductName = DiagGen`, `FileVersion = 14.7.3.0`, `CompanyName = Siemens AG`, biên dịch ngày `2022-10-25`.
- **Thư viện tham chiếu chính:** `Siemens.Engineering (v15.1.0.0)`, `System.Xml`, `System.Windows.Forms`, `Microsoft.VisualBasic`.
- **Bản dịch ngược mã nguồn đã trích xuất:**
  - Bản tháo lắp MSIL đầy đủ (131,678 dòng): [DiagGen.il](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/decompiled_diaggen/DiagGen.il)
  - Tài nguyên XML mẫu tạo DB nhúng trong EXE: [res_DiagGen.DbDummy.xml](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/decompiled_diaggen/res_DiagGen.DbDummy.xml)
  - Bộ mã nguồn C# tái tạo từng phân hệ:
    - [Program.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/Program.cs)
    - [Resolver.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/Resolver.cs)
    - [HmiHelper.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/HmiHelper.cs)
    - [TIA2XML_And_Nodes.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/TIA2XML_And_Nodes.cs)
    - [FormMain_And_XML2AWLSDF_Pipeline.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/FormMain_And_XML2AWLSDF_Pipeline.cs)

### 2.2. Cấu trúc các Class và Thuật toán cốt lõi

| Class / Namespace | Vai trò & Logic dịch ngược chi tiết |
| :--- | :--- |
| `DiagGen.Program` | Điểm vào `Main(string[] args)`. Nếu truyền đường dẫn file project TIA qua tham số dòng lệnh `args[0]`, `FormMain_Shown` sẽ ẩn nút thủ công và tự động chạy `BackgroundWorkerExportTIA` (hỗ trợ chạy batch tự động). |
| `DiagGen.Resolver` | Đăng ký `AppDomain.AssemblyResolve`. Tự động dò Windows Registry (64-bit → Default → 32-bit) tại khóa `HKLM\SOFTWARE\Siemens\Automation\Openness\<Major.Minor>\PublicAPI\<BuildCuối>` để nạp động `Siemens.Engineering.dll` và `Siemens.Engineering.Hmi.dll`. |
| `DiagGen.TIA2XML` & `PlcExport.TreeNodes.*` | Kết nối vào tiến trình TIA Portal đang mở (`TiaPortal.GetProcesses()` → `Attach()`) hoặc mở project ngầm (`TiaPortalMode.WithoutUserInterface`). Duyệt cây thiết bị PLC để xuất Tag Tables (`<TagTable>.xml`), UDT (`<UDT>.xml`) và Blocks theo quy ước tên `{Loại}{Số:D4}_{Tên}.xml` (ví dụ: `FB1004_++ST010+Carriage.xml`, `DB0979_CommHMIBuffer_DB.xml`). Hàm `GenerateDBs()` đọc các file `*.db` đã sinh ra, nạp vào `PlcSoftware.ExternalSourceGroup.ExternalSources`, gọi `GenerateBlocksFromSource()` để biên dịch thành khối DB thực trong PLC rồi lưu project TIA. |
| `DiagGen.HmiHelper` | Tìm mọi thiết bị `HmiTarget` trong project TIA, tìm TextList có tên **`diagAddOnSequenceNames`**, xuất ra SimaticML XML, đọc file CSV danh sách chuỗi bước (`_Overview_FBs.csv`) để điền tên các Sequence từ `1..255` (nếu rỗng điền `"sequence <N>"`), sau đó `Import(..., ImportOptions.Override)` ngược vào HMI. |
| `DiagGen.FocusHelper` & `NativeMethods` | Luồng phụ P/Invoke `user32.dll` để đưa cửa sổ xác nhận quyền truy cập TIA Openness Firewall lên tiền cảnh (`FocusTia(int pid)`). |
| `DiagGen.FormMain` | Giao diện điều khiển chính và luồng biên dịch trung tâm `BackgroundWorkerConvert_DoWork` (kích thước mã IL ~57 KB). Chứa ánh xạ tên các khối chuẩn SICAR giữa Classic và TIA (`UDT998`=`typeMessage`, `UDT999`=`typeSeq`, `DB955..958`, `DB979`, `DB992`, `DB995`, `DB996`) cùng 5 `BackgroundWorker` xử lý bất đồng bộ. Có menu **Expert Mode** (mở khóa các tùy chọn chuyển đổi từng bước XML→SDF/AWL). |
| `DiagGen.XML2AWLSDF` | Bộ biên dịch SimaticML XML sang mã STEP 7 Classic (~74,000 dòng IL):<br/>• `Tags_XML2SDF` / `MakeSDFLine`: Tạo bảng symbol `.SDF` chuẩn CSV cố định độ rộng 80 ký tự.<br/>• `UDTXML2AWL`, `DB979XML2AWL`, `DB992XML2AWL`, `DB995XML2AWL`, `DB996XML2AWL`: Chuyển đổi cấu trúc dữ liệu.<br/>• `ReadXML_Network_LAD_CLASSIC` → `listAwlLines_LADClassic` → `AwlCode_LADCLASSIC`: Thuật toán phân tích đồ thị `Parts` (tiếp điểm, cuộn dây, cổng logic, khối MOVE/CMP/JMP) và `Wires` (`Powerrail`, `IdentCon`, `NameCon`, ngoặc nhánh OR/AND) trong XML mạch thang TIA Portal để phát sinh lại mã lệnh STL/AWL tương đương.<br/>• `Auswertung_Aufrufe_FC975_LADCLASSIC`: Phân tích đặc biệt các lời gọi `FC975` (`SK_CHECK_STEP_FC` - kiểm tra bước tuần tự) và `FC976` (`CHECK_ILOCK_FC`) để trích xuất điều kiện liên động và đồng bộ ngoài (`EXT_SYNC`). |

### 2.3. Cấu trúc tệp `.S7L` và các khối giao diện nội bộ (`DATA_BLOCK IF_2 .. IF_12`) do `DiagGen` sinh ra
Khi chạy chuyển đổi, `DiagGen` tạo ra 4 thư mục con (`\S7L`, `\DB`, `\CSV`, `\Info`). Tệp `<Project>.S7L` được đóng gói theo định dạng đặc tả riêng cho `SICAR_lp_cs.exe` gồm:
1. **Header 40 từ khóa (`KEYWORDs_for_DiagAddOn`)**: Định nghĩa tên biến giao tiếp (`typeMessage`, `typeSeq`, `branchDistributor`, `ilockManual`, `ilockAuto`, `limitManual`, `transAuto`, `twdRun`, `twaRun`, `setError`, `stepNplus1`...) và kích thước mảng `DB979ArrayGroesse`, `DB995ArrayGroesse`, `DB996ArrayGroesse`.
2. **Mã STL của UDT 998, UDT 999, các FB/FC chuỗi bước & thông báo**, kèm các FB tham chiếu chéo nhân tạo (`TITLE = Cross reference`).
3. **10 Khối dữ liệu đặc tả giao diện (`DATA_BLOCK IF_x`)**:
   - `IF_2`: Dữ liệu tham chiếu chéo (*Reference Data*).
   - `IF_3`: Dữ liệu PopUp tham chiếu chéo cho các toán hạng `FC975`/`FC976`.
   - `IF_5`: Tham chiếu chéo lồng nhau (*Cross reference in cross reference*).
   - `IF_6`: Cấu trúc phân nhánh chuỗi tuần tự (*Sequence cascades branches*).
   - `IF_7` & `IF_8`: Bảng ánh xạ byte phân tích chuỗi bước cho `DB995` và `DB996` (*SK-Analysis*).
   - `IF_9`: 44 cờ cấu hình tùy chọn của `DiagGen` (10 ngôn ngữ: Đức, Anh, Tây Ban Nha, Bồ Đào Nha, Ý, Flemish, Pháp, Ba Lan, Thổ Nhĩ Kỳ, Bulgaria; cờ PMC, `Seq_Category`, `EXT_SYNC`, `CrossRef`, `Textlist`).
   - `IF_10`, `IF_11`, `IF_12`: Từ điển symbol và chú thích mạng (Network Title / Comment) đa ngôn ngữ.

---

## 3. Dịch Ngược Phần Mềm 2: `SICAR_DiagAddOn V14.7.3.exe`

### 3.1. Giải nén cấu trúc bộ cài Inno Setup 6.0.0
- Phân tích bảng `TSetupLdrOffsetTable` tại offset `0x000AF524` trong PE cho thấy:
  - `0x00000000 .. 0x000B0200`: Stub khởi chạy `SetupLdr.e32` của Inno Setup 6.0.0 Unicode.
  - `0x000B0200 .. 0x00330FD4`: Luồng dữ liệu `Setup-1` chứa **25 tệp nén độc lập bằng thuật toán LZMA2** (từ điển 8 MB `prop=0x16`, có bộ lọc lệnh nhảy x86 `E8`/`E9` trên 6 tệp PE).
  - `0x00330FD4 .. 0x00332DD5`: Khối metadata `Setup.0` nén LZMA1 quy định thư mục cài đặt mặc định là **`{pf}\SICAR_LP_CS`**, tạo shortcut `SICAR_DiagAddOn`, cài đặt ngầm `Jet35sp3.exe /q`, đăng ký COM Server `SICAR_lp_cs.exe /RegServer` và đăng ký `mswinsck.ocx`.
- Toàn bộ 25 tệp đã được trích xuất sang: [extracted/](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/inno_unpack/extracted)
- Bản hồ sơ cấu trúc mã VB6 & khai báo DLL tái tạo: [SICAR_lp_cs_Decompiled_Structure.vb](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_SICAR_DiagAddOn/SICAR_lp_cs_Decompiled_Structure.vb)

### 3.2. Danh mục 25 tệp thành phần bên trong `SICAR_DiagAddOn V14.7.3.exe`

| Nhóm | Tệp tin trích xuất | Kích thước gốc | Chức năng kỹ thuật |
| :--- | :--- | ---: | :--- |
| **Thực thi chính** | `{app}\SICAR_lp_cs.exe` | 4,063,232 B | Ứng dụng Runtime HMI viết bằng **Visual Basic 6.0 (Native x86)**, `SIEMENS FFM`, v14.07.0003, chạy dưới dạng ActiveX EXE Server. |
| **Thư viện C++ S7** | `{app}\S7Trans.dll` | 1,511,509 B | Thư viện C++/MFC (v6.0.0.5) biên dịch mã STL `.s7l` và tính giá trị logic trực tuyến `GenerateVKE` (17 hàm xuất). |
| **Thư viện C++ S7** | `{app}\S7Symbolik.dll` | 53,248 B | Thư viện C++ (`Siemens A&D PT32`, v3.0.0.9) đọc bảng symbol `.sdf` và cấu trúc UDT/DB (3 hàm xuất). |
| **Script WinCC** | `{app}\lp_flex.bat` & `lp_flex.vbs` | 41 B / 141 B | Gọi `WshShell.AppActivate "SIMATIC WINCC Runtime Advanced"` để chuyển tiêu điểm màn hình từ DiagAddOn về lại WinCC Runtime. |
| **CSDL Hệ thống** | `{app}\lp_system.mdb` | 995,328 B | CSDL Jet chứa bảng `TexteSymbole` (485 từ khóa giao diện dịch sẵn ra 10 ngôn ngữ) và phiên bản cấu trúc (`Code=65`). |
| **CSDL Giao diện** | `{app}\lp_hmi.mdb` | 5,701,632 B | CSDL Jet chứa định nghĩa phím chức năng `Bilddefinitionen` (`F1..F16`), bảng tham số truyền thông PLC `Kommunikation` (103 dòng), `TexteMeldungen` (264 thông báo hệ thống) và bảng `Password`. |
| **CSDL Quản lý** | `{app}\File_management.mdb` | 241,664 B | Chỉ định đường dẫn project `.mdb` đang kích hoạt (`\Lp_Projects\application\application.mdb`) và đường dẫn xuất RSS XML (`c:\xampp\htdocs\DiagFeed.XML`). |
| **Tài nguyên & RSS** | `lp_system.res`, `DiagFeed.xml` | 325 KB / 762 B | Tài nguyên biểu tượng/giao diện và mẫu RSS 2.0 (`DiagAddOnFeed`). |
| **3 Project Mẫu** | `Lp_Projects\application\*`<br/>`Lp_Projects\sample\*`<br/>`Lp_Projects\==RU=BSAC1_1\*` | ~6.1 MB tổng | Mỗi trạm gồm bộ 4 tệp (`.mdb`, `.s7l`, `.sdf`, `.ini`). Trong đó `==RU=BSAC1_1` là dữ liệu mẫu thực tế của một trạm Body Shop (*Roboterzelle / Body Shop Station*). |
| **Hạ tầng Runtime** | `Jet35sp3.exe`, `DAO350.DLL`, `mswinsck.ocx` | 2.05 MB tổng | Engine CSDL Microsoft Jet 3.5 / DAO 3.50 và ActiveX Winsock TCP/IP. |

### 3.3. Dịch ngược `SICAR_lp_cs.exe` (VB6 Header `VB5!` tại `0x00012698`)
Phân tích `ProjectInfo` (`0x00412840`) và `ObjectTable` cho thấy dự án gốc tên **`SICAR_lp_cs`**, biên dịch ra mã máy x86 (`lpNativeCode = 0x0078B000`), bao gồm chính xác **50 đối tượng** (**33 Module `.bas`**, **1 Form nền `.frm`**, và **16 Class / ActiveX UserControl `.cls`/`.ctl`**):

1. **Tầng Giao tiếp TCP/IP trực tuyến với PLC (`cls_tcp`, `kom_Sub_Init`, `kom_Sub_Haupt`, `kom_Sub_Read`, `kom_Sub_Write`, `kom_Sub_MC`, `kom_WinNT`)**:
   - Đọc bảng `[Kommunikation]` trong `lp_hmi.mdb`: hỗ trợ song song hai hệ đánh số khối dữ liệu là **`S7_1` (TIA Portal / S7-1500)** và **`S7_2` (STEP 7 Classic / S7-300/400)**:
     - Bộ đệm gửi/nhận TCP 512 byte: **`DB997` (`COMM_HMI_DATA_DB`)** ở hệ TIA (tương ứng `DB97` ở hệ Classic), kèm Header điều khiển 15 byte (`bf_H_*` / `sps_H_*`) và `DB979` (`COMM_HMI_BUFFER_DB`).
     - Đọc thông tin cấu hình & trạng thái tổng từ **`DB990` (`SYSTEM_DIAGADDON_DB`)** (`ReadDB990Info1..3`).
     - Đọc bộ đệm lịch sử lỗi từ **`DB993` (`DIAGNOSIS_DIAGADDON_DB`)** (`ReadFehlerprotokollspeicher_DB993`).
     - Đọc/Ghi yêu cầu giám sát trạng thái lệnh chuỗi bước qua **`DB995` & `DB996` (`SEQ_ANALYSIS_DIAGADDON_DB`)** (`Read/WriteSchrittkettenAnalyseDB995`, `DB996`).
2. **Tầng Phân tích Mã PLC & Tính Toán Thiếu Điều Kiện (`s7l_Sub`, `dll_WinNT`, `diag_Sub_Bedg`, `diag_Sub_Ketten`, `sk_Sub_Allgemein`)**:
   - Khi khởi động hoặc phát hiện thay đổi timestamp tệp `.s7l` (lưu đối chiếu trong bảng `SYSTEM` ID=20..22 của `<project>.mdb`), `s7l_Sub.s7l_Datei_splitten` tách tệp `.s7l` và gọi 3 hàm của **`S7Symbolik.dll`** (`InitS7Structure`, `GetS7Symbols`, `ExitS7Structure`) cùng 17 hàm của **`S7Trans.dll`** (`InitS7Analyse`, `TranslateS7File`, `FBAnalyseS7File`, `FCAnalyseS7File`, `GenerateVKE`...).
   - `S7Trans.dll` nhận mảng trạng thái bit/byte trực tuyến đọc từ PLC (`DB995`/`DB996`) và chạy hàm **`GenerateVKE`** để đánh giá kết quả logic RLO (*Verknüpfungsergebnis*) trên từng dòng lệnh STL của bước đang dừng, từ đó chỉ ra chính xác **tiếp điểm/điều kiện liên động nào đang bị thiếu** (`strBedFehlende`: `#Sequence.ILOCK_Auto`, `#Sequence.ILOCK_Manual`, `#Sequence.TRANS_Auto`, `#Sequence.EXT_SYNC`, `#Sequence.TWD_Error`...).
3. **Tầng Giao diện Chẩn đoán & Thống kê Top-Ten (`frm00_Basis` + 15 UserControls + `tt_Sub`)**:
   - `frm00_Basis` & `ctl00_Basis`: Khung màn hình chuẩn công nghiệp điều khiển bằng thanh phím mềm `F1..F16` (`Softkeyleiste`).
   - `ctl02_Diag`, `ctl06_KDiag`, `ctlDiagKet`, `ctlDiagBed`, `ctlStep`: Màn hình chẩn đoán chuỗi bước (*Schrittkette*) và cửa sổ PopUp truy vết tham chiếu chéo (*Querverweis* `bPopUpQVAnfordern`) khi nhấn vào một điều kiện bị thiếu.
   - `ctl04_Bew` (361 thủ tục) & `ctl03_U_Bew`: Màn hình chẩn đoán cơ cấu chấp hành / chuyển động (*Bewegungen* — tra bảng `[Bewegungen]` với tối đa 8 điều kiện liên động Trái `E1_L..E8_L` và Phải `E1_R..E8_R` cho mỗi cơ cấu kẹp/bàn trượt/nâng hạ).
   - `ctl21_Meldepaket` & `ctl22_EMeldepaket`: Hiển thị gói cảnh báo (*Meldepaket*).
   - `ctl39_Analyse` & `tt_Sub`: Ghi nhận các sự kiện dừng máy vào bảng bộ đệm vòng `Ringspeicher` (`Temp_TT.mdb` / `_MP_TT.mdb`), vẽ biểu đồ thanh tần suất & thời gian dừng lâu nhất (**Top-Ten Faults**: `TOPTENDAUER`, `TOPTENHAEUF`) và tự động xuất báo cáo XML/XSL (`pmc7_topten.xsl`) theo lịch `TopTenAutoSaveTime` cấu hình trong tệp `.ini`.
   - `ctl40_Para1`, `ctl33_Passwort`, `ctl35_Version`: Màn hình cài đặt tham số truyền thông/ngôn ngữ, xác thực quyền truy cập và thông tin mã trạm AKZ.

---

## 4. Vị Trí Toàn Bộ Hồ Sơ & Tệp Đã Trích Xuất

- **Báo cáo tổng hợp:** [phan_tich_dich_nguoc_DiagAddOn.md](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/phan_tich_dich_nguoc_DiagAddOn.md)
- **Mã nguồn C# tái tạo của `DiagGen V14.7.3.0`:**
  - [Program.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/Program.cs)
  - [Resolver.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/Resolver.cs)
  - [HmiHelper.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/HmiHelper.cs)
  - [TIA2XML_And_Nodes.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/TIA2XML_And_Nodes.cs)
  - [FormMain_And_XML2AWLSDF_Pipeline.cs](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_DiagGen_Src/FormMain_And_XML2AWLSDF_Pipeline.cs)
  - Bản MSIL đầy đủ: [DiagGen.il](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/decompiled_diaggen/DiagGen.il)
- **Cấu trúc dịch ngược VB6 & 25 tệp giải nén của `SICAR_DiagAddOn V14.7.3`:**
  - [SICAR_lp_cs_Decompiled_Structure.vb](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/Decompiled_SICAR_DiagAddOn/SICAR_lp_cs_Decompiled_Structure.vb)
  - Thư mục 25 tệp đã giải nén (`SICAR_lp_cs.exe`, `S7Trans.dll`, `S7Symbolik.dll`, 5 file `.mdb`, 3 project mẫu): [extracted/](file:///C:/Users/My%20Laptop/.gemini/antigravity/brain/3ad7ce02-b224-4a55-9e6a-167c8b73be01/scratch/inno_unpack/extracted)
