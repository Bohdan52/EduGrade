@echo off
setlocal
chcp 65001 >nul
if "%SQL_SERVER%"=="" set SQL_SERVER=.\SQLEXPRESS
set RUN=sqlcmd -S %SQL_SERVER% -E -f 65001 -b -C

for %%F in (01_create_db1.sql 02_seed_db1.sql 03_create_db2.sql 04_export_import.sql) do (
    echo --- %%F
    %RUN% -i "%~dp0%%F"
    if errorlevel 1 (
        echo ПОМИЛКА у файлі %%F
        exit /b 1
    )
)
echo Готово.
endlocal