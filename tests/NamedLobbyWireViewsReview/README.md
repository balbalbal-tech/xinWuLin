# Original Creator/Selector with real lobby codec

Default builds against the complete Client assembly. For component-only pre-integration testing use `CompileLobbyWireSources=true` and explicit source directories, with a baseline Client that does not already contain these types. Do not combine linked local sources with a full Client containing them (duplicate type conflicts).

Copy the already-published original creator/selector source descriptor and image/font resource closure to this test project's `assets/ui/source` exactly. Build with Godot 4.6.3 Mono, then run `Godot --headless --path tests/NamedLobbyWireViewsReview`. This tests original pointer controls with actual codec and synthetic transport only. No server, user account files, character roots or gameplay entry are created.
