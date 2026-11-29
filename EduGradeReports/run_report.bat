@echo off
chcp 65001 >nul
cd /d "%~dp0"

if not exist target\EduGradeReports.jar (
    echo JAR not found, building with Maven...
    call mvn -q -DskipTests package || exit /b 1
)

java -Dstdout.encoding=UTF-8 -jar target\EduGradeReports.jar %*