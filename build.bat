@echo off
setlocal
pushd "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto fail
"%CSC%" /nologo /codepage:65001 /optimize+ /target:library /out:ImageFilters.Core.dll Core\*.cs
if errorlevel 1 goto fail
"%CSC%" /nologo /codepage:65001 /optimize+ /target:winexe /out:ImageFilters.exe /r:ImageFilters.Core.dll App\*.cs
if errorlevel 1 goto fail
popd
exit /b 0
:fail
echo Build failed. Close ImageFilters and check the .NET Framework installation.
popd
exit /b 1

