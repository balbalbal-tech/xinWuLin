# Explicit empty dynamic catalog for fixed-world v2

Server launch opt-in is dynamicCatalogMode="fixed-world-v2" with planVersion=2, explicit fixedPopulation initialization, and a separately supplied dynamic visualEvidenceSha256. Default null preserves the existing v1/nonempty rules. The selected mode is retained and compared on Revalidate.

Shared API SourceVisualCatalog.LoadForFixedWorldV2(configBytes,evidenceBytes,expectedEvidenceSha256) requires catalog/evidence schemaVersion2. It accepts all three sourceTemplates/clientDescriptors/mappings arrays empty together, or the pre-existing complete nonempty closure. Partial empty combinations fail. Ordinary Load overloads retain minimum-one arrays and unchanged pin checks. Empty catalogs still require the complete independently pinned metadata; no model or placeholder template is fabricated.

Startup only in this explicit mode takes the dynamic visual identity from the verified catalog.ConfigurationSha256 rather than a nonexistent template. Empty catalog with any source dynamic sort, template or attempt is rejected, never used to hide dynamic data. A real independently validated FixedPublicContract is mandatory. Mode-enabled Auth/Resume refuses a null fixed identity rather than silently downgrading to legacy. Old mode continues to allow null fixed requests. The existing 2970 codec already handles zero templates with zero instances and is not changed.

Client counterpart uses --mobile-dynamic-catalog-mode fixed-world-v2, all four fixed inputs and dynamic evidence pin. It must fully validate SourceFixedClientConfiguration before allowing empty SourceNpcClientConfiguration, match source inventory identities, and request/accept the full fixed identity. This server/shared batch depends on that separate client change.

No map projection, navigation, model mapping or capacity is supplied by this mode. GS100 泉州 still has unknown projection/independent input pins and no confirmed fixed visual mapping. No placeholder NPC or original cross-version foreign key is invented. Python schema/mode models passed; C# and game execution were not performed.
