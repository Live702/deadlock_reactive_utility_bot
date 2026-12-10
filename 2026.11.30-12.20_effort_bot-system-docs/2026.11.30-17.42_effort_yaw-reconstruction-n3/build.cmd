@echo off
setlocal EnableExtensions
set "TASK_DIR=%~dp0"
call "C:\Program Files\Microsoft Visual Studio\18\Community\VC\Auxiliary\Build\vcvars64.bat" >nul
if errorlevel 1 exit /b 1
pushd "%TASK_DIR%"
if errorlevel 1 exit /b 1
set "REFERENCE_DIR=%~1"
if not defined REFERENCE_DIR set "REFERENCE_DIR=reference-6883-r3"
cl /nologo /std:c++20 /permissive- /EHsc /W4 /WX /O2 /MT /fp:strict /I "%REFERENCE_DIR%" yaw_reference_test.cpp /Fe:yaw_reference_test.exe
if errorlevel 1 exit /b 1
yaw_reference_test.exe
if errorlevel 1 exit /b 1
popd
exit /b 0
