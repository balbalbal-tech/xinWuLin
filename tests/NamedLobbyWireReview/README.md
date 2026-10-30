# Ordinary lobby wire client review

Build `shared/Jianxia2.Shared.csproj` first, then `dotnet run --project tests/NamedLobbyWireReview`. Tests link actual client state/adapter source and actual compiled shared protocol, not DTO mirrors. Override the source/assembly directory properties only for isolated overlays. This suite uses synthetic transport and strict actual wire codec; it is not real TCP, Main or durable root creation.

The older NamedLobbyStateReview 50 assertions were also rerun unchanged against these updated state sources. Named creation and original selectors remain prerequisites. Server shared Lobby/Join contracts are required; do not pair old shared DLLs.
