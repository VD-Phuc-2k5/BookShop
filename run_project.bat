@echo off
set MSBUILD="C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild"
set IIS_EXPRESS="C:\Program Files\IIS Express\iisexpress.exe"
set PROJECT_PATH="D:\BookShop\BookShop\BookShop.csproj"
set SITE_PATH="D:\BookShop\BookShop"

%MSBUILD% %PROJECT_PATH% /p:Configuration=Debug

%IIS_EXPRESS% /path:%SITE_PATH% /port:8080
pause
