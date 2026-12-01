@echo off
rem Builds and runs the offline movement benchmark with MSVC (x64): Valve's original 6883
rem routines, mapped from a generated reference folder, against src\reconstructed_movement.cpp.
rem Usage: build_reference.cmd <reference folder containing reference_slices.h> [cases per kind]
rem The reference folder holds Valve code bytes and lives outside the repository.
setlocal EnableExtensions
set "HERE=%~dp0"
set "REFERENCE=%~1"
if not defined REFERENCE (
    echo usage: build_reference.cmd ^<reference folder^> [cases per kind]
    exit /b 2
)
if not defined BOTCORE_VS_DIR set "BOTCORE_VS_DIR=C:\Program Files\Microsoft Visual Studio\18\Community"
if not defined VSCMD_VER (
    call "%BOTCORE_VS_DIR%\VC\Auxiliary\Build\vcvars64.bat" >nul
    if errorlevel 1 exit /b 1
)
set "OUT=%HERE%..\build\reference"
if not exist "%OUT%" mkdir "%OUT%"
cl /nologo /std:c++20 /permissive- /EHsc /W4 /WX /O2 /MT /utf-8 /I"%REFERENCE%" /I"%HERE%..\src" ^
    /Fo"%OUT%\\" /Fe"%OUT%\movement_reference_test.exe" ^
    "%HERE%movement_reference_test.cpp" "%HERE%..\src\reconstructed_movement.cpp"
if errorlevel 1 exit /b 1
"%OUT%\movement_reference_test.exe" %2
exit /b %errorlevel%
