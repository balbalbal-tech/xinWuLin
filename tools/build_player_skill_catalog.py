#!/usr/bin/env python3
"""Rebuild source-listed player identities, never granting execution from names."""
import argparse,csv,hashlib,io,json,re
from collections import Counter
from pathlib import Path

def build(root, source):
    raw=source.read_bytes(); data=json.loads(raw); skills=data['skills']
    assert data['provenance']['sourceCommit']=='10997606fbcb870f23762487239e6a5fa9f7db72'
    gs_raw=(root/'server-business/Online/CombatSkills/Resources/native/skills.txt').read_bytes()
    gs={int(r['ID']):r for r in csv.DictReader(io.StringIO(gs_raw.decode('gb18030')),delimiter='\t') if r.get('ID','').isdigit()}
    generated=(root/'server-business/Online/CombatTest/CombatTestCatalog.Generated.cs').read_text()
    classes={int(m[0]):m[1] for m in re.findall(r'new\((\d+),.*?,"(root-candidate|derived-stage)",',generated)}
    icons=(root/'client/Business/CombatTestSkillIconCatalog.cs').read_text()
    bindings={}
    for m in re.finditer(r'new\((\d+), "((?:\\.|[^"\\])*)", (\d+), (\d+), (\d+), (\d+), "([^"]*)", (\d+), "((?:\\.|[^"\\])*)"\)',icons):
        g,name,faction,route,client,icon,key,origin,cname=m.groups();g=int(g);client=int(client)
        if g!=int(origin) or classes.get(g)!='root-candidate':continue
        r=gs[g]
        if r['Name']!=json.loads('"'+name+'"') or int(r['Faction'])!=int(faction) or int(r['Route'])!=int(route):raise ValueError('GS identity mismatch '+str(g))
        if client in bindings:raise ValueError('ambiguous player root '+str(client))
        bindings[client]=(g,key)
    careers={int(m[0]):(m[1],int(m[2]),int(m[3])) for m in re.findall(r'new\((\d+), "([^"]+)", (\d+), (\d+), "m_', (root/'client/Business/OriginalSkillUiCatalog.cs').read_text())}
    reviews={x['clientSkillId']:x['review'] for x in json.loads((root/'docs/player-skill-coverage/support-semantic-review.json').read_text())['skills']}
    roots=[];excluded=[]
    current={2359,2360,24,27,25,28,31,35,36,38,39,41,46,42,51,2458,116,722}
    for skill in skills:
        native=skill['native'];cid=native['spellID'];studies=skill['study'];flags=native['spellFlags']
        if not studies:
            excluded.append({'clientSkillId':cid,'name':skill['name'],'reason':'role-action-not-study' if skill['sourceRoleAction'] else 'medicine-or-non-study','sourceRoleAction':skill['sourceRoleAction']});continue
        assert skill['sourceStudySkill'] and all(s['spellid']==cid for s in studies)
        gids=[s['genreId'] for s in studies];match=bindings.get(cid);gid=match[0] if match else None;r=gs.get(gid)
        if flags['isPassive'] or not flags['isAttack']:lane='support'
        elif any(c in (1,8,16) for c in gids):lane='blade'
        elif any(c in (3,14,18) for c in gids) or skill['name']=='狂风爪':lane='unarmed'
        else:lane='weapons'
        # Human/source-reviewed exceptions; other flag-derived allocations remain provisional.
        reviewed_support={11068,11791,11794,11799,12084,12086,12088}
        reviewed_weapons={11058,11059}
        if cid in reviewed_support:lane='support'
        if cid in reviewed_weapons:lane='weapons'
        behavior=('self-support' if cid==11043 else 'direct-weapon-attack' if cid in reviewed_weapons else 'buff-or-control' if cid in reviewed_support else 'passive' if flags['isPassive'] else 'direct-attack' if gid in current else 'unreviewed')
        review='source-reviewed' if behavior!='unreviewed' else 'flag-derived-allocation-requires-semantic-review' 
        if cid in reviews:
            reviewed=reviews[cid]
            if reviewed!='AttackLaneNotSupport':lane='support'
            else:
                lane='blade' if any(c in (1,8,16) for c in gids) else 'unarmed' if any(c in (3,14,18) for c in gids) or skill['name']=='狂风爪' else 'weapons'
            behavior=reviewed
            review='source-description-reviewed; execution still separately gated'
        casts=skill['casts']; active=gid in current
        row={'clientSkillId':cid,'gsSkillId':gid,'name':skill['name'],'careers':[{'id':c,'name':careers[c][0],'gsFaction':careers[c][1],'gsRoute':careers[c][2]} for c in gids],
             'lane':lane,'effectiveBehavior':behavior,'semanticReview':review,'passive':flags['isPassive'],'unityAttackFlag':flags['isAttack'],'unityWeaponMask':native['spellLimitWeapons'],'gsWeaponMask':int(r['WeaponLimit']) if r and r['WeaponLimit'] else None,'gsType':int(r['Type']) if r and r['Type'] else None,
             'study':studies,'initialSkill':skill['initialSkill'],'iconKey':match[1] if match else None,'levels':len(skill['levels']),'sourceLevelStages':[{'levelId':l['spellLevelID'],'castId':l['spellCastID'],'spellStageTime':l['spellStageTime']} for l in skill['levels']],
             'castEvidence':[{'castId':c['id'],'name':c['castName'],'chantAction':c['animIdChant'],'goAction':c['animIdGo'],'ready':c['sfxReady'],'go':c['sfxGo'],'hit':c['sfxMissileHit'],'missile':c['sfxMissile'],'sound':c['soundGo'],'autoCastTiming':{'chantMs':c['chantTime'],'channelMs':c['channelTime'],'goMs':c['goTime']}} for c in casts],
             'coverage':{'ui':'source-study-slot-present','learning':'NEW-menu23-25-mode-grant-L1' if active else 'source-listed-no-current-ordinary-learning-grant',
                         'equipment':'real-equipped-item-gated' if active else 'not-verified-for-current-menu25',
                         'request':'original187-accepted-current-closed-root' if active else 'not-admitted-current-ordinary-chain',
                         'server':'NEW-primary-receipt-damage' if active else 'not-implemented-current-ordinary-chain',
                         'action':'implemented-source-action-current13' if active else 'source-name-only-not-runtime-asset-proof',
                         'effects':'partial-see-mobile-skill-coverage' if active else 'not-verified',
                         'hit':'one-primary-plus-closed-followup' if gid in (28,31) else 'one-primary' if active else 'not-implemented',
                         'cancel':'owned-root-197-cleanup-no-refund' if active else 'not-implemented'},
             'sourceGsScript':r['LvlSetScript'] if r else None}
        if gid in (42,51):
            row['coverage'].update(action='implemented-original-curves-and-audio',effects='original-prefab-dependencies-unresolved-no-substitute',hit='NEW-single-primary-source-children-not-restored',learning='NEW-menu23-25-trial-L1-not-source-teacher-conditions')
        if gid==42:
            row['coverage'].update(server='NEW-three-independent-wholecommit-impacts-source42-188-189-L1',
                hit='NEW-single-target-X30-X30-X85-at0-300-600ms-no190191-replacement',
                cancel='owned-root-197-no-later-ordinal-no-refund-cold-pending-terminated')
        if gid==51:
            row['coverage'].update(effects='Ready4-of6-source-systems-eight-particles;two-builtin-capacity0-and-Go-unimplemented')
        if gid==2458:
            row['coverage'].update(learning='NEW-menu23-25-trial-L1-not-source-teacher-conditions',
                equipment='real-equipped-blade1001',server='GS2458-primary-AtoE360-with-NEW-finite-owner-baseline-MP1',
                action='original-123-curves-1128-keys-silent-source-animation',
                effects='source-Ready-Go-Hit-and-sounds-empty-no-borrowed-effect',
                hit='NEW-single-primary-no2481-AggregatedQi-no2465-proc')
        if gid in (116,722):
            row['coverage'].update(
                learning='NEW-menu23-25-trial-L1-not-source-teacher-conditions',
                equipment='explicit-NPC24849-once-grant-real-source-item-'+('1009-instance8' if gid==116 else '1006-instance9'),
                server='source-Type0-L1-primary-real-equipped-source-snapshot-MP3-with-NEW-finite-five10-baseline',
                action='original-m1-full-keytail-and-source-194-channel-audio',
                effects='original-Ready-Go-missile-and-hit-particles-not-restored-no-substitute',
                hit='NEW-one-primary-noNext242-noSub243-noMissile69' if gid==116 else 'NEW-one-primary-noNext746-no-three-Missile400;positive176-original-yjpfqB',
                cancel='owned-root-197-cleanup-no-refund-cold-pending-terminated')
        if gid==30:
            row['coverage'].update(learning='existing-NEW-fresh-owner-source30-L1-once-grant',equipment='passive-owner-baseline-not-weapon-cast',request='passive-confirmation-no-187',server='source-HP5percent-MP10-accuracy20-once-known-baseline',action='passive-no-active-animation',effects='no-active-effect',hit='source-accuracy-contribution',cancel='not-applicable-passive-no-runtime-toggle')
        if gid==26:
            row['coverage'].update(learning='NEW-menu23-25-self-support-trial-L1',equipment='real-equipped-blade1001',request='original187-self-target-accepted',server='NEW-mp1-10sec-20percent-post-source-mitigation-not-original-GS-MP5-defense-formula',action='original-m1-curves-and-one-jzzA-on-owned-receipt',effects='golden-shield-particles-not-admitted-null-Sprite-emission-unresolved',hit='self-buff-no-NPC-damage',cancel='owned-self-197-cleanup-no-refund')
        roots.append(row)
    roots.sort(key=lambda x:x['clientSkillId']);assert len(roots)==374 and sum(len(x['study']) for x in roots)==395
    assert len({x['gsSkillId'] for x in roots if x['gsSkillId']})==362
    result={'schemaVersion':1,'source':data['provenance'],'unityExportSha256':hashlib.sha256(raw).hexdigest(),'gsSkillsSha256':hashlib.sha256(gs_raw).hexdigest(),
            'boundary':'374 unique source SpellStudy-listed roots, not 374 learned/executable skills; original studyStatus and maxLevel are preserved, including zero. Unity and GS weapon masks are distinct. No worlddb data is server combat authority.',
            'counts':{'rawUnityRecords':len(skills),'sourceListedPlayerRoots':len(roots),'sourceStudySlots':395,'gsExactMappedPlayerRoots':362,'unmappedPlayerRoots':12,'excludedNonStudy':len(excluded),'ordinaryDirectAttackDefinitions':len(current),'ordinarySelfSupportDefinitions':1,'existingPassiveOnceGrants':1,'sourceRootsWithoutCurrentOrdinaryGrant':len(roots)-len(current)-2,'lanes':dict(Counter(x['lane'] for x in roots))},'skills':roots,'excluded':excluded}
    out=root/'docs/player-skill-coverage';out.mkdir(parents=True,exist_ok=True)
    (out/'catalog.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    with (out/'catalog.csv').open('w',newline='',encoding='utf-8-sig') as f:
        w=csv.writer(f);w.writerow(['Unity ID','GS ID','Name','Careers','Lane','Effective behavior','Semantic review','Unity attack flag','Passive','Unity weapon mask','GS weapon mask','GS type','Learning','Request','Server','Action','Effects','Hit','Cancel'])
        for r in roots:w.writerow([r['clientSkillId'],r['gsSkillId'],r['name'],' / '.join(c['name'] for c in r['careers']),r['lane'],r['effectiveBehavior'],r['semanticReview'],r['unityAttackFlag'],r['passive'],r['unityWeaponMask'],r['gsWeaponMask'],r['gsType'],*(r['coverage'][k] for k in ('learning','request','server','action','effects','hit','cancel'))])
    def q(x):return json.dumps(x,ensure_ascii=False)
    lines=['// Generated by tools/build_player_skill_catalog.py. Source identities only; never an execution grant.','namespace Jianxia2.Shared;','public static partial class PlayerSkillCatalog','{',f'    public const string UnityExportSha256 = "{result["unityExportSha256"]}";','    private static readonly PlayerSkillSource[] SourceRows =','    [']
    for r in roots:
        lines.append(f'        new({r["clientSkillId"]},{r["gsSkillId"] or 0},{q(r["name"])},{q(r["lane"])},{str(r["passive"]).lower()},{str(r["unityAttackFlag"]).lower()},{r["unityWeaponMask"]},{r["gsWeaponMask"] if r["gsWeaponMask"] is not None else "null"},{r["gsType"] if r["gsType"] is not None else "null"},Array.AsReadOnly(new int[]{{{",".join(str(c["id"]) for c in r["careers"])}}})),')
    lines+=['    ];','}']; generated_out=root/'shared/PlayerSkillCatalog.Generated.cs'; generated_text='\n'.join(lines)+'\n'
    if not generated_out.exists() or generated_out.read_text()!=generated_text:generated_out.write_text(generated_text)
    return result
if __name__=='__main__':
    ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,default=Path(__file__).resolve().parents[1]);ap.add_argument('--unity-skills',type=Path,required=True);a=ap.parse_args();print(json.dumps(build(a.root,a.unity_skills)['counts'],ensure_ascii=False))
