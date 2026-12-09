@echo off
setlocal
cd /d "%~dp0"

dotnet run --project ".\src\Bitshift\Bitshift.csproj" --configuration Release %*
if errorlevel 1 (
    echo.
    echo [ERROR] Failed to run Bitshift in Release mode.
    pause
    exit /b 1
)

