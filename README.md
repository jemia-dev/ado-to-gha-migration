# Azure Pipelines to GitHub Actions Migration — `CalculatorApi`

## Overview
This repository demonstrates an enterprise migration and optimization of a legacy **Azure Pipelines** build, test, and artifact-publishing workflow into an idiomatic **GitHub Actions** CI workflow running on a generally available GitHub-hosted runner (`windows-latest`).

---

## Repository Structure
```text
├── .github/
│   └── workflows/
│       └── ci-build.yml          # Optimized GitHub Actions CI workflow
├── src/
│   └── CalculatorApi/            # .NET 8.0 Web API sample application
├── tests/
│   └── CalculatorApi.Tests/      # xUnit test suite (*Tests.dll)
├── CalculatorSolution.sln        # Visual Studio Solution file
├── nuget.config                  # NuGet feed configuration
└── README.md                     # Migration architecture & optimization notes
```

---

## Key Migration Mappings & Optimizations

| Azure Pipelines Component | GitHub Actions Implementation | Optimization & Engineering Rationale |
| :--- | :--- | :--- |
| `trigger: none` & `pr: branches: include: [main]` (`drafts: false`) | `on: pull_request: branches: [main]` + job `if: github.event.pull_request.draft == false` | Preserves exact PR-only gating on `main` while skipping draft pull requests to conserve runner minutes. (`workflow_dispatch` is also enabled for manual verification.) |
| `pool: vmImage: "windows-latest"` | `runs-on: windows-latest` | Uses the generally available GitHub-hosted Windows runner required for `MSBuild` (`PlatformToolset=v143`) and `vstest.console.exe`. |
| Inline PowerShell downloading `dotnet-install.ps1` | `actions/setup-dotnet@v4` (`dotnet-version: '8.0.x'`) | Eliminates custom PowerShell download/verification scripts in favor of a maintained Marketplace action with built-in caching and deterministic SDK setup. |
| Inline PowerShell installing `vc_redist.x64.exe` | Replaced with lightweight registry verification in Bash | `windows-latest` GitHub-hosted runners include the Visual C++ 2015–2022 Redistributable (x64) out of the box. Eliminating the redundant download/install saves ~30–45 seconds per build. |
| `NuGetToolInstaller@1` + `NuGetCommand@2` | `nuget/setup-nuget@v2` + Bash `nuget restore` | Uses the official NuGet Marketplace action paired with a cross-platform Bash step referencing `nuget.config`. |
| `VSBuild@1` (Build & Publish steps) | `microsoft/setup-msbuild@v2` + Bash `msbuild` | Uses Microsoft's official MSBuild action to configure `PATH`, outputting binaries to `$RUNNER_TEMP/artifact_staging` (equivalent to `$(Build.ArtifactStagingDirectory)`). |
| `VSTest@3` (with code coverage) | Bash execution of `vstest.console.exe` | Discovers `*Tests.dll` (excluding `*TestAdapter.dll` and `obj/`) inside the staging directory and runs tests with `/EnableCodeCoverage`. |
| `PublishBuildArtifacts@1` | `actions/upload-artifact@v4` | Publishes the staged build output under the `CalculatorApi` artifact name. |

---

## How to Test the Workflow
1. Create a feature branch from `main` (e.g., `git checkout -b feat/test-ci`).
2. Push a change and open a **non-draft Pull Request** targeting `main` (or trigger manually via the **Actions** tab → **Run workflow**).
3. Verify all steps succeed and download the generated **`CalculatorApi`** artifact from the workflow summary page.

