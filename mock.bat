@echo off
setlocal
cd /d "%~dp0"

dotnet run --project ".\src\Bitshift\Bitshift.csproj" --configuration Debug %*
if errorlevel 1 (
    echo.
    echo [ERROR] Failed to run Bitshift in Debug mode.
    pause
    exit /b 1
)
