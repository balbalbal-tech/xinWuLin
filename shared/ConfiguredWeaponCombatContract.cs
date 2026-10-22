using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;
// NEW finite test capability, independent of the immutable equip-only v2 manifest.
public static class ConfiguredWeaponCombatContract
{
 public const int Version=1;
 public const string CanonicalRules="NEW-configured-equipment-GS3-L1-v1;current-root-catalog-resolved-ordinary-GS3-only;"+
  "explicit-server-account-and-character-allowlist;isolated-save-directory;source-GS-full30-column-pinned;"+
  "NEW-capability-only-override-old-GS3-real1001-requirement-display-bridge;detail3-sharpness1-speed100-level1-route0;NEW-override-original-school-newbie-forbidden;"+
  "NEW-base10-cap0-flat0-percent0-injury0-known-zero-attack-modifiers-no-pet;existing-exact-Dacheng30-grant-HP105-MP110-accuracy120;"+
  "source-item-seed-time-quality-rebuild-physical-Type0;ordinary-X100;"+
  "NEW-hit120-dodge0-hitcap95-defense4-percent3-penetration10-series0,0-critical0-destiny0;"+
  "NEW-private-probability3877+29573-external1664525+1013904223;"+
  "source-missile71-existing-NEW-frame-adapter;no-pending-equip-or-attribute-change;"+
  "snapshot2-actual-ledger-member;owner5-first-accepted-cast-or-NEW-source-grant-permanent;legacy-cast1-unchanged;"+
  "equipment-v2-CombatEnabled-false-means-no-legacy-combat;no-implicit-grants;"+
  "NEW-source-v3-full30-current-trusted-registry-physical-cell9-only-other-rows-and-fields-fixed;"+
  "source-and-template-grant-and-combat-allowlists-separate-from-protocol-support;V3-bounded-select-view-real-definition-sha;current-auth-source-offer-max64-32768bytes-pure-preflight-atomic-commit";
 public static readonly string Sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(CanonicalRules+";equipment="+ConfiguredEquipmentManifest.Sha256+";dacheng-source="+MobileDachengPassiveContract.SourceSha256))).ToLowerInvariant();
 public static bool CompatibleCatalog(int version)=>version==MobileBladeRootCombatContract.ActionCatalogVersion;
 public static bool TryEvaluate(string? requested,string? equipment,int catalog,bool enabled,out string? accepted)
 {accepted=null;if(requested is null)return true;if(!enabled||requested!=Sha256||equipment!=ConfiguredEquipmentManifest.Sha256||!CompatibleCatalog(catalog))return false;accepted=Sha256;return true;}
}
