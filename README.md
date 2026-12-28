# ABOUT

This SDK contains a set of tools to enable the use of plugins in NetRisk.

The main project are the contracts that are used to define the interfaces the plugins must implement.

# INSTALLATION
Just clone the repository and use it as submodule to your project.


# CONTRACTS

Every plugin implements `INetriskPlugin`. Beyond that it implements one *capability* interface per
thing it does, and the host discovers it by that interface:

| Capability | Interface | What the host uses it for |
|---|---|---|
| Model extension | `INetriskModelPlugin` | Domain model extension points |
| Face recognition | `INetriskFaceIDPlugin` | Biometric enrolment and verification |
| Vulnerability classification | `INetriskVulnerabilityClassificationPlugin` | Severity/classification overrides |
| Report import | `Contracts.Importers.INetriskVulnerabilityImporterPlugin` | Ingesting scanner reports |
| Deduplication | `Contracts.Importers.IDeduplicationStrategyPlugin` | Finding identity strategies |
| **Secret vault ("secret grab")** | **`Contracts.Secrets.INetriskSecretVaultPlugin`** | **Resolving a stored secret *reference* to a live credential** |
| **Integration connector** | **`Contracts.Connectors.INetriskIntegrationConnectorPlugin`** | **Pulling assets, findings and scores from a vendor API on a schedule** |
| **UI extension** | **`Contracts.Extensions.INetriskUiExtensionPlugin`** | **Adding navigation items and windows to the desktop** |

## Secret vault plugins

A secret vault plugin lets NetRisk store a *reference* to a credential — "secret `db-prod`, field
`password`, in the vault" — instead of the credential itself. The host resolves the reference at the
moment of use and caches the value in obfuscated memory for a short, host-controlled TTL.

Three rules an implementation has to follow:

1. **Be stateless.** The host instantiates the plugin per lookup and passes everything through
   `SecretVaultContext`. A field set in one call is not reliably there in the next.
2. **Use `context.Http`, never your own `HttpClient`.** That is the only path subject to the host's
   SSRF policy and timeouts, and the only one a test can fake. An operator can paste any base URL
   into a vault connection; going through the host is what stops that from becoming a request to the
   cloud metadata endpoint.
3. **Never log or return a credential.** `SecretVaultTestResult.Message` and
   `SecretVaultException.Message` are both shown to an operator.

Minimal implementation:

```csharp
public class MyVaultPlugin : INetriskSecretVaultPlugin
{
    public string PluginName => "MyVaultPlugin";
    public string PluginVersion => "1.0.0";
    public string PluginDescription => "Reads secrets from MyVault";

    public string VaultKind => "myvault";
    public bool RequiresMachineId => false;

    public void Initialize(ILogger? logger) { }
    public void Dispose() { }

    public async Task<SecretVaultTestResult> TestConnectionAsync(SecretVaultContext ctx, CancellationToken ct = default)
    {
        var secrets = await ListSecretsAsync(ctx, ct);
        return SecretVaultTestResult.Ok($"Reached MyVault.", secrets.Count);
    }

    public Task<IReadOnlyList<VaultSecretDescriptor>> ListSecretsAsync(SecretVaultContext ctx, CancellationToken ct = default) => /* ... */;

    public Task<VaultSecretValue> GetSecretAsync(SecretVaultContext ctx, VaultSecretReference reference, CancellationToken ct = default) => /* ... */;
}
```

## Integration connector plugins

A connector pulls data from a vendor API into NetRisk: assets, findings, scores and exploit signals.
The plugin translates the vendor's wire format into normalised records and the host persists and
decides, so a connector never touches the database, the host's logger or a network path other than the
context's.

Rules an implementation has to follow:

1. **Be stateless.** Everything arrives in `ConnectorContext`; state that must survive a run is a cursor,
   handed back through `IConnectorSink.CommitStepAsync`.
