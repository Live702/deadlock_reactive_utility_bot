@echo off
rem Builds botcore.dll and its native unit tests with MSVC (x64), then runs the tests.
rem Output: native\botcore\build\botcore.dll, botcore.pdb, signature_scan_test.exe, valve_aim_test.exe, bot_core_test.exe,
rem reconstructed_aim_test.exe
rem valve_aim_test.exe also accepts server.dll file paths and resolves AimUpdate in each.
rem reconstructed_aim_test.exe --valve-dll <server.dll> also runs the offline differential
rem benchmark against Valve's original instructions (see tests\aim_sandbox.h).
rem Override the Visual Studio location with BOTCORE_VS_DIR.
setlocal EnableExtensions

set "ROOT=%~dp0"
set "OUT=%ROOT%build"
set "OBJ=%OUT%\obj"
if not defined BOTCORE_VS_DIR set "BOTCORE_VS_DIR=C:\Program Files\Microsoft Visual Studio\18\Community"

if not defined VSCMD_VER (
    call "%BOTCORE_VS_DIR%\VC\Auxiliary\Build\vcvars64.bat" >nul
    if errorlevel 1 (
        echo build.cmd: vcvars64.bat failed under "%BOTCORE_VS_DIR%"
        exit /b 1
    )
)

if not exist "%OBJ%\dll" mkdir "%OBJ%\dll"

set CXXFLAGS=/nologo /std:c++20 /permissive- /EHsc /W4 /WX /O2 /MT /Zi /utf-8 /DNDEBUG /I"%ROOT%include" /I"%ROOT%src"
set LINKFLAGS=/nologo /DEBUG:FULL /INCREMENTAL:NO /OPT:REF /OPT:ICF

echo [botcore] compiling botcore.dll
cl %CXXFLAGS% /DBOTCORE_BUILDING_DLL /Fo"%OBJ%\dll\\" /Fd"%OBJ%\dll\vc.pdb" /c ^
    "%ROOT%src\exports.cpp" ^
    "%ROOT%src\bot_core.cpp" ^
    "%ROOT%src\host_table_execution.cpp" ^
    "%ROOT%src\signature_scan.cpp" ^
    "%ROOT%src\valve_aim.cpp" ^
    "%ROOT%src\reconstructed_aim.cpp" ^
    "%ROOT%src\aim_native.cpp" ^
    "%ROOT%src\aim_capture.cpp" ^
    "%ROOT%src\aim_observe_hook.cpp" ^
    "%ROOT%src\aim_reconstruct_stage.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /DLL /OUT:"%OUT%\botcore.dll" /PDB:"%OUT%\botcore.pdb" /IMPLIB:"%OBJ%\botcore.lib" "%OBJ%\dll\*.obj"
if errorlevel 1 exit /b 1

echo [botcore] compiling native unit tests
if not exist "%OBJ%\test\scan" mkdir "%OBJ%\test\scan"
if not exist "%OBJ%\test\aim" mkdir "%OBJ%\test\aim"
if not exist "%OBJ%\test\core" mkdir "%OBJ%\test\core"
if not exist "%OBJ%\test\recon" mkdir "%OBJ%\test\recon"
cl %CXXFLAGS% /Fo"%OBJ%\test\scan\\" /Fd"%OBJ%\test\scan\vc.pdb" /c ^
    "%ROOT%tests\signature_scan_test.cpp" ^
    "%ROOT%src\signature_scan.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /OUT:"%OUT%\signature_scan_test.exe" /PDB:"%OUT%\signature_scan_test.pdb" "%OBJ%\test\scan\*.obj"
if errorlevel 1 exit /b 1
cl %CXXFLAGS% /Fo"%OBJ%\test\aim\\" /Fd"%OBJ%\test\aim\vc.pdb" /c ^
    "%ROOT%tests\valve_aim_test.cpp" ^
    "%ROOT%src\valve_aim.cpp" ^
    "%ROOT%src\signature_scan.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /OUT:"%OUT%\valve_aim_test.exe" /PDB:"%OUT%\valve_aim_test.pdb" "%OBJ%\test\aim\*.obj"
if errorlevel 1 exit /b 1
cl %CXXFLAGS% /Fo"%OBJ%\test\core\\" /Fd"%OBJ%\test\core\vc.pdb" /c ^
    "%ROOT%tests\bot_core_test.cpp" ^
    "%ROOT%src\bot_core.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /OUT:"%OUT%\bot_core_test.exe" /PDB:"%OUT%\bot_core_test.pdb" "%OBJ%\test\core\*.obj"
if errorlevel 1 exit /b 1
cl %CXXFLAGS% /Fo"%OBJ%\test\recon\\" /Fd"%OBJ%\test\recon\vc.pdb" /c ^
    "%ROOT%tests\reconstructed_aim_test.cpp" ^
    "%ROOT%tests\aim_sandbox.cpp" ^
    "%ROOT%src\reconstructed_aim.cpp" ^
    "%ROOT%src\aim_native.cpp" ^
    "%ROOT%src\aim_capture.cpp" ^
    "%ROOT%src\valve_aim.cpp" ^
    "%ROOT%src\signature_scan.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /OUT:"%OUT%\reconstructed_aim_test.exe" /PDB:"%OUT%\reconstructed_aim_test.pdb" "%OBJ%\test\recon\*.obj"
if errorlevel 1 exit /b 1

echo [botcore] running native unit tests
"%OUT%\signature_scan_test.exe"
if errorlevel 1 exit /b 1
"%OUT%\valve_aim_test.exe"
if errorlevel 1 exit /b 1
"%OUT%\bot_core_test.exe"
if errorlevel 1 exit /b 1
"%OUT%\reconstructed_aim_test.exe"
if errorlevel 1 exit /b 1

echo [botcore] OK: %OUT%\botcore.dll
exit /b 0
