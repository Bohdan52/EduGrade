@echo off
cd /d "%~dp0"
sqlcmd -S localhost\SQLEXPRESS -E -b -f 65001 -i 03_create_db2.sql || exit /b 1
sqlcmd -S localhost\SQLEXPRESS -E -b -f 65001 -i 04_export_import.sql