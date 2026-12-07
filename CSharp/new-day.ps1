$year = Read-Host "Year"
$day = Read-Host "Day"

$dayPadded = "{0:D2}" -f [int]$day

Write-Host ""
Write-Host "Paste example input. End with two empty lines."

$lines = @()
$emptyCount = 0

while ($true) {
    $line = Read-Host

    if ($line -eq "") {
        $emptyCount++

        if ($emptyCount -ge 2) {
            break
        }
    }
    else {
        $emptyCount = 0
    }

    $lines += $line
}

$part1 = Read-Host "Part 1 expected answer"

$solverDir = "src/AdventOfCode/Years/Y$year"
$testDir = "tests/AdventOfCode.Tests/Y$year"
$dataDir = "tests/AdventOfCode.Tests/TestData/$year/Day$dayPadded"

New-Item -ItemType Directory -Force -Path $solverDir | Out-Null
New-Item -ItemType Directory -Force -Path $testDir | Out-Null
New-Item -ItemType Directory -Force -Path $dataDir | Out-Null

$solverFile = "$solverDir/Day$dayPadded.cs"
$testFile = "$testDir/Day$dayPadded`Tests.cs"

if (-not (Test-Path $solverFile)) {
@"
using AdventOfCode.Core;

namespace AdventOfCode.Years.Y$year;

public sealed class Day$dayPadded : Solver<object>
{
    public override object Parse(string input)
    {
        throw new NotImplementedException();
    }

    public override object Part1(object input)
    {
        throw new NotImplementedException();
    }

    public override object Part2(object input)
    {
        throw new NotImplementedException();
    }
}
"@ | Set-Content $solverFile
}

if (-not (Test-Path $testFile)) {
@"
using AdventOfCode.Years.Y$year;
using AdventOfCode.Core;

namespace AdventOfCode.Tests.Y$year;

public sealed class Day$dayPadded`Tests : DayTestBase
{
    protected override string Year => "$year";

    protected override string Day => "$dayPadded";

    [Fact]
    public void Part1()
    {
        ISolver solver = new Day$dayPadded();

        var actual =
            solver.Part1(Input).ToString();

        Assert.Equal(ExpectedPart1, actual);
    }

    [Fact]
    public void Part2()
    {
        if (ExpectedPart2 is null) 
        {
            return;
        }
        ISolver solver = new Day$dayPadded();

        var actual = solver.Part2(Part2Input).ToString();

        Assert.Equal(ExpectedPart2, actual);
    }
}
"@ | Set-Content $testFile
}

$lines | Set-Content "$dataDir/input.txt"
$part1 | Set-Content "$dataDir/part1.txt"

Write-Host ""
Write-Host "Created:"
Write-Host "  $solverFile"
Write-Host "  $testFile"
Write-Host "  $dataDir/input.txt"
Write-Host "  $dataDir/part1.txt"