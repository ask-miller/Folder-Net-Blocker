@echo off
cd /d "%~dp0"

echo ==================================================
echo   Folder Net Blocker - Build Script (v1.3.2.0)
echo ==================================================
echo.

if not exist "NetBlocker.cs" goto NO_SRC

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto NO_CSC

echo [INFO] Compiling NetBlocker.cs ...
echo.

if exist "app.ico" (
    "%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:"FolderNetBlocker.exe" /win32icon:"app.ico" /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "NetBlocker.cs"
) else (
    "%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:"FolderNetBlocker.exe" /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "NetBlocker.cs"
)

if %ERRORLEVEL% EQU 0 goto OK
goto FAIL

:OK
echo [SUCCESS] Build completed: FolderNetBlocker.exe
echo.
pause
exit /b 0

:NO_SRC
echo [ERROR] NetBlocker.cs not found in this folder.
echo.
pause
exit /b 1

:NO_CSC
echo [ERROR] .NET Framework 4.x compiler (csc.exe) not found.
echo.
pause
exit /b 1

:FAIL
echo.
echo [ERROR] Build failed. Please check the error message above.
echo.
pause
exit /b 1