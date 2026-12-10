# Azure Pipelines to GitHub Actions Migration — `CalculatorApi`

## Overview
This repository demonstrates an enterprise migration and optimization of a legacy **Azure Pipelines** build, test, and artifact-publishing workflow into an idiomatic **GitHub Actions** CI workflow running on a generally available GitHub-hosted runner (`ubuntu-latest`).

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
| `pool: vmImage: "windows-latest"` | `runs-on: ubuntu-latest` | Migrated to a Linux GitHub-hosted runner since `.NET 8.0` is cross-platform—cutting runner minute consumption by 50%, speeding up startup times, and enabling native Bash execution. *(Note: `windows-latest` + `MSBuild` can still be used if legacy native C++/COM `PlatformToolset=v143` dependencies exist.)* |
| Inline PowerShell downloading `dotnet-install.ps1` | `actions/setup-dotnet@v4` (`dotnet-version: '8.0.x'`, `cache: true`) | Eliminates brittle PowerShell download scripts in favor of an official Marketplace action with built-in NuGet dependency caching. |
| Inline PowerShell installing `vc_redist.x64.exe` | Removed (not required on cross-platform .NET 8 Linux builds) | Eliminates Windows-only Visual C++ Redistributable installation overhead (~30–45 seconds saved per run). |
| `NuGetToolInstaller@1` + `NuGetCommand@2` | Bash `dotnet restore --configfile nuget.config` | Replaces standalone `nuget.exe` tooling with native .NET CLI restore respecting `nuget.config`. |
| `VSBuild@1` (Build & Publish steps) | Bash `dotnet build` & `dotnet publish` | Builds in `Release` mode (`Any CPU`) and stages published artifacts into `$RUNNER_TEMP/artifact_staging` (equivalent to `$(Build.ArtifactStagingDirectory)`). |
| `VSTest@3` (with code coverage) | Bash `dotnet test --collect:"XPlat Code Coverage"` | Executes xUnit test assemblies with cross-platform code coverage and `.trx` test result logging. |
| `PublishBuildArtifacts@1` | `actions/upload-artifact@v4` | Publishes the staged output under the `CalculatorApi` artifact name. |

---

## How to Test the Workflow
1. Create a feature branch from `main` (e.g., `git checkout -b feat/test-ci`).
2. Push a change and open a **non-draft Pull Request** targeting `main` (or trigger manually via the **Actions** tab → **Run workflow**).
3. Verify all steps succeed and download the generated **`CalculatorApi`** artifact from the workflow summary page.

