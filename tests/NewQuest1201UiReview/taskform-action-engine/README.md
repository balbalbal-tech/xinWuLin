# Original TaskForm action integration

This isolated Godot 4.6.3 .NET project links the actual product `NewConfiguredQuest1201Client`, TaskForm/DialogueForm views and their guard models. The ten source assets are copied from the checkout by MSBuild, without changing the product resources. `Quest1201HarnessSupport.cs` is an explicit projection of only the world-position record and recoverable-error predicate from the pinned source; unrelated world startup is not under test. No fake Quest1201 implementation replaces a product class.

Build with the repository's Godot .NET SDK/package source, then run this directory with Godot `--headless`. There is no new player launcher or gameplay mode. The existing task-regression project covers 95 pure-model checks; this project covers 32 engine checks, including actual viewport mouse press/release on the original TaskForm action slot and original DialogueForm confirmation.

Server replies are deliberately synthetic and correctly scoped. The checks establish control wiring, intent preservation, Close/Back/Escape/focus/scope/NPC retirement, disabled/expired/repeated actions, late delivery, and send failure. They do **not** establish TCP/server persistence, Windows launch, human reading, GPU pixels or whole-world gameplay. A `PageIssued` fixture must use the existing 43-character completion nonce; a prior 32-character fixture was correctly rejected, then corrected without weakening product validation.

`verified-engine.log` records the successful run on .NET 8.0.415 and Godot 4.6.3 mono. The parent integration lane separately builds the full actual Client with the final combined patch.
