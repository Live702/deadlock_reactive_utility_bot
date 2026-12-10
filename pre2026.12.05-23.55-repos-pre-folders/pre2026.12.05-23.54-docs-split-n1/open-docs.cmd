@echo off
call "%~dp0..\docviewer\start-viewer.cmd" --docs "%~dp0bot docs" --port 8021 %*
