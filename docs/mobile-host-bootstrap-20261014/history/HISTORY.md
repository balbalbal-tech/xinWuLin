# Preserved superseded attempt

The first actual Host run reached the legacy regression and failed `legacy_json_auth_unchanged`. The fixture generated a 33-character username while the unchanged original account rule admits at most32. The fixture was corrected to17 characters; no original authentication rule was relaxed. The stderr/stdout files preserve that failed attempt.

Subsequent complete runs passed. The final accepted source is the20-file independent review and the final Debug/Release37 real Host plus21 labelled synthetic client results in `../actual/`. Intermediate36/37-only runs are not the final acceptance.

The archived early integration manifest is deliberately stale and is not a publication seal. It predates final facade metadata/queue guards and omits two guard files. Use `../INTEGRATION_MANIFEST.json` and the publication manifest instead.
