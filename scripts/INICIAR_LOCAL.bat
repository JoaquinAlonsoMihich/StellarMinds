@echo off
setlocal
set "ROOT=%~dp0.."

cd /d "%ROOT%"

echo Iniciando StellarMinds en local...
echo API: http://localhost:5170/swagger
echo MVC: http://localhost:5214

echo.
start "StellarMinds API" cmd /k "cd /d ""%ROOT%\Backend\API"" && dotnet run --launch-profile http"
timeout /t 3 /nobreak >nul
start "StellarMinds MVC" cmd /k "cd /d ""%ROOT%\Obligatorio_DWIA"" && dotnet run --launch-profile http"

echo.
echo Se abrieron dos consolas. No cierres la consola de la API mientras uses la web.
endlocal
