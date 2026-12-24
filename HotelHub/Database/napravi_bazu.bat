@echo off
cd /d "%~dp0"
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -f 65001 -i "01_hotelhub.sql"
pause
