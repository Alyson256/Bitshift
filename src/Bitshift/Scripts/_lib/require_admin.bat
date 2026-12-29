@echo off
:: ============================================================
:: _lib/require_admin.bat — Verify Administrator privileges
:: Usage: call "%~dp0_lib\require_admin.bat" || exit /b 1
:: ============================================================

fltmc >nul 2>&1
if %errorLevel% == 0 exit /b 0

net session >nul 2>&1
if %errorLevel% == 0 exit /b 0

echo.
echo  [ERROR] Administrator privileges required.
echo  Please elevate BitShift to Administrator mode and try again.
echo.
exit /b 1
