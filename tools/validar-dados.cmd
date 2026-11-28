@echo off
rem Clique duplo: confere todos os arquivos de data/ (rodar antes de commitar mudancas em data/).
setlocal
set "RAIZ=%~dp0.."
set "DOTNET=C:\Program Files\dotnet\dotnet.exe"
if not exist "%DOTNET%" set "DOTNET=dotnet"

"%DOTNET%" run --project "%RAIZ%\tools\DataValidator" -v q -- "%RAIZ%\data"
if errorlevel 1 (
    echo.
    echo [FALHOU] Corrija os problemas acima antes de commitar.
) else (
    echo.
    echo [OK] Dados validos.
)
echo.
pause
