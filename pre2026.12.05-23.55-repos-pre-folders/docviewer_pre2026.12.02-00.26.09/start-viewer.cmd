@echo off
setlocal
where py >nul 2>nul
if not errorlevel 1 (
  py -3 -I "%~dp0serve.py" --open %*
  goto finished
)
where wsl.exe >nul 2>nul
if not errorlevel 1 (
  wsl.exe --exec python3 -c "import sys; sys.exit(not sys.version_info.__ge__((3, 10)))" >nul 2>nul
  if not errorlevel 1 goto run_wsl
)
where python >nul 2>nul
if not errorlevel 1 (
  python -I "%~dp0serve.py" --open %*
  goto finished
)
echo Python 3.10 or later is required, either on Windows or in your default WSL distribution.
pause
exit /b 1
:run_wsl
for /f "delims=" %%P in ('wsl.exe --exec wslpath -u "%~dp0serve.py"') do (
  wsl.exe --exec python3 -I "%%P" --open %*
  goto finished
)
echo Could not translate the viewer path for WSL.
pause
exit /b 1
:finished
if errorlevel 1 pause
