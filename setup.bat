@echo off
echo ========================================
echo Dynamic Graph Connectivity - Setup
echo ========================================
echo.

echo Checking .NET installation...
dotnet --version
if %errorlevel% neq 0 (
    echo ERROR: .NET SDK not found!
    echo Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo.
echo .NET SDK found! Building project...
echo.

cd DynamicGraphConnectivity
dotnet build
if %errorlevel% neq 0 (
    echo ERROR: Build failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo Build successful!
echo ========================================
echo.
echo Running tests...
echo.

cd ..
dotnet test DynamicGraphConnectivity.Tests
if %errorlevel% neq 0 (
    echo WARNING: Some tests failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo All tests passed!
echo ========================================
echo.
echo Your project is ready to run!
echo.
echo To run the application:
echo   cd DynamicGraphConnectivity
echo   dotnet run
echo.
echo Press any key to continue...
pause > nul
