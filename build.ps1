# Builds HeadsetToggle.exe with the compiler that ships with Windows (.NET Framework 4).
$ErrorActionPreference = 'Stop'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll `
    "/win32icon:$PSScriptRoot\HeadsetToggle.ico" `
    "/out:$PSScriptRoot\HeadsetToggle.exe" "$PSScriptRoot\HeadsetToggle.cs"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Write-Host "OK: $PSScriptRoot\HeadsetToggle.exe"
