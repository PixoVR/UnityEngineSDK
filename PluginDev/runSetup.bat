@echo off
set completion-ignore-case on
:: BatchGotAdmin
:-------------------------------------
REM  --> Check for permissions
    IF "%PROCESSOR_ARCHITECTURE%" EQU "amd64" (
>nul 2>&1 "%SYSTEMROOT%\SysWOW64\cacls.exe" "%SYSTEMROOT%\SysWOW64\config\system"
) ELSE (
>nul 2>&1 "%SYSTEMROOT%\system32\cacls.exe" "%SYSTEMROOT%\system32\config\system"
)

REM --> If error flag set, we do not have admin.
if '%errorlevel%' NEQ '0' (
    echo Requesting administrative privileges...
    goto UACPrompt
) else ( goto gotAdmin )

:UACPrompt
    echo Set UAC = CreateObject^("Shell.Application"^) > "%temp%\getadmin.vbs"
    set params= %*
    echo UAC.ShellExecute "cmd.exe", "/c ""%~s0"" %params:"=""%", "", "runas", 1 >> "%temp%\getadmin.vbs"

    "%temp%\getadmin.vbs"
    del "%temp%\getadmin.vbs"
    exit /B

:gotAdmin
    pushd "%CD%"
    CD /D "%~dp0"

cd assets
mklink /d ".\Core Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.coreunitysdk"
mklink /d ".\Event Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.eventunitysdk"
mklink /d ".\Lobby Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.lobbyunitysdk"
mklink /d ".\Login Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.loginunitysdk"
mklink /d ".\Net Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.netunitysdk"
mklink /d ".\VrInput Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.vrinputunitysdk"
mklink /d ".\Fade Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.fadeunitysdk"
mklink /d ".\Audio Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.audiounitysdk"
mklink /d ".\Quiz Unity Sdk"  "C:\Work\UnityEngineSDK\com.pixovr.quizunitysdk"
pause