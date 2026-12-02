@echo off
setlocal

title PsLauncher Build

echo ==========================================
echo               PsLauncher
echo              Build Script
echo ==========================================
echo.

REM Check .NET SDK
where dotnet >nul 2>&1
if errorlevel 1 (
    echo [ERROR] .NET SDK wurde nicht gefunden.
    pause
    exit /b 1
)

REM Check project file
if not exist "PsLauncher.csproj" (
    echo [ERROR] PsLauncher.csproj wurde nicht gefunden.
    pause
    exit /b 1
)

echo [INFO] Cleaning previous build...
dotnet clean PsLauncher.csproj -c Release
if errorlevel 1 goto error

echo.
echo [INFO] Publishing PsLauncher...
dotnet publish PsLauncher.csproj -c Release -r win-x64 --self-contained true
if errorlevel 1 goto error

echo.
echo ==========================================
echo [SUCCESS] Build erfolgreich!
echo ==========================================
echo.
echo Output:
echo bin\Release\net8.0-windows\win-x64\publish\PsLauncher.exe
echo.

pause
exit /b 0

:error
echo.
echo ==========================================
echo [ERROR] Build fehlgeschlagen!
echo ==========================================
pause
exit /b 1