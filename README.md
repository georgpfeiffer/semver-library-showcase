# SemVer.Library.Showcase

A minimal .NET library that demonstrates how to wire up **automatic semantic versioning** for NuGet packages with [GitVersion](https://gitversion.net/), using both an Azure DevOps pipeline and a GitHub Actions workflow side by side.

The point of this repo is to be small enough to read in one sitting while showing the exact setup used in production library projects: a two-stage Test/Pack pipeline driven by GitVersion with prerelease labels derived from feature branch names.

## Repository layout

```
SemVer.Library.Showcase/
├── .azdo/
│   └── nuget-publish.yml         # azure devops pipeline (test + pack stages)
├── .config/
│   └── dotnet-tools.json         # pins gitversion.tool 6.1.0
├── .github/
│   └── workflows/
│       └── nuget-publish.yml     # github actions mirror of the azdo pipeline
├── src/
│   └── SemVer.Library.Showcase.Calculator/
│       ├── SemVer.Library.Showcase.Calculator.csproj
│       └── Calculator.cs
├── tests/
│   └── SemVer.Library.Showcase.Calculator.Tests/
│       ├── SemVer.Library.Showcase.Calculator.Tests.csproj
│       └── CalculatorTests.cs
├── Directory.Build.props         # shared tfm/analyzer/package metadata
├── Directory.Build.targets       # warnings as errors
├── GitVersion.yml                # branching + labelling config
├── global.json                   # .net sdk pin
├── nuget.config                  # nuget.org only
└── SemVer.Library.Showcase.slnx
```

## The library

`SemVer.Library.Showcase.Calculator` is intentionally trivial — a `Calculator` class with `Add`, `Subtract`, `Multiply`, and `Divide`. Just enough to have something to pack, build, and test.

## Versioning

Versions are calculated automatically by GitVersion from git history and tags — no manual version parameter anywhere.

- **Release versions** (e.g., `1.5.0`): published from `main` or `release/*` branches.
- **Prerelease versions** (e.g., `1.5.0-my-feature.3`): published from any other branch. The branch name becomes the prerelease label.
- **External-user branch prefix**: branches named `feature/ext<user>/<name>` have the `ext<user>/` prefix stripped before the label is derived, so `feature/extjohn/my-thing` produces `1.5.0-my-thing.N`.
- **Version bumps**: patch by default. Include `+semver: minor` or `+semver: major` in a commit message (or a PR title that becomes the squash-merge commit message) to bump minor or major instead.

The rules live in [`GitVersion.yml`](GitVersion.yml). It uses the `GitHubFlow/v1` workflow in `ContinuousDeployment` mode with a feature branch regex that captures the branch name group:

```yaml
feature:
  regex: ^(?:feature|features|bugfix|fix)[/-](?:ext\w+[/-])?(?<BranchName>.+)
  label: '{BranchName}'
  increment: Inherit
```

## How GitVersion is wired up

1. `.config/dotnet-tools.json` pins `gitversion.tool` 6.1.0 as a local tool.
2. Both pipelines run `dotnet tool restore` and then `dotnet dotnet-gitversion /output json /output buildserver` on a full clone (`fetchDepth: 0` / `fetch-depth: 0`) so GitVersion can see the full history and tags.
3. The computed `GITVERSION_SEMVER` is exported as `SEM_VERSION` and passed to `dotnet pack` via the `byEnvVar` versioning scheme (AzDO) or `-p:Version=` (GitHub Actions).
4. After a successful publish, the pipeline creates a git tag with the same version and pushes it back to the repo.

## Pipelines

### Azure DevOps — [`.azdo/nuget-publish.yml`](.azdo/nuget-publish.yml)

Two stages:

1. **Test** — installs .NET 8/9/10, restores tools, runs GitVersion, builds Debug, runs tests with coverage.
2. **Pack & Publish** (`dependsOn: Test`) — re-runs GitVersion, exports `SEM_VERSION`, builds Release, packs, pushes to nuget.org, and creates + pushes a git tag.

Publishing to nuget.org uses a `NuGetCommand@2` push against an external service connection — create a service connection named `NuGet.org` in Azure DevOps (Project Settings → Service connections → NuGet → ApiKey) before running the pipeline.

### GitHub Actions — [`.github/workflows/nuget-publish.yml`](.github/workflows/nuget-publish.yml)

Two jobs with the same shape: `test` and `pack` (with `needs: test`). The `pack` job packs the nupkg and uploads it as a workflow artifact so you can download it from the run summary.

A GitHub Packages push step is included but commented out — uncomment it (and add `packages: write` to the top-level `permissions:` block) to push to the repo's own GitHub Packages feed. No extra secrets needed; it uses the built-in `GITHUB_TOKEN`.

Both pipelines are `workflow_dispatch` / `trigger: none` — they only run when you start them manually.

## Try it locally

```bash
cd semver-showcase
dotnet tool restore
dotnet dotnet-gitversion            # prints the calculated version for your current branch
dotnet build
dotnet test
dotnet pack src/SemVer.Library.Showcase.Calculator -c Release -p:Version=1.0.0-local -o ./artifacts
```

The `dotnet dotnet-gitversion` call is the most instructive step — switch branches (e.g., `git switch -c feature/my-thing`) and re-run it to see the prerelease label change.

## Prerequisites

- .NET SDK 10.0+ (pinned in [`global.json`](global.json))
- A git working copy with at least one commit (GitVersion needs history to compute a version)
