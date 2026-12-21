@echo off
pushd "%~dp0"
if not exist ImageFilters.Core.dll goto build
if exist ImageFilters.exe goto run
:build
call build.bat
if errorlevel 1 (
  pause
  popd
  exit /b 1
)
:run
start "" "%~dp0ImageFilters.exe"
popd

