@echo off
setlocal EnableExtensions
set "TASK_DIR=%~dp0"
call "C:\Program Files\Microsoft Visual Studio\18\Community\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
pushd "%TASK_DIR%"
if errorlevel 1 exit /b 1
cl /nologo /std:c++20 /permissive- /EHsc /W4 /WX /O2 /MT /fp:precise /DN3_TEST_N1_AIM /I reference-6883-r3 /I n1-aim-snapshot-17.51 yaw_reference_test.cpp n1-aim-snapshot-17.51\reconstructed_aim.cpp /Fe:n1_yaw_reference_test.exe
if errorlevel 1 exit /b 1
n1_yaw_reference_test.exe
if errorlevel 1 exit /b 1
popd
exit /b 0
