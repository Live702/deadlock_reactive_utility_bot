@echo off
setlocal EnableExtensions
call "C:\Program Files\Microsoft Visual Studio\18\Community\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
pushd "%~dp0aim-snapshot-strict"
if errorlevel 1 exit /b 1
cl /nologo /std:c++20 /permissive- /EHsc /W4 /WX /O2 /MT /I include /I src tests\reconstructed_aim_test.cpp tests\aim_sandbox.cpp src\reconstructed_aim.cpp src\aim_native.cpp src\aim_capture.cpp src\valve_aim.cpp src\signature_scan.cpp /Fe:strict_aim_test.exe
if errorlevel 1 exit /b 1
strict_aim_test.exe --valve-dll "%~dp0reference-6883.dll" 200000 1000000
exit /b %errorlevel%
