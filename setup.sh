#!/bin/bash

echo "========================================"
echo "Dynamic Graph Connectivity - Setup"
echo "========================================"
echo ""

echo "Checking .NET installation..."
if ! command -v dotnet &> /dev/null
then
    echo "ERROR: .NET SDK not found!"
    echo "Please install .NET 8.0 SDK from: https://dotnet.microsoft.com/download"
    exit 1
fi

dotnet --version
echo ""
echo ".NET SDK found! Building project..."
echo ""

cd DynamicGraphConnectivity
dotnet build
if [ $? -ne 0 ]; then
    echo "ERROR: Build failed!"
    exit 1
fi

echo ""
echo "========================================"
echo "Build successful!"
echo "========================================"
echo ""
echo "Running tests..."
echo ""

cd ..
dotnet test DynamicGraphConnectivity.Tests
if [ $? -ne 0 ]; then
    echo "WARNING: Some tests failed!"
    exit 1
fi

echo ""
echo "========================================"
echo "All tests passed!"
echo "========================================"
echo ""
echo "Your project is ready to run!"
echo ""
echo "To run the application:"
echo "  cd DynamicGraphConnectivity"
echo "  dotnet run"
echo ""
