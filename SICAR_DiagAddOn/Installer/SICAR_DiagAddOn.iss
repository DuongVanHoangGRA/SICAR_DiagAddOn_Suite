; ==============================================================================
; Reconstructed Inno Setup 6.0.0 Script for SICAR_DiagAddOn V14.7.3
; Extracted from Setup.0 metadata block (0x00330FD4)
; ==============================================================================

[Setup]
AppName=SICAR_DiagAddOn
AppVerName=SICAR_DiagAddOn V14.7.3
AppVersion=14.7.3
AppPublisher=SIEMENS AG
AppCopyright=Copyright © 2022 SIEMENS AG
DefaultDirName={pf}\SICAR_LP_CS
DefaultGroupName=SICAR_DiagAddOn
Compression=lzma2/max
SolidCompression=no
OutputBaseFilename=SICAR_DiagAddOn V14.7.3

[Types]
Name: "win7_win10"; Description: "Win 7 / 10 Setup"
Name: "xp"; Description: "Windows XP Setup"

[Files]
Source: "..\bin\Release\SICAR_lp_cs.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\RuntimeAssets\S7Symbolik.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\RuntimeAssets\S7Trans.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\RuntimeAssets\lp_system.mdb"; DestDir: "{app}"; Flags: onlyifdoesntexist
Source: "..\RuntimeAssets\lp_system.res"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\RuntimeAssets\lp_hmi.mdb"; DestDir: "{app}"; Flags: onlyifdoesntexist
Source: "..\RuntimeAssets\File_management.mdb"; DestDir: "{app}"; Flags: onlyifdoesntexist
Source: "..\RuntimeAssets\lp_flex.bat"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\RuntimeAssets\lp_flex.vbs"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\RuntimeAssets\DiagFeed.xml"; DestDir: "{app}"; Flags: onlyifdoesntexist
Source: "..\RuntimeAssets\Lp_Projects\*"; DestDir: "{app}\Lp_Projects"; Flags: recursesubdirs createallsubdirs onlyifdoesntexist

[Icons]
Name: "{group}\SICAR_DiagAddOn"; Filename: "{app}\SICAR_lp_cs.exe"; WorkingDir: "{app}"
