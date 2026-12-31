# Treg SDK

- Target .NET 10; package `tryAGI.Treg`, namespace `Treg`, client `TregClient`.
- Regenerate with `bash src/libs/Treg/generate.sh`. Never hand-edit `Generated/`. The AutoSDK CLI is pinned in `.config/dotnet-tools.json`.
- `openapi.upstream.json` keeps the upstream contract. `scripts/prepare-spec.py` drops administration and browser routes,
  names the operations and types the catalog and balance answers, which upstream leaves untyped.
- The catalog is public: `prepare-spec.py` marks its routes as keyless. Set security there, not with `--security-scheme`, which overrides it.
- `/call/{id}` takes any method, query and body, so `TregClient.Call.cs` is handwritten. It returns error answers instead of
  throwing, because an error can still be charged. Never add an automatic retry without an idempotency key.
- `dotnet test Treg.slnx --filter 'TestCategory!=Live'` runs the protocol checks. The live catalog example needs no key;
  the live call example needs `TREG_API_KEY` and uses the `:free` route only. Never put a key in a tracked file.
- Commit scoped paths directly to main and watch the triggered CI to completion.
