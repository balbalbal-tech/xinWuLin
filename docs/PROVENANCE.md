# Provenance and redistribution scope

## Unity input

Repository: https://github.com/balbalbal-tech/jianxia2

Pinned commit: `10997606fbcb870f23762487239e6a5fa9f7db72`

Unity project version: `2021.3.45f2c1`. Full tracked-source inventory: 146,183 files / 4,818,884,045 bytes; no LFS pointer files. The source checkout was left unchanged. Historical documentation describing a larger original export is not substituted for the supplied revision.

## Reference server

Repository: https://github.com/balbalbal-tech/gs

Pinned commit: `5988037fa7f800370581c30c23d3b12a37655a9c`

Static inspection only. No original executable, native plugin or server operation was run. Operational/private deployment material is excluded. The new server is separately implemented and does not claim original binary compatibility.

## Assets

- Map GUID/path/texture provenance, counts and limitations: `client/assets/maps/conversion-manifest.json`, `client/assets/maps/failed-maps.json` and MAP_CONVERSION.md
- Character model/input/animation/texture evidence and unsupported inputs: `client/assets/characters/manifest.json` and its README
- 545 delivered Ogg files cover all 562 source audio paths: 17 AssetUse/Audio files are byte-identical to their OtherAssets/Audio counterparts and recorded as sourceAliases. Original audio and source-derived effect manifests reside beside those assets
- Converter source is included in `tools/`. It reads the pinned source without modifying it
- Background/UI, font, audio, textures and converted geometry derive from the supplied source. No claim is made that their copyright or third-party licenses become open source

The user authorized this migration into their specified repository. This project does not add an MIT/GPL/other blanket license over original assets or vendored third-party material. Owners must retain and follow applicable upstream rights for any subsequent redistribution.

## New implementation

The Godot integration, standalone server, explicit versioned protocol extension, configurable replacement game rules and verification harnesses are authored for this migration. Missing original world/script/text data was not invented as a legacy binary table. New numeric defaults and limitations are documented in NEW_VERSION_RULES.md, shared/PROTOCOL.md and SECURITY_AND_OPERATIONS.md.
