# Default1267 cold read-only status regression

This small current-source fixture compiles the production `NewDefault1267ClientState`
against the shared schema22 contract. It models the Host's documented cold-reopen
`ReadOnly` scope and checks that the client stays non-actionable while exposing a
one-time, clear status notice. The notice does not rebind the owner or permit writes.

Run from the repository root with .NET 8:

```sh
dotnet run --project tests/Default1267ColdReadOnlyNoticeCurrent/Default1267ColdReadOnlyNoticeCurrent.csproj
```

This is a state-machine regression, not a Godot UI or in-game acceptance test.
