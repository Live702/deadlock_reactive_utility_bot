@echo off
rem Builds botcore.dll and its native unit tests with MSVC (x64), then runs the tests.
rem Output: native\botcore\build\botcore.dll, botcore.pdb, signature_scan_test.exe, valve_aim_test.exe, bot_core_test.exe,
rem movement_test.exe
rem valve_aim_test.exe and movement_test.exe also accept server.dll file paths and resolve their bindings in each.
rem The bit-exact benchmark against Valve's original code is separate: reference\build_reference.cmd.
rem Override the Visual Studio location with BOTCORE_VS_DIR.
setlocal EnableExtensions

set "ROOT=%~dp0"
rem BOTCORE_OUT overrides the output folder (for example while a server holds build\botcore.dll).
if defined BOTCORE_OUT (set "OUT=%BOTCORE_OUT%") else (set "OUT=%ROOT%build")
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
    "%ROOT%src\reconstructed_movement.cpp" ^
    "%ROOT%src\movement_reader.cpp" ^
    "%ROOT%src\movement_compare.cpp" ^
    "%ROOT%src\move_compare_exports.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /DLL /OUT:"%OUT%\botcore.dll" /PDB:"%OUT%\botcore.pdb" /IMPLIB:"%OBJ%\botcore.lib" "%OBJ%\dll\*.obj"
if errorlevel 1 exit /b 1

echo [botcore] compiling native unit tests
if not exist "%OBJ%\test\scan" mkdir "%OBJ%\test\scan"
if not exist "%OBJ%\test\aim" mkdir "%OBJ%\test\aim"
if not exist "%OBJ%\test\core" mkdir "%OBJ%\test\core"
if not exist "%OBJ%\test\move" mkdir "%OBJ%\test\move"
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
cl %CXXFLAGS% /Fo"%OBJ%\test\move\\" /Fd"%OBJ%\test\move\vc.pdb" /c ^
    "%ROOT%tests\movement_test.cpp" ^
    "%ROOT%src\reconstructed_movement.cpp" ^
    "%ROOT%src\movement_reader.cpp" ^
    "%ROOT%src\movement_compare.cpp" ^
    "%ROOT%src\signature_scan.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /OUT:"%OUT%\movement_test.exe" /PDB:"%OUT%\movement_test.pdb" "%OBJ%\test\move\*.obj"
if errorlevel 1 exit /b 1

echo [botcore] running native unit tests
"%OUT%\signature_scan_test.exe"
if errorlevel 1 exit /b 1
"%OUT%\valve_aim_test.exe"
if errorlevel 1 exit /b 1
"%OUT%\bot_core_test.exe"
if errorlevel 1 exit /b 1
"%OUT%\movement_test.exe"
if errorlevel 1 exit /b 1

echo [botcore] OK: %OUT%\botcore.dll
exit /b 0
