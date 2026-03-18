# JojiCouriers

A console-based courier delivery management system that calculates delivery costs with discount offers and estimates delivery times with optimal vehicle routing.

## Features

- **Cost Estimation**: Calculate package delivery costs with promotional offer support
- **Time Estimation**: Optimize delivery schedules based on vehicle capacity and speed
- **Interactive UI**: Spectre.Console-powered menu system for user interaction
- **Configurable**: Environment-based configuration with appsettings.json

## Prerequisites

- .NET 9.0 SDK or later

## Commands

### Build the Application
```bash
dotnet build
```

### Run the Application
```bash
# From the solution root
dotnet run --project src/JojiCouriers/JojiCouriers.csproj

# Or from the project directory
cd src/JojiCouriers
dotnet run
```

### Run Tests
```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test --verbosity normal

# Run tests for a specific project
dotnet test tests/JojiCouriers.Tests/JojiCouriers.Tests.csproj
```

### Clean Build Artifacts
```bash
dotnet clean
```

### Restore Dependencies
```bash
dotnet restore
```
