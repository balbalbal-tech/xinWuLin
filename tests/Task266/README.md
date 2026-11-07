# Isolated task266 profile

This opt-in NEW reconstruction profile is not default/shipping enablement. It binds original task261/262/263/264/266 source rows to the restored Unity NPC locations and exposes jade as grant/bag-view only. No original scripts are run, no jade combat/equip/use is enabled, and no real saves should be migrated into this profile.

Prepare with Python3 from any working directory:

    python3 tests/Task266/prepare-profile.py --output /absolute/fresh/task266-profile

The script reads sixteen pinned canonical source/config files and overlays exactly two reviewed files. It verifies every hash before creating the fresh output; never overwrites existing output or canonical resources. Input changes fail closed and require review of new pins.

Use the existing equipment-crossmap MobileBootstrap launcher/Host configuration with localhost, a fresh isolated --data-dir, and --starter-story-data pointing to the prepared directory. Explicit options tested: --mobile-bootstrap-profile new-mobile-two-player-equipment-crossmap-v1 --mobile-bounded-portal-lifetime true --mobile-multicorner-path true --mobile-manual-level-up true --mobile-starter-261 true --mobile-task-flow-version 4 --mobile-task-experience-rules-version 2. The existing Host also requires matching --mobile-bootstrap-projection, --business-data, --maps, --adventure-navigation, --mobile-navigation and --ordinary-growth-data/--ordinary-growth-experience-data inputs. Do not reuse real accounts or production saves.

Godot Business scene launch profile: --business-world-profile mobile-decompressed-bootstrap-v1 --mobile-repeated-v1 --mobile-ordinary-creature-v1 --mobile-equipment-crossmap-v1 --mobile-multicorner-path true --mobile-manual-level-up true --mobile-starter-261 true --mobile-task-flow-version 4.

Verified in the isolated candidate: full261→266 real Godot scene/mouse NPC and ground input, actual task/equipment pressed handlers, four bounded read-only State requeries, exactly ten persisted task receipts, EXP70 and one jade, clothing bag unopened and empty equipment. This is not individual mouse-button task activation, task273, every asynchronous interruption, or original full gameplay equivalence.
