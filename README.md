# Azure Pipelines to GitHub Actions Migration

## Overview

This repository demonstrates the migration of an Azure Pipelines build and test workflow to GitHub Actions, using a sample .NET 8 application and a GitHub-hosted Windows runner.

## Workflow

The workflow:

1. Runs for pull requests targeting `main` and can also be started manually.
2. Skips the job for draft pull requests and runs it when a PR is marked ready for review.
3. Installs the .NET 8 SDK using `actions/setup-dotnet`.
4. Restores and builds the solution in Release configuration.
5. Builds solution outputs into an artifact staging directory.
6. Runs tests and collects coverage using Coverlet.
7. Uploads the build output and test results as separate artifacts.

## Migration Decisions

| Azure Pipelines | GitHub Actions | Notes |
| --- | --- | --- |
| `windows-latest` agent | `windows-latest` runner | Retains a Windows environment. |
| .NET installation script | `actions/setup-dotnet@v6` | Uses an official Marketplace action. |
| NuGet restore | `dotnet restore` | Uses the repository's `nuget.config`. |
| `VSBuild@1` | `dotnet build` | Builds the solution and stages its outputs. |
| `VSTest@3` | `dotnet test` with XPlat coverage | Produces TRX results and Cobertura coverage. |
| `PublishBuildArtifacts@1` | `actions/upload-artifact@v7` | Uploads the staged outputs as `CalculatorApi`. |

## Differences and Limitations

- Azure uses Visual Studio build tooling and runs staged test assemblies. GitHub uses the .NET CLI and tests the normal build output.
- Both workflows use a shared staging directory for solution outputs. Multiple projects can overwrite files with the same name.
- The Visual C++ Redistributable installation is omitted for this managed .NET sample. Native dependencies would need separate verification.
- Test projects need the `coverlet.collector` package for coverage collection.
- .NET 8 is retained to match the supplied pipeline, although it is out of support.

## Artifacts

- `CalculatorApi`: staged solution build outputs, including application and test binaries.
- `CalculatorApi-test-results`: TRX test results and coverage reports.

Artifacts are retained for seven days.

## Verification

The workflow was run manually on the Windows test branch. One test passed and the artifacts were uploaded. The test currently performs arithmetic inside the test itself, so it does not exercise the application; the coverage report shows 0% application line coverage.

To verify pull-request behavior:

1. Open a draft pull request targeting `main` and confirm the job is skipped.
2. Mark it ready for review and confirm the workflow runs.
3. Check the test results and download both artifacts from the run summary.
