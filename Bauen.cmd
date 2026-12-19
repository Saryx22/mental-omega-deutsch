@echo off
setlocal
cd /d "%~dp0"
if "%~1"=="" (
  echo Aufruf: Bauen.cmd "Pfad\zum\veroeffentlichten\Setup.exe"
  exit /b 1
)
if not exist "Build" mkdir "Build"
set "MO_EXE=%~f1"
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $a=[Reflection.Assembly]::ReflectionOnlyLoadFrom($env:MO_EXE); $s=$a.GetManifestResourceStream('patch.zip'); $f=[IO.File]::Create([IO.Path]::GetFullPath('Build\patch.zip')); try {$s.CopyTo($f)} finally {$s.Dispose();$f.Dispose()}; $cs=Get-Content -Raw -Encoding UTF8 Setup\Patch.cs; $i=[IO.File]::OpenRead([IO.Path]::GetFullPath('Build\patch.zip')); try {$sum=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($i)).Replace('-','').ToLowerInvariant()} finally {$i.Dispose()}; if(-not $cs.Contains($sum)){throw 'Falsche Datenversion'}"
if errorlevel 1 exit /b 1
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /reference:System.IO.Compression.dll /resource:Build\patch.zip,patch.zip /out:Build\MO-Deutsch.exe Setup\Patch.cs Setup\Fenster.cs
exit /b %errorlevel%
