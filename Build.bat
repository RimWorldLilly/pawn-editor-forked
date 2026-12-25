@echo off
setlocal

set "PROJECT=%~dp0Source\PawnEditorForked\PawnEditor.csproj"
if not exist "%PROJECT%" (
    echo [ERROR] Project file not found:
    echo "%PROJECT%"
    exit /b 1
)

dotnet build "%PROJECT%" --configuration Release
if errorlevel 1 exit /b %errorlevel%

exit /b 0
