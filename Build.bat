@echo off
setlocal

set "PROJECT=%~dp0Source\PawnEditorForked\PawnEditor.csproj"
set "FRAMEWORK=%~dp0..\Lilly-Framework\Assemblies\Lilly.Framework.dll"
if not exist "%PROJECT%" (
    echo [ERROR] Project file not found:
    echo "%PROJECT%"
    exit /b 1
)
if not exist "%FRAMEWORK%" (
    echo [ERROR] Lilly Framework DLL not found:
    echo "%FRAMEWORK%"
    echo Install Lilly Framework next to Pawn Editor or set FrameworkPath when building.
    exit /b 1
)

dotnet build "%PROJECT%" --configuration Release -p:FrameworkPath="%FRAMEWORK%"
if errorlevel 1 exit /b %errorlevel%

exit /b 0
