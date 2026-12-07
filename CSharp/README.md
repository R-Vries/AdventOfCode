# Advent of Code - C# framework

## Requirements
- .NET SKD >= 11

## Running a solution
1. Run `dotnet run --project .\src\AdventOfCode\AdventOfCode.csproj` from the CSharp directory
2. Enter the year and day of the solution to run, or leave empty (press enter) to run the current day

## Creating template files
Run `./new-day.ps1` to create a template Day Solver and automatically create a test case.
Run `part-2.ps1` to also create a test case for part 2.

## Testing
This project supports a testing suite for the puzzles. By creating the template files, test cases are automatically generated based on the provided test input and answer.
Run `dotnet test` to run all tests.

## Fetching input
The framework supports automatically fetching the input from the AoC website.
The session cookie is required, see the instructions from the general README for more details.