@echo off
rem Clique duplo: abre o projeto no editor do Godot .NET.
setlocal
call "%~dp0_ambiente.cmd" || (pause & exit /b 1)

start "" "%RAVENSCAPE_GODOT%" --editor --path "%RAIZ%\src\Client"
