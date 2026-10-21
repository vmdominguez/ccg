## Development

### Setup

Restore dotnet tools:

```bash
dotnet tool restore
```

Install Husky:

```bash
dotnet husky install
```

Set up submodules:

```bash
git submodule update --init
cd godot/.gdunit4
git sparse-checkout init --no-cone
# include only the addons directory from gdUnit4 (and exclude its test director)
git spare-checkout add '/addons/gdUnit4/*' '!/addons/gdUnit4/test/'
```

### Tests

#### Test Setup

This project uses [ImageSharp](https://docs.sixlabors.com/articles/imagesharp), which requires a license. Place your license in `sixlabors.lic` at the repository root before building or running tests. Test projects are configured to use it via `Directory.Build.props`.

For CI or a license stored elsewhere, set the `SixLaborsLicenseFile` MSBuild property to its path, for example:

```bash
dotnet test lib/Core.Test -p:SixLaborsLicenseFile=/secure/path/sixlabors.lic
```

The GdUnit4 C# tests require a Godot executable, configured via the `GODOT_BIN` environment variable:

```bash
GODOT_BIN=/path/to/godot dotnet test
GODOT_BIN=/path/to/godot dotnet test godot # run only godot tests
```

> **Note:** Tests in `lib` do _not_ require Godot, so can be run simply via dotnet:
> ```bash
> dotnet test lib/Core.Test
> ```

#### runsettings

Alternatively, configure the local executable path in a runsettings file before running them:

```bash
cp .runsettings.example .runsettings
```

Edit `.runsettings` and set `GODOT_BIN` to the path of the Godot Mono executable.

Run the tests through `dotnet test` with:

```bash
dotnet test godot --settings .runsettings
```

To invoke VSTest directly, build the Godot project first and then pass the generated assembly and the same runsettings file:

```bash
dotnet build godot
dotnet vstest godot/.godot/mono/temp/bin/Debug/ccg.dll --Settings:.runsettings
```

#### VS Code

The Microsoft C# extension's Test Explorer uses the workspace setting below to load the runsettings file:

```json
{
	"dotnet.unitTests.runSettingsPath": ".runsettings"
}
```

Add this to `.vscode/settings.json`. Create and configure `.runsettings` as described above, then reload the VS Code window before running the tests from the Testing view.

#### Coverage

Coverage is filtered by a data collector run settings in `coverage.runsettings`. **Ensure these filters are carried over into your local `.runsettings`.**.

Example of collecting Cobertura coverage report from a test run and generating an HTML report from it:

```bash
dotnet test --collect:"Code Coverage;Format=Cobertura"
dotnet tool run reportgenerator -reports:"**/TestResults/*/*.cobertura.xml" -targetdir:coverage-report -reporttypes:Html
```

Clean up `TestResults` directories and `coverage-report` before collecting again:

```bash
dotnet husky run --name clean-coverage
```
