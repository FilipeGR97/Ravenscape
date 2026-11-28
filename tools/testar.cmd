@echo off
rem Clique duplo: roda todos os testes automaticos.
setlocal
set "RAIZ=%~dp0.."
set "DOTNET=C:\Program Files\dotnet\dotnet.exe"
if not exist "%DOTNET%" set "DOTNET=dotnet"

echo === Ravenscape: rodando os testes ===
echo.
rem Resultados vao para tests\TestResults (ignorado pelo git), nunca para a raiz.
"%DOTNET%" test --solution "%RAIZ%\Ravenscape.slnx" --results-directory "%RAIZ%\tests\TestResults"
if errorlevel 1 (
    echo.
    echo [FALHOU] Algum teste falhou. Veja as mensagens acima.
) else (
    echo.
    echo [OK] Todos os testes passaram.
)
echo.
pause
