@echo off
rem Shared setup for the other scripts: finds dotnet and the Godot .NET editor.
rem Override with the RAVENSCAPE_GODOT environment variable if Godot lives elsewhere.

set "RAIZ=%~dp0.."

set "DOTNET=C:\Program Files\dotnet\dotnet.exe"
if not exist "%DOTNET%" set "DOTNET=dotnet"

if not defined RAVENSCAPE_GODOT set "RAVENSCAPE_GODOT=%USERPROFILE%\Godot\Godot_v4.7.2-stable_mono_win64\Godot_v4.7.2-stable_mono_win64.exe"
if not exist "%RAVENSCAPE_GODOT%" (
    echo.
    echo [ERRO] Godot .NET nao encontrado em:
    echo        %RAVENSCAPE_GODOT%
    echo        Instale o Godot 4.7.2 .NET ou defina a variavel RAVENSCAPE_GODOT.
    exit /b 1
)
exit /b 0
