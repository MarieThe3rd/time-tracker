@echo off
echo Starting Time Tracker...
start "Time Tracker" dotnet run --project src/TimeTracker.Web --launch-profile http
timeout /t 5 /nobreak >nul
start http://localhost:5004
