@echo off
call "%~dp0docviewer\start-viewer.cmd" --docs "%~dp0." --port 8023 %*
