$year = Read-Host "Year"
$day = Read-Host "Day"

$dayPadded = "{0:D2}" -f [int]$day

$dataDir = "tests/AdventOfCode.Tests/TestData/$year/Day$dayPadded"

if (-not (Test-Path $dataDir)) {
    Write-Host "Day does not exist: $dataDir"
    exit 1
}

Write-Host ""
Write-Host "Does Part 2 use different example input? (y/N)"

$differentInput = (Read-Host).Trim().ToLower()

if ($differentInput -eq "y") {
    Write-Host ""
    Write-Host "Paste Part 2 example input. End with two empty lines."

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

    $lines | Set-Content "$dataDir/input2.txt"
}

$part2 = Read-Host "Part 2 expected answer"

$part2 | Set-Content "$dataDir/part2.txt"

Write-Host ""
Write-Host "Created:"
Write-Host "  $dataDir/part2.txt"

if ($differentInput -eq "y") {
    Write-Host "  $dataDir/input2.txt"
}