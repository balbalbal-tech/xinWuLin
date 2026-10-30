# Ordinary character directory Entry smoke

Requires the named Store factory, character directory component, lobby wire server and matching normal client. This slice adds an **internal opt-in** to the existing Entry and launcher; it does not change either BAT default.

`dotnet run --project tests/OrdinaryCharacterLobbyEntrySmoke -- <repository-absolute-path> <new-test-parent> <actual-client-assets-root>`

The suite creates an empty local envelope, exercises conservative missing-credential/missing-directory rejection, rejects an existing character save unchanged, and starts the actual BusinessHost Entry process twice. Only a real authenticated lobby ConfirmCreate creates the named Career2 character. Selection uses the same connection and actual root. Join, complete roster ACK and authoritative Life verify map25 and normal InventoryRead/NpcStatus capability forwarding. The second process opens the same directory and selected character without re-creation.

Internal paired launcher option: `-CharacterDirectory` in ordinary ManualLevel/All31 mode. It uses `runtime/characters-ordinary-named-v1` only when SaveDirectory is not explicitly supplied. The client receives `--configured-world-character-directory=NEW-ordinary-character-lobby-v1` plus `--configured-world-character-directory-token-file`; the management credential is never passed as a character AccessToken. No extra BAT, profile picker, import, reset or old-save relabel is introduced.

The envelope requires an already-existing durable parent. Linux writes use the existing durability implementation, atomic no-replace publication and directory sync; Windows retains that implementation's process-only contract. This test is not a power-loss test. Windows runtime and PowerShell execution are not tested in this Linux environment. No credentials or private token files are publication artifacts.

The local build used the correct Shared project plus the Host sources and 84 frozen dependency assemblies. It is a private incremental verification, **not** a formal full-source Host/Client build. The repository-relative project above must be built in the final integrated tree. Actual Main UI creation/selection is a separate test owned by the client lane.

The first CLI fixture tried to connect immediately after the startup log (which precedes listener.Start), received ConnectionRefused and shut down cleanly. That failure is retained. The fixture now retries only ConnectionRefused for at most five seconds; no server authorization or state assertion was weakened.
