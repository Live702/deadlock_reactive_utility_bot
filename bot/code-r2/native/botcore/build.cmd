@echo off
rem Builds botcore.dll and its native unit tests with MSVC (x64), then runs the tests.
rem Output: native\botcore\build\botcore.dll, botcore.pdb, signature_scan_test.exe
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
if not exist "%OBJ%\test" mkdir "%OBJ%\test"

set CXXFLAGS=/nologo /std:c++20 /permissive- /EHsc /W4 /WX /O2 /MT /Zi /utf-8 /DNDEBUG /I"%ROOT%include" /I"%ROOT%src"
set LINKFLAGS=/nologo /DEBUG:FULL /INCREMENTAL:NO /OPT:REF /OPT:ICF

echo [botcore] compiling botcore.dll
cl %CXXFLAGS% /DBOTCORE_BUILDING_DLL /Fo"%OBJ%\dll\\" /Fd"%OBJ%\dll\vc.pdb" /c ^
    "%ROOT%src\exports.cpp" ^
    "%ROOT%src\bot_core.cpp" ^
    "%ROOT%src\host_table_execution.cpp" ^
    "%ROOT%src\signature_scan.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /DLL /OUT:"%OUT%\botcore.dll" /PDB:"%OUT%\botcore.pdb" /IMPLIB:"%OBJ%\botcore.lib" "%OBJ%\dll\*.obj"
if errorlevel 1 exit /b 1

echo [botcore] compiling signature_scan_test.exe
cl %CXXFLAGS% /Fo"%OBJ%\test\\" /Fd"%OBJ%\test\vc.pdb" /c ^
    "%ROOT%tests\signature_scan_test.cpp" ^
    "%ROOT%src\signature_scan.cpp"
if errorlevel 1 exit /b 1
link %LINKFLAGS% /OUT:"%OUT%\signature_scan_test.exe" /PDB:"%OUT%\signature_scan_test.pdb" "%OBJ%\test\*.obj"
if errorlevel 1 exit /b 1

echo [botcore] running native unit tests
"%OUT%\signature_scan_test.exe"
if errorlevel 1 exit /b 1

echo [botcore] OK: %OUT%\botcore.dll
exit /b 0
