# Playwright .NET (C#) - Page Object Model + Allure

Target site: https://automationexercise.com (register, login, cart, checkout, logout).

## Where things are configured
| What | Where |
|------|-------|
| **URL**, video on/off, screenshot-on-pass, timeout | `appsettings.json` (only place the URL exists) |
| **Login/registration details, card details, order comment** | `TestData/TestData.xlsx` (sheets `Users`, `Payment`) |
| Browser, number of parallel workers | `test.runsettings` |

Override the URL for one run without editing files: `BASE_URL=https://other-env.com dotnet test`

### Excel sheet notes
* `Users` sheet: one row per user, looked up by `Key` (`NewUser`, `InvalidUser`, add your own).
* `MakeEmailUnique = Yes` adds a random suffix to the email at runtime so each parallel test registers a fresh account.
  `No` uses the email exactly as typed (use it for an already-existing account).
* Edit `TestData/TestData.xlsx` in the project root; it is copied to the output folder on every build.

## One-time setup
```bash
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install
npm i -g allure-commandline        # needs Java 8+ (or scoop/brew install allure)
```

## Run
```bash
dotnet test                                          # parallel, headless chromium
dotnet test -- Playwright.BrowserName=firefox
dotnet test -- NUnit.NumberOfTestWorkers=6
HEADED=1 dotnet test                                 # PowerShell: $env:HEADED=1
allure serve bin/Debug/net8.0/allure-results
```

## Evidence (all inside bin/Debug/net8.0/)
```
screenshots/Passed|Failed|Skipped/   final screenshot of EVERY test (+ Steps/ for manual ones)
videos/Passed|Failed|Skipped/        one .webm video per test
allure-results/                      both are also attached to each test in the Allure report
```
Skipped tests: use `Assert.Ignore("reason")` inside the test to get a screenshot and video (see `SkippedExampleTests`).
The `[Ignore]` attribute prevents the test from starting, so nothing can be captured.
