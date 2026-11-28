@echo off
rem Clique duplo: compila e abre o jogo direto, sem passar pelo editor.
setlocal
call "%~dp0_ambiente.cmd" || goto :erro

echo === Ravenscape: compilando ===
"%DOTNET%" build "%RAIZ%\src\Client\Ravenscape.Client.csproj" -v q -nologo || goto :erro

echo === Ravenscape: abrindo o jogo ===
"%RAVENSCAPE_GODOT%" --path "%RAIZ%\src\Client" %*
exit /b 0

:erro
echo.
echo [ERRO] Nao foi possivel abrir o jogo. Veja as mensagens acima.
pause
exit /b 1
