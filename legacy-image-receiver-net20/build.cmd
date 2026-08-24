@echo off
setlocal
set SOLUTION=%~dp0LegacyImageReceiver.sln

echo Building Legacy Image Receiver (.NET Framework 2.0)...

if exist "%WINDIR%\Microsoft.NET\Framework\v3.5\MSBuild.exe" (
  "%WINDIR%\Microsoft.NET\Framework\v3.5\MSBuild.exe" "%SOLUTION%" /t:Rebuild /p:Configuration=Release
  exit /b %ERRORLEVEL%
)

where msbuild.exe >nul 2>nul
if errorlevel 1 (
  echo ERROR: MSBuild 3.5 was not found. Install Visual Studio 2008 or a compatible .NET Framework SDK.
  exit /b 1
)

msbuild.exe "%SOLUTION%" /t:Rebuild /p:Configuration=Release
exit /b %ERRORLEVEL%
