# UltimateUtils - Ultimate Utils

## About
This is home to the following packages:

- UltimateUtils - [https://www.nuget.org/packages/UltimateUtils](https://www.nuget.org/packages/UltimateUtils)
- UltimateUtils.EF - [https://www.nuget.org/packages/UltimateUtils.EF](https://www.nuget.org/packages/UltimateUtils.EF)
- UltimateUtils.Abstraction - [https://www.nuget.org/packages/UltimateUtils.Abstraction](https://www.nuget.org/packages/UltimateUtils.Abstraction)

## Versions

The major version of the packages is the .NET version they support:

| Package version | .NET | EF Core (`UltimateUtils.EF`) | Branch |
|---|---|---|---|
| 11.x | .NET 11 | 11.0.0 or later | `main` |
| 10.x | .NET 10 | 10.0.0 or later | `release/10.x` |
| 9.x | .NET 9 | 9.0.0 or later | `release/9.x` |
| 8.x | .NET 8 | 8.0.11 or later | `release/8.x` |

- 7.x is the last version that supports .NET 8, 9 and 10 in a single package.
- ⚠️ Since the major version follows .NET, breaking changes can come in a minor version (e.g. from 10.0.x to 10.1.0).
- The same minor and patch version has the same changes in every major version. A number is skipped where a change does not apply.

### Releasing a change

1. Commit it to `dev`, raising `MinorPatch` in `Directory.Build.props`.
2. Cherry-pick the commit to each `release/*` branch with `git cherry-pick -x`, and correct the version in the commit subject.
3. Push the branches, including `main`, and then a tag for each version, e.g. `git tag v10.0.1 release/10.x` and `git push origin v10.0.1`.
   GitHub Actions publishes the packages to NuGet. Push the tags one by one: GitHub starts no workflow when more than three are pushed at once.

`DotNetMajor` in `Directory.Build.props` and the EF Core version in `Directory.Packages.props` differ between the branches.

## READMEs

Please check the following README files for each package:

- UltimateUtils - [README](https://github.com/UltimateUtils/UltimateUtils/blob/main/UltimateUtils/UltimateUtils/README.md)
- UltimateUtils.EF - [README](https://github.com/UltimateUtils/UltimateUtils/blob/main/UltimateUtils/UltimateUtils.EF/README.md)
- UltimateUtils.Abstraction - [README](https://github.com/UltimateUtils/UltimateUtils/blob/main/UltimateUtils/UltimateUtils.Abstraction/README.md)