2. **Use `ctx.Http`, `ctx.Logger` and `ctx.Secrets`.** Never your own `HttpClient`, a static logger or a
   cached credential. The host redacts every secret of the connection from what you return, but only
   exact values and a few encodings; redact strings you derive from a secret yourself.
3. **Stream, then commit.** Write assets, then findings, closures and signals in batches, and move a
   cursor only through `CommitStepAsync`: the host flushes what it buffered and saves the cursor only
   after that succeeded.
4. **Report what you drop.** A skipped record is `Warn(..., skipped: true)`, which makes the run partial.
5. **Version honestly.** Return `ConnectorContract.Major` and `.Minor`. The host refuses another major and
   a newer minor than its own.

The connection editor is declared with `PluginFieldSpec` on the new
`PluginScreen.IntegrationConnectionEditor`, using the `Secret` kind for credentials, `Minimum` and
`Maximum` for numbers, `ReadOnly` for a fixed value and `BindsSecrets` for a field that decides where
credentials are sent. Messages use keys into `ConnectorStringTable`, with `en-US` as the fallback.

The design and its rationale are the specification S2 of the
[Tenable plugin](https://github.com/ffquintella/netrisk-plugin-tenable-integration/blob/main/docs/specs/S2-connector-contract.md).

### Contributing controls to a host screen

Some screens are the plugin's in all but name — the secret picker and the vault connection editor
both exist to configure one particular vault. When a vault has a concept the fixed contract does not
name (BastionVault's per-environment KV v2 overrides; a namespace, a mount, a tenant elsewhere), the
plugin **declares** the control and the host **renders** it. Nothing executable crosses the boundary:
`Contracts.Ui` is data classes, and there is no way to ship a view from a plugin assembly.

```csharp
public IReadOnlyList<PluginFieldSpec> DescribeScreen(PluginScreen screen) =>
    screen == PluginScreen.VaultSecretSelector
        ? [new PluginFieldSpec
          {
              Key = "environment",
              Label = "Environment",
              Help = "Which environment's value this reference reads.",
              Kind = PluginFieldKind.Choice,
              OptionsDependOnSecret = true
          }]
        : [];

public async Task<IReadOnlyList<PluginFieldOption>> GetFieldOptionsAsync(SecretVaultContext ctx,
    PluginFieldQuery query, CancellationToken ct = default) => /* ask the vault */;
```

The operator's answers arrive in `VaultSecretReference.Options` (picker) and
`SecretVaultCredentials.Options` (connection editor), keyed by `PluginFieldSpec.Key`. Three rules
beyond the three above:

4. **Never put an option list in the declaration.** It depends on the credential, so it comes from
   `GetFieldOptionsAsync` with a `SecretVaultContext`.
5. **An option is metadata.** The no-values rule that governs `ListSecretsAsync` governs option
   lists too — never a secret, and never read a secret to build one.
6. **Keep the secret id opaque.** Anything beside the secret's identity goes in `Options`. If an
   earlier version of your plugin encoded something inside the id, keep accepting it on the read
   path and implement `NormalizeReference` so the host can retire it.

All three members are default-implemented, so a plugin built against an earlier SDK keeps loading
and its screens render unchanged.

The assembly name must end in `Plugin.dll` and the file goes in a subdirectory of the host's
`Plugins` folder — `Plugins/Secrets/` by convention for this capability.

## Reading the host's records

`Contracts.Data.IPluginDataReader` is how a plugin reads risks, vulnerabilities, incidents and hosts. The host
builds one reader for one query and disposes it when the query returns. There is no other supported way in: a
plugin that opens its own database connection is not reviewed, not audited and not bound by the user's scope.

What a call returns is always an intersection, and none of it is the plugin's to widen:

- the capability an administrator granted (`data.<family>.read`), at its field set, row cap and entities;
- the families the running source declares in the manifest's `reads`;
- the signed-in user's own permission on that module, and for incidents the user's face verification;
- the records inside that user's entity scope.

Rules an implementation has to follow:

1. **Expect a refusal.** `PluginCapabilityDeniedException`, `PluginPermissionDeniedException`,
   `PluginBudgetExceededException` and `PluginDataUnavailableException` are normal outcomes. Let them through and
   the host shows its own "not available" state.
2. **Treat null as "not there".** A record outside the user's scope reads as absent, and the host does not say which.
3. **Page with the cursor.** Pass `NextAfterId` back as `AfterId` until it is null. A page can be shorter than the
   limit asked for.
4. **Stay inside the budget.** One query has 10 calls, 2,000 rows and 10 seconds. Ask for a list once, not for a
   record at a time.
5. **Do not keep the reader**, or the records beyond what the answer needs. A reader used after its query returned
   throws `ObjectDisposedException`.
6. **Check `Detail` for null.** It is filled only when `detail` was granted.

`GetCallerPermissionsAsync` answers for the signed-in user only. `PluginCaller.Pseudonym` is a stable handle for
that person inside one plugin; it is not an identity and does not match the one another plugin gets.

## Extension plugins

An extension plugin adds navigation items and windows to the desktop. It ships no view: the windows are **declared** in a
manifest and the host draws them, and the plugin's code only answers the queries behind them. The complete, buildable
example is [samples/ExampleBoardPlugin](samples/ExampleBoardPlugin); NetRisk's own tests build it, load it and ask it for
every source.

### 1. The project

```xml
<PropertyGroup>
  <TargetFramework>net11.0</TargetFramework>
  <AssemblyName>ExampleBoardPlugin</AssemblyName>       <!-- must end in "Plugin" -->
  <EnableDynamicLoading>true</EnableDynamicLoading>
</PropertyGroup>
<ItemGroup>
  <EmbeddedResource Include="netrisk-plugin.json" LogicalName="netrisk-plugin.json" />
</ItemGroup>
<ItemGroup>
  <ProjectReference Include="path/to/netrisk-plugin-sdk/Contracts/Contracts.csproj">
    <Private>false</Private>
    <ExcludeAssets>runtime</ExcludeAssets>
  </ProjectReference>
</ItemGroup>
```

- **The manifest is embedded**, under exactly the logical name `netrisk-plugin.json`. The host reads it from the DLL
  without running anything in it, and ignores a file beside the DLL.
- **Never ship `Contracts.dll`.** The host brings its own. A second copy is a second set of interfaces, and the host would
  not recognise your plugin.
- **Give an extension its own package.** A host older than this contract cannot load a type that implements it, so an
  assembly that also holds a secret vault or a connector would lose those on that host.
- **Do not pass `-p:Version=` to the build.** It also stamps the `Contracts.dll` you build against, and a host whose own
  `Contracts` has a lower version then refuses the plugin with "Could not load file or assembly 'Contracts, Version=…'".
  Write `<Version>` in the plugin's project file instead.

### 2. The manifest

What a plugin declares is what an administrator reads and approves, so nothing outside it is available at run time.

| Member | Rule |
|---|---|
| `schema` | `1` |
| `id` | Lower-case, reverse-DNS style, such as `com.example.risk-board`. Approvals are stored under it: never change it and never reuse it for another plugin |
| `name`, `version` | Exactly the plugin's `PluginName` and `PluginVersion`; a difference refuses the plugin. The version is 2 to 4 numbers with dots, with no suffix |
| `publisher` | Who you say you are. The administrator sees it as *declared*, beside the signer the host verified |
| `minHostVersion` | Optional. The first NetRisk release that has what you use; an older host that reads manifests refuses the package and says why |
| `provides` | Every capability interface the assembly implements: `uiExtension`, and any other. One that is missing refuses the plugin |
| `capabilities` | What you ask for, each with `required` and, where it helps the decision, a `why` |
| `ui` | The navigation items and the windows |

The capabilities a plugin can ask for:

| Capability | Gives | Parameters |
|---|---|---|
| `ui.navigation` | The navigation items | `items` |
| `ui.windows` | The windows, and the queries behind them | `windows`; `linkHosts` for `link` components |
| `data.risks.read`, `data.vulnerabilities.read`, `data.incidents.read`, `data.hosts.read` | Reads through `IPluginDataReader` | `fieldSet` (`summary` or `detail`), `maxRows` (up to 500) |
| `data.permissions.read` | The signed-in user's own permissions | none |
| `net.outbound` | `context.Http`, to the hosts named | `hosts`: up to 5 exact names, https only |

Ask for the least that works. An administrator can refuse any capability, or grant it with fewer rows, `summary` instead of
`detail`, or some entities only; refusing a `required` one refuses the plugin. Mark as `required` only what the plugin
cannot do without, and expect the others to be absent. An update that asks for nothing new keeps the earlier answers
when the same trusted publisher signed it; any other update is reviewed again, and the installed version serves until then.

A window has `sources` and `components`. A source names the data families it `reads`, and a component shows one source:

| `kind` | Shows | The source fills |
|---|---|---|
| `text` | A paragraph of the manifest | — |
| `metrics` | Up to 8 tiles | `Metrics` |
| `table` | Up to 12 declared columns; a `rowAction` opens another of your windows | `Rows` |
| `detail` | Label and value pairs of one record | `Row` |
| `chart` | `bar`, `line` or `pie` | `Series` |
| `filters` | Inputs (`text`, `choice`, `toggle`, `number`, `date`) that reach every source of the window | — |
| `link` | A button that opens an https page of a granted host | — |

A column has a `format` (`text`, `number`, `date`, `datetime`, `percent`, `severity`, `status`, `boolean`) and a tile or a
status has a `tone` (`neutral`, `info`, `success`, `warning`, `danger`). There is no colour, no style and no markup to ask
for. A member or a value that schema 1 does not define refuses the package.

### 3. The query

```csharp
public async Task<PluginQueryResult> QueryAsync(PluginQueryRequest request, PluginQueryContext context, CancellationToken ct)
{
    var page = await context.Data.ListRisksAsync(new PluginRiskQuery { Limit = 200 }, ct);
    return new PluginQueryResult
    {
        Rows = page.Items.Select(risk => new PluginRow
        {
            Values = new Dictionary<string, PluginValue> { ["subject"] = risk.Subject, ["updated"] = risk.UpdatedAt },
            ActionValue = risk.Id.ToString(CultureInfo.InvariantCulture)
        }).ToList()
    };
}
```

Rules an implementation has to follow, beside those of *Reading the host's records*:

1. **Be stateless.** The host creates an instance for one query and disposes it, but a **static** field or a file outlives
   it, and queries of different people run at the same time. A row cached for one person and shown to another is a leak
   that the host cannot see. Do not cache records at all; key any other state on `context.Caller.Pseudonym`.
2. **Treat every parameter as a wish.** The host checks that `riskId` is a number, not that this person may see that risk.
   Read it again through `context.Data`, which answers null when they may not.
3. **Let the reader's exceptions through.** The host shows its own message for each. Any other exception is logged and shown
   as "the plugin failed": its text never reaches the screen.
4. **Never open a connection of your own**, to a database or to the network. `context.Data` and `context.Http` are the only
   paths the administrator approved and the only ones that are recorded.
5. **Never log the content of a record.** `context.Logger` writes to the host's log, which people read who may not see it.
6. **Say when an answer is not complete**, with `Message`. A source draws at most 1,000 rows, and one query reads at most
   2,000.

### 4. Installing it

Zip the build output without `Contracts.dll` and upload it in Admin → Plugins. The plugin does not run until an
administrator approves what its manifest asks for, and enables it. After that the navigation item appears for the people who
have the permission the window's data needs. A plugin without a manifest keeps working as before unless the installation
turned on `plugins_require_manifest`, which refuses it on every host.
