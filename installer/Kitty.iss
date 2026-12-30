[Setup]
AppId=Double159357S.CPUKitty
AppName=CPU Kitty
AppVersion=0.4.1
AppPublisher=Double159357S
AppPublisherURL=https://github.com/Double159357S/CPU-Kitty
DefaultDirName={localappdata}\Programs\CPU Kitty
DisableDirPage=no
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0
WizardStyle=modern
SetupIconFile=kitty.ico
UninstallDisplayIcon={app}\CPU Kitty.exe
OutputDir=..
OutputBaseFilename=CPU-Kitty-Setup
Compression=lzma2
SolidCompression=yes
[Files]
Source: "..\CPU Kitty.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userdesktop}\CPU Kitty"; Filename: "{app}\CPU Kitty.exe"; WorkingDir: "{app}"
Name: "{userprograms}\CPU Kitty"; Filename: "{app}\CPU Kitty.exe"; WorkingDir: "{app}"
[Run]
Filename: "{app}\CPU Kitty.exe"; Description: "启动 CPU Kitty"; Flags: postinstall nowait skipifsilent
[Messages]
SetupWindowTitle=安装 %1
WizardSelectDir=选择安装位置
SelectDirDesc=要将 [name] 安装在哪里？
SelectDirLabel3=安装程序会在桌面和开始菜单创建快捷方式。
SelectDirBrowseLabel=点击“浏览”更改安装目录，或点击“下一步”继续。
DiskSpaceMBLabel=至少需要 [mb] MB 可用空间。
ButtonBrowse=浏览(&B)...
ButtonNext=下一步(&N) >
ButtonBack=< 上一步(&B)
ButtonCancel=取消
ButtonInstall=安装(&I)
ButtonFinish=完成(&F)
WizardReady=准备安装
ReadyLabel1=即将安装 [name]。
ReadyLabel2a=点击“安装”继续，或返回修改安装位置。
ReadyLabel2b=点击“安装”继续。
ReadyMemoDir=安装目录：
WizardInstalling=正在安装
InstallingLabel=正在安装 [name]，请稍候。
FinishedHeadingLabel=[name] 安装完成
FinishedLabel=在桌面双击蓝帽小猫图标即可启动。
