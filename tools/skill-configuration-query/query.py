#!/usr/bin/env python3
"""Pinned, bounded, offline skill-record query. No Lua import, evaluation or runtime binding."""
from __future__ import annotations
import argparse
from dataclasses import dataclass
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import re
import stat
import sys
from types import MappingProxyType
import zlib

CATALOG_SHA256 = '893a19b3bf5fc1a478ffdb2142706cfcdc1457652550b132e3b7e51e17cdaf7a'
PUBLISHED_INPUT_COMMIT = 'd1e1b43dceaef920399412d5f3c6933dc2812647'
SOURCE_COMMIT = '5988037fa7f800370581c30c23d3b12a37655a9c'
MASTER_SHA = '6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5'
HELPER_SHA = '1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818'
INDEX_SHA = '0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c'
PARSERS = {1:'integer-points-default-or-explicit-Line-pinned-helper-v1',2:'integer-points-signed-int32-default-or-explicit-Line-v2',3:'integer-points-signed-int32-helper-observable-shapes-v3',4:'integer-points-signed-int32-helper-lua4-map-order-v4'}
CATEGORIES = ('SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB')
AUTHORITY = 'offline-source-skill-record-query-not-runtime-admission'
READABLE = {1:'literal-helper-line-data-only',2:'literal-int32-v2-data-only',3:'literal-pinned-helper-v3-data-only',4:'literal-pinned-lua4-setmap-v4-data-only'}
MAX_FILE = 2*1024*1024
MAX_CANONICAL = 12*1024*1024
MAX_TOTAL_FILE = 12*1024*1024
MAX_TOTAL_CANONICAL = 40*1024*1024
TABLE_DEFAULT_CATALOG_SHA256 = 'e56a9b00004168766f694af5103c659be591c5e575793a551b22240360126600'
TABLE_DEFAULT_INPUT_COMMIT = '4d281589319c35f14fbff15c333633f6e598af97'
TABLE_DEFAULT_AUTHORITY = 'empty-level-script-default-table-assignment-diagnostic-not-runtime-admission'

class IntegrityError(ValueError):
    pass

def check(ok, reason):
    if not ok:
        raise IntegrityError(reason)

def sha(data):
    return hashlib.sha256(data).hexdigest()

def git_blob(data):
    return hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()

def unique(pairs):
    result = {}
    for key, value in pairs:
        check(key not in result, 'duplicate_json_key')
        result[key] = value
    return result

def parse(data):
    try:
        result = json.loads(data, object_pairs_hook=unique, parse_constant=lambda _: (_ for _ in ()).throw(IntegrityError('nonfinite_json')))
    except (UnicodeError, json.JSONDecodeError, RecursionError) as e:
        raise IntegrityError('invalid_json') from e
    return result

def integer(value, low, high, reason):
    check(type(value) is int and low <= value <= high, reason)
    return value

def require_source(doc):
    check(doc.get('repository') == 'balbalbal-tech/gs' and doc.get('commit') == SOURCE_COMMIT, 'original_source_identity')

def read_pinned_bytes(root, entry, totals, *, raw=False):
    """No fallback: an absent/corrupt declared file rejects the entire load."""
    name = entry['path']; rel = PurePosixPath(name)
    check(not rel.is_absolute() and '..' not in rel.parts and '\\' not in name and str(rel) == name, 'input_path')
    size = integer(entry['bytes'], 1, MAX_FILE, 'compressed_file_budget')
    cap = integer(entry['canonicalBytes'], 1, MAX_CANONICAL, 'canonical_file_budget')
    totals[0] += size; totals[1] += cap
    check(totals[0] <= MAX_TOTAL_FILE and totals[1] <= MAX_TOTAL_CANONICAL, 'total_byte_budget')
    p = root
    for part in rel.parts:
        p = p / part
        check(not p.is_symlink(), 'symlink_input')
    try:
        # Nonblocking/no-follow open also rejects FIFOs and final-component races
        # without waiting on an external producer. Files are never created.
        check(stat.S_ISREG(p.lstat().st_mode), 'nonregular_input')
        fd = os.open(p, os.O_RDONLY | getattr(os, 'O_NONBLOCK', 0) | getattr(os, 'O_NOFOLLOW', 0))
        with os.fdopen(fd, 'rb') as f:
            check(stat.S_ISREG(os.fstat(f.fileno()).st_mode), 'nonregular_input')
            payload = f.read(size + 1)
    except OSError as e:
        raise IntegrityError('declared_input_missing_or_unreadable:'+name) from e
    check(len(payload) == size and sha(payload) == entry['sha256'] and git_blob(payload) == entry['gitBlob'], 'input_pin:'+name)
    data = payload
    if entry['format'] == 'gzip-json' and not raw:
        try:
            d = zlib.decompressobj(16+zlib.MAX_WBITS)
            data = d.decompress(payload, cap+1)
            check(len(data) <= cap and not d.unconsumed_tail, 'decompression_budget')
            # Do not call flush(): its length argument is not an output ceiling.
            # A complete single gzip member must already have reached EOF here.
            check(d.eof and not d.unused_data, 'gzip_frame_or_budget')
        except zlib.error as e:
            raise IntegrityError('invalid_gzip') from e
    else:
        check(entry['format'] == ('raw' if raw else 'json'), 'input_format')
    check(len(data) == cap and sha(data) == entry['canonicalSha256'], 'canonical_pin:'+name)
    return data

def read_pinned(root, entry, totals):
    return parse(read_pinned_bytes(root, entry, totals))

@dataclass(frozen=True)
class Record:
    category: str
    index: int
    value: str
    def json(self):
        return dict(category=self.category, index=self.index, value=self.value)

@dataclass(frozen=True)
class Observation:
    version: int
    parser: str
    artifact: str
    artifact_sha256: str
    status: str
    reason: str
    records: tuple[Record, ...]
    readable: bool
    def json(self):
        return dict(sourceVersion=self.version, parser=self.parser, artifact=self.artifact, artifactSha256=self.artifact_sha256, status=self.status, reason=self.reason, readable=self.readable, records=[r.json() for r in self.records])

@dataclass(frozen=True)
class Row:
    source_skill_id: int
    source_line: int
    raw_row_sha256: str
    maximum: int | None
    raw_level_script: str
    reference_status: str
    script_identity: tuple | None
    aliases: tuple[int, ...]

@dataclass(frozen=True, init=False, eq=False)
class SkillConfigurationIndex:
    """Immutable normalized data; query returns fresh JSON-ready structures."""
    def __init__(self, profile_version, rows, observations, summary, inputs):
        object.__setattr__(self, 'profile_version', profile_version)
        object.__setattr__(self, '_rows', MappingProxyType(rows.copy()))
        object.__setattr__(self, '_observations', MappingProxyType({k:tuple(v) for k,v in observations.items()}))
        object.__setattr__(self, '_summary_json', json.dumps(summary, sort_keys=True))
        object.__setattr__(self, '_inputs', tuple(inputs))
        object.__setattr__(self, '_table_defaults_json', None)
    def summary(self):
        return json.loads(self._summary_json)
    def table_default_diagnostic(self, source_skill_id):
        """Separate row diagnostic. No level parameter, literal merge or admission."""
        check(self._table_defaults_json is not None, 'table_default_diagnostic_not_declared')
        integer(source_skill_id, 1, 2147483647, 'query_source_id')
        result = dict(authority=TABLE_DEFAULT_AUTHORITY, diagnosticVersion=1,
                      diagnosticCatalogSha256=TABLE_DEFAULT_CATALOG_SHA256,
                      diagnosticInputCommit=TABLE_DEFAULT_INPUT_COMMIT,
                      sourceCommit=SOURCE_COMMIT, sourceSkillId=source_skill_id,
                      grantsRuntimeAdmission=False, literalRecordsMerged=False,
                      levelMaterialization='not-performed', diagnostic=None)
        row = self._rows.get(source_skill_id)
        if row is None:
            return dict(result, status='unknown-source-skill-id', available=False)
        result.update(sourceLine=row.source_line, rawRowSha256=row.raw_row_sha256,
                      originalMaxLevel=row.maximum, rawLevelScript=row.raw_level_script,
                      sourceReferenceStatus=row.reference_status)
        payload = self._table_defaults_json.get(source_skill_id)
        if payload is None:
            return dict(result, status='outside-empty-script-diagnostic-cohort', available=False)
        result.update(json.loads(payload))
        return dict(result, status='empty-script-default-table-diagnostic', available=True)
    def query(self, source_skill_id, level, version=None):
        version = self.profile_version if version is None else version
        integer(version, 1, 4, 'query_version')
        check(version <= self.profile_version, 'requested_layer_not_declared')
        integer(source_skill_id, 1, 2147483647, 'query_source_id')
        integer(level, 1, 1000, 'query_level')
        row = self._rows.get(source_skill_id)
        result = dict(authority=AUTHORITY, catalogSha256=CATALOG_SHA256, sourceCommit=SOURCE_COMMIT, publishedInputCommit=PUBLISHED_INPUT_COMMIT, profile='v'+str(self.profile_version), requestedVersion=version, sourceSkillId=source_skill_id, level=level, grantsRuntimeAdmission=False, tableDefaultMerge='not-performed-native-precedence-not-established', records=[])
        if row is None:
            return dict(result, status='unknown-source-skill-id', readable=False, history=[])
        result.update(sourceLine=row.source_line, rawRowSha256=row.raw_row_sha256, maxLevel=row.maximum, sourceReferenceStatus=row.reference_status, rawLevelScript=row.raw_level_script, aliases=list(row.aliases))
        if row.script_identity is not None:
            result['script'] = dict(zip(('upstreamPath','gitBlob','sha256','bytes'),row.script_identity))
        domain='unknown-source-maximum' if row.maximum is None else ('outside-source-level-domain' if level>row.maximum else 'inside-source-level-domain')
        result['levelDomainStatus']=domain
        if row.reference_status != 'indexed-not-downloaded-not-executed':
            reason='source-level-script-field-empty-default-merge-not-performed' if row.reference_status=='no-level-script' else 'source-script-path-not-present-in-pinned-index'
            return dict(result, status=row.reference_status, reason=reason, sourceVersion=None, parser=None, artifact='config/skills/source-script-index-v1.json', artifactSha256=INDEX_SHA, readable=False, history=[])
        if domain!='inside-source-level-domain':
            return dict(result, status=domain, readable=False, history=[])
        history = [x for x in self._observations[(source_skill_id,level)] if x.version <= version]
        check(bool(history), 'missing_baseline_observation')
        selected = history[-1]
        result.update(selected.json());result['history'] = [x.json() for x in history]
        return result

def records(value):
    check(type(value) is list and len(value) <= 6*63, 'record_count')
    output=[]; last=-1; counters=[0]*6
    for raw in value:
        check(set(raw)=={'category','index','value'} and raw['category'] in CATEGORIES, 'record_schema')
        ci=CATEGORIES.index(raw['category']);check(ci>=last, 'category_order');last=ci;counters[ci]+=1
        integer(raw['index'],1,63,'record_index')
        check(raw['index']==counters[ci] and counters[ci]<=63, 'record_index')
        text=raw['value'];check(type(text) is str and 0<len(text)<=319, 'record_string_budget')
        fields=text.split(',');check(len(fields)==(2 if ci<3 else 16) and re.fullmatch(r'[A-Za-z0-9_]{1,128}',fields[0]) is not None, 'record_shape')
        for item in fields[1:]:
            check(re.fullmatch(r'-?(0|[1-9][0-9]{0,9})',item) is not None, 'record_integer_format')
            integer(int(item),-2147483648,2147483647,'record_integer_domain')
        output.append(Record(raw['category'],raw['index'],text))
    return tuple(output)

def build_index(catalog, documents, profile_version):
    """Structural validation independent of hashes; used by pinned loader and negative tests."""
    expected=[x for x in catalog['inputs'] if x['version']<=profile_version]
    check(set(documents)=={e['path'] for e in expected}, 'declared_document_set')
    by_role={}
    for e in expected:by_role.setdefault(e['role'],[]).append(e)
    def one(role):
        check(len(by_role.get(role,[]))==1,'singleton_role:'+role)
        return documents[by_role[role][0]['path']]
    master=one('master');index=one('source-index');closure=one('baseline-closure')
    require_source(master['source']);require_source(index['source'])
    check(master.get('runtimeAdmissionChanged') is False and master['source']['sha256']==MASTER_SHA, 'master_source_pin')
    check(closure['sourceCommit']==SOURCE_COMMIT and closure['sourceIndex']['sha256']==INDEX_SHA and closure['runtimeAdmissionChanged'] is False, 'closure_source_pin')
    baseline={e['path']:e for e in by_role['baseline']}
    check(len(baseline)==22 and {a['path'] for a in closure['artifacts']}==set(baseline), 'baseline_catalog_closure')
    for a in closure['artifacts']:
        e=baseline[a['path']];check(a['sha256']==e['sha256'] and a['bytes']==e['bytes'],'baseline_catalog_pin')
    master_rows={};references={};source_scripts={};alias_owner={}
    for m in master['skills']:
        id=integer(m['sourceSkillId'],1,2147483647,'master_id');check(id not in master_rows,'duplicate_master_id')
        maximum=m['maxLevel'];check(maximum is None or type(maximum) is int and 1<=maximum<=1000,'master_maximum')
        fields={f['columnIndex']:f['raw'] for f in m['fields']};check(len(fields)==61 and len(m['fields'])==61,'master_fields')
        check(fields[0]==str(id) and m['costs']['levelScript']==fields[46],'master_field_identity')
        check(maximum is None or fields[2]==str(maximum),'master_maximum_identity')
        master_rows[id]=m
    check(len(master_rows)==2895,'master_count')
    for ref in index['references']:
        id=ref['sourceSkillId'];check(id in master_rows and id not in references,'reference_id')
        check(ref['sourcePath']==master_rows[id]['costs']['levelScript'],'reference_raw_path')
        if ref['status']=='indexed-not-downloaded-not-executed':check(ref['maxLevel']==master_rows[id]['maxLevel'],'reference_maximum')
        else:
            check(ref['status'] in ('no-level-script','missing-exact-path'),'reference_status')
            check((ref['sourcePath']=='')==(ref['status']=='no-level-script'),'no_script_raw_identity')
        references[id]=ref
    check(set(references)==set(master_rows),'reference_closure')
    for script in index['scripts']:
        path=script['path'];ids=script['sourceSkillIds'];check(path not in source_scripts and 0<len(ids)<=2895 and len(ids)==len(set(ids)),'script_identity_duplicate')
        for id in ids:
            check(id not in alias_owner and id in references and references[id].get('path')==path,'alias_identity')
            alias_owner[id]=path
        source_scripts[path]=script
    check(len(source_scripts)==2420 and len(alias_owner)==2835,'script_alias_counts')
    missing={r['sourceSkillId']:r for r in closure['unmaterializedRows']}
    check(len(missing)==60 and set(missing)==set(master_rows)-set(alias_owner),'unmaterialized_closure')
    for id,r in missing.items():check(r['status']==references[id]['status'] and r['sourcePath']==references[id]['sourcePath'],'unmaterialized_identity')
    rows={};observations={};identities={};layer_rows={};layer_levels={}
    def identity(raw):
        id=raw['sourceSkillId'];check(id in alias_owner,'unindexed_cohort_row');m=master_rows[id];s=raw['script'];base=source_scripts[alias_owner[id]]
        check(raw['sourceLine']==m['sourceLine'] and raw['rawRowSha256']==m['rawRowSha256'] and raw['maxLevel']==m['maxLevel'],'master_row_identity')
        check(s['upstreamPath']==base['path'] and s['gitBlob']==base['gitBlob'] and s['bytes']==base['bytes'],'script_original_identity')
        check(re.fullmatch('[0-9a-f]{64}',s['sha256']) is not None,'script_sha256')
        ident=(s['upstreamPath'],s['gitBlob'],s['sha256'],s['bytes'])
        check(id not in identities or identities[id]==ident,'overlap_script_identity')
        for other in base['sourceSkillIds']:
            check(other not in identities or identities[other]==ident,'alias_script_identity')
        identities[id]=ident
        return id
    for e in sorted((e for e in expected if e['role'] in ('baseline','cohort')),key=lambda e:(e['version'],e['path'])):
        v=e['version'];d=documents[e['path']]
        authorities={1:('source-literal-level-configuration-not-runtime-admission' if 'batch-03' in e['path'] else 'source-literal-level-inventory-not-runtime-admission'),2:'source-line-int32-cohort-not-runtime-admission',3:'source-helper-shape-cohort-not-runtime-admission',4:'source-lua4-map-order-cohort-not-runtime-admission'}
        check(d.get('schemaVersion')==1 and d.get('authority')==authorities[v] and d.get('runtimeAdmissionChanged') is False and d.get('parser')==PARSERS[v],'cohort_version')
        if v<=2:
            check(d['table']['sha256']==MASTER_SHA and d['helper']['sha256']==HELPER_SHA,'cohort_source_pins')
        if v==1:check(d['sourceRepository']=='balbalbal-tech/gs' and d['sourceCommit']==SOURCE_COMMIT,'baseline_original_source')
        if v==2:
            check(d['sourceIndex']['sha256']==INDEX_SHA,'v2_source_index_pin')
            # Batch-02 is a historical subset of the selected cumulative batch-03.
            # Its four promoted rows are checked against batch-03 identities below.
            name='config/skill-configuration/'+d['baselineFile']
            b=baseline.get(name)
            if name=='config/skill-configuration/literal-levels.batch-02.v1.json':
                check(d['baselineSha256']==d['baselineCanonicalSha256']=='a1b4ed62b8d33cba3d0a7311db6516ee5c905ac70f3f874373a625d319f17336','v2_historical_baseline_lineage')
            else:
                check(b is not None and d['baselineSha256']==b['sha256'] and d.get('baselineCanonicalSha256',d['baselineSha256'])==b['canonicalSha256'],'v2_baseline_lineage')
        if v>=3:
            check(d['sourceRepository']=='balbalbal-tech/gs' and d['sourceCommit']==SOURCE_COMMIT and d['sourceIndexSha256']==INDEX_SHA and d['masterSha256']==MASTER_SHA and d['helperSha256']==HELPER_SHA,'cohort_original_source')
            check(d['previousParser']==PARSERS[v-1],'cohort_previous_parser')
        if v==4:check(d['nativeDerivedElfSha256']=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf' and d['recordFieldsPerFlush']==31,'v4_native_source_pin')
        for raw in d['rows']:
            id=identity(raw);key=(v,id);check(key not in layer_rows,'duplicate_layer_row');layer_rows[key]=e['path']
            check(raw['execution']=='not-admitted-by-this-data','execution_boundary')
            if v==1:check(raw['rawLevelScript']==references[id]['sourcePath'] and raw['tableDefaultMerge']=='not-performed-native-precedence-not-established','baseline_raw_identity')
            if v==2:check(raw['previousStatus']=='integer_domain-under-million-v1','v2_previous_status')
            levels=raw['levels'];check(type(levels) is list and len(levels)==raw['maxLevel'],'partial_row_levels')
            seen=set()
            for l in levels:
                level=integer(l['level'],1,raw['maxLevel'],'level_domain');check(level not in seen,'duplicate_level');seen.add(level)
                rr=records(l['records']);status=l.get('status',READABLE[2] if v==2 else None);reason=l.get('reason','');readable=status==READABLE[v]
                if readable:check(reason=='','readable_reason')
                else:check(v in (1,3) and status in ('unsupported-literal-subset','unsupported-finite-integer-helper-domain') and type(reason) is str and reason.startswith('literal_skill_unsupported:') and not rr,'unsupported_records')
                obs=Observation(v,PARSERS[v],e['path'],e['sha256'],status,reason,rr,readable)
                prior=observations.get((id,level),[])
                if v==1:check(not prior,'baseline_overlap')
                else:
                    check(bool(prior),'cohort_without_baseline');old=prior[-1]
                    check(not old.readable or readable and old.records==rr,'inconsistent_readable_overlap')
                    if v==2:check(old.reason=='literal_skill_unsupported:integer_domain','v2_promotion_domain')
                    if v==4:check(old.reason=='literal_skill_unsupported:duplicate_key','v4_promotion_domain')
                observations.setdefault((id,level),[]).append(obs);layer_levels[v]=layer_levels.get(v,0)+1
    check({id for v,id in layer_rows if v==1}==set(alias_owner),'baseline_row_closure')
    if profile_version>=2:
        sh=one('v2-shards');declared={e['path']:e for e in by_role['cohort'] if e['version']==2 and 'pilot' not in e['path']}
        check({'config/skill-configuration/'+x['file'] for x in sh['shards']}==set(declared),'v2_shard_closure')
        for x in sh['shards']:
            e=declared['config/skill-configuration/'+x['file']];check(all(x[k]==e[k] for k in ('sha256','bytes','canonicalSha256','canonicalBytes')),'v2_shard_pin')
            dd=documents[e['path']];check(len(dd['rows'])==x['rows'] and sum(len(y['levels']) for y in dd['rows'])==x['levels'] and sorted(y['sourceSkillId'] for y in dd['rows'])==sorted(x['sourceSkillIds']),'v2_shard_rows')
        check(sum(v==2 for v,id in layer_rows)==289 and layer_levels[2]==2441,'v2_complete_cohort')
    if profile_version>=3:
        audit=one('rejection-audit');check(audit['helperSha256']==HELPER_SHA,'audit_helper');entry=by_role['rejection-audit'][0];audit_seen=set()
        for a in audit['scripts']:
            script=a['script'];path=script['upstreamPath'];check(path not in audit_seen,'duplicate_audit_script');audit_seen.add(path)
            check(path in source_scripts and a['sourceSkillIds']==source_scripts[path]['sourceSkillIds'],'audit_alias_identity')
            check(a['maximum']==max(master_rows[id]['maxLevel'] for id in a['sourceSkillIds']),'audit_maximum')
            readable=set(a['nowReadableLevels']);remaining={x['level']:x['reason'] for x in a['remaining']}
            check(len(remaining)==len(a['remaining']) and not readable.intersection(remaining) and readable|set(remaining)==set(range(1,a['maximum']+1)),'audit_level_closure')
            for id in a['sourceSkillIds']:
                check(tuple(script[k] for k in ('upstreamPath','gitBlob','sha256','bytes'))==identities[id],'audit_script_identity')
                for level,reason in remaining.items():
                    if level>master_rows[id]['maxLevel']:continue
                    history=observations[(id,level)];prior=[o for o in history if o.version<=3][-1]
                    check(not prior.readable,'audit_downgrades_readable')
                    if prior.version==3:check(prior.reason==reason,'audit_cohort_conflict')
                    else:
                        obs=Observation(3,PARSERS[3],entry['path'],entry['sha256'],'unsupported-pinned-helper-v3-audit',reason,(),False)
                        history.append(obs);history.sort(key=lambda o:o.version)
                for level in readable:
                    if level<=master_rows[id]['maxLevel']:check([o for o in observations[(id,level)] if o.version<=3][-1].readable,'audit_readable_missing')
        expected_audit={identities[id][0] for (id,level),h in observations.items() if not [o for o in h if o.version<=2][-1].readable}
        check(audit_seen==expected_audit and len(audit_seen)==12,'audit_script_closure')
        check(sum(v==3 for v,id in layer_rows)==10 and layer_levels[3]==169,'v3_complete_cohort')
    if profile_version>=4:check(sum(v==4 for v,id in layer_rows)==2 and layer_levels[4]==40,'v4_complete_cohort')
    # Aliases are separate rows, but each common script/level observation must agree.
    unique_levels={};unique_readable={};selected_counts={};unsupported_reasons={};historical_aliases={}
    for id,m in master_rows.items():
        ref=references[id];ident=identities.get(id);aliases=tuple(source_scripts[ident[0]]['sourceSkillIds']) if ident else ()
        rows[id]=Row(id,m['sourceLine'],m['rawRowSha256'],m['maxLevel'],ref['sourcePath'],ref['status'],ident,aliases)
        if ident is None:continue
        for level in range(1,m['maxLevel']+1):
            history=observations[(id,level)]
            for version in range(1,profile_version+1):
                historical=[o for o in history if o.version<=version][-1]
                hk=(ident[0],level,version);hs=(historical.readable,historical.reason,historical.records)
                check(hk not in historical_aliases or historical_aliases[hk]==hs,'inconsistent_historical_alias_level')
                historical_aliases[hk]=hs
            obs=history[-1];k=(ident[0],level);semantic=(obs.readable,obs.reason,obs.records)
            # Earlier profile status text may differ only by provenance, never by records/reason.
            check(k not in unique_levels or unique_levels[k]==semantic,'inconsistent_alias_level')
            unique_levels[k]=semantic;unique_readable[k]=obs.readable
            selected_counts[obs.version]=selected_counts.get(obs.version,0)+1
            if not obs.readable:unsupported_reasons[obs.reason]=unsupported_reasons.get(obs.reason,0)+1
    row_readable=sum(x[-1].readable for x in observations.values());unique_count=sum(unique_readable.values())
    check(len(observations)==29985 and len(unique_levels)==24210,'level_denominators')
    expected_counts={1:(27326,21776),2:(29767,24032),3:(29906,24151),4:(29946,24191)}
    check((row_readable,unique_count)==expected_counts[profile_version],'profile_coverage')
    summary=dict(authority=AUTHORITY,sourceCommit=SOURCE_COMMIT,publishedInputCommit=PUBLISHED_INPUT_COMMIT,profile='v'+str(profile_version),catalogSha256=CATALOG_SHA256,masterRows=2895,indexedMasterRows=2835,uniqueIndexedScripts=2420,aliasExtraMasterRows=415,masterRowsWithoutLevelScript=41,masterRowsMissingExactPath=19,masterRowsWithUnknownMaximum=sum(r.maximum is None for r in rows.values()),knownMaximumMasterRowLevels=sum(r.maximum or 0 for r in rows.values()),nonIndexedKnownMaximumMasterRowLevels=sum(r.maximum or 0 for r in rows.values() if r.script_identity is None),indexedMasterRowLevels=len(observations),readableMasterRowLevels=row_readable,unsupportedMasterRowLevels=len(observations)-row_readable,uniqueScriptLevels=len(unique_levels),readableUniqueScriptLevels=unique_count,unsupportedUniqueScriptLevels=len(unique_levels)-unique_count,selectedSourceVersionsByMasterRowLevel=selected_counts,unsupportedReasonsByMasterRowLevel=unsupported_reasons,inputFiles=len(expected),declaredVersions=list(range(1,profile_version+1)),grantsRuntimeAdmission=False)
    return SkillConfigurationIndex(profile_version,rows,observations,summary,[e['path'] for e in expected])

def join_table_defaults(index, projection, entries):
    """Identity join only: the existing pinned verifier owns the projection rules."""
    check(projection['schemaVersion']==1 and projection['authority']==TABLE_DEFAULT_AUTHORITY
          and projection['sourceCommit']==SOURCE_COMMIT and projection['masterSourceSha256']==MASTER_SHA
          and projection['sourceIndexSha256']==INDEX_SHA, 'diagnostic_source_identity')
    check(all(projection[k] is False for k in ('runtimeAdmissionChanged','literalArtifactsChanged','combinedQueryDefaultsChanged')),
          'diagnostic_scope')
    expected={sid for sid,row in index._rows.items() if row.reference_status=='no-level-script'}
    result={}
    for diagnostic in projection['rows']:
        sid=integer(diagnostic['sourceSkillId'],1,2147483647,'diagnostic_source_id')
        check(sid in expected and sid not in result,'diagnostic_duplicate_or_unselected_identity')
        row=index._rows[sid]
        check(diagnostic['sourceLine']==row.source_line and diagnostic['rawRowSha256']==row.raw_row_sha256
              and diagnostic['originalMaxLevel']==row.maximum
              and diagnostic['originalRawLevelScript']==row.raw_level_script=='', 'diagnostic_master_row_identity')
        check(diagnostic['levels']==[] and diagnostic['levelMaterialization']=='not-performed'
              and diagnostic['grantsRuntimeAdmission'] is False and diagnostic['completeSkillConfiguration'] is False,
              'diagnostic_level_or_admission')
        payload=dict(artifact=entries['projection']['path'],artifactSha256=entries['projection']['sha256'],
                     nativeEvidenceArtifact=entries['native-evidence']['path'],
                     nativeEvidenceSha256=entries['native-evidence']['sha256'],diagnostic=diagnostic)
        result[sid]=json.dumps(payload,ensure_ascii=False,separators=(',',':'))
    check(set(result)==expected and len(result)==41,'diagnostic_cohort_closure')
    return MappingProxyType(result)

def load_table_defaults(root, index, documents):
    """Optional dependency set; never called or inspected by a normal load."""
    catalog_entry=dict(path='table-default-diagnostic-catalog.v1.json',format='json',
                       bytes=2771,canonicalBytes=2771,sha256=TABLE_DEFAULT_CATALOG_SHA256,
                       canonicalSha256=TABLE_DEFAULT_CATALOG_SHA256,
                       gitBlob='b0c38c0e912b6fc66e0ef586bc312e34ad22cce2')
    catalog=read_pinned(Path(__file__).resolve().parent,catalog_entry,[0,0])
    check(catalog['schemaVersion']==1 and catalog['authority']=='optional-empty-script-default-table-diagnostic-input-catalog'
          and catalog['publishedInputCommit']==TABLE_DEFAULT_INPUT_COMMIT and catalog['sourceCommit']==SOURCE_COMMIT
          and catalog['baseCatalogSha256']==CATALOG_SHA256 and catalog['projectionAuthority']==TABLE_DEFAULT_AUTHORITY
          and catalog['runtimeAdmissionChanged'] is False,'diagnostic_catalog_schema')
    check(catalog['budgets']==dict(files=4,storedPerFile=256*1024,canonicalPerFile=256*1024,
                                  storedTotal=512*1024,canonicalTotal=512*1024),'diagnostic_catalog_budgets')
    inputs=catalog['inputs'];check(len(inputs)==4 and len({e['path'] for e in inputs})==4,'diagnostic_input_closure')
    entries={e['role']:e for e in inputs}
    check(set(entries)=={'verifier','projection','native-evidence','disassembly'},'diagnostic_role_closure')
    totals=[0,0];payloads={}
    for e in inputs:
        integer(e['bytes'],1,256*1024,'diagnostic_file_budget')
        integer(e['canonicalBytes'],1,256*1024,'diagnostic_canonical_budget')
        check(e['format']==('raw' if e['role'] in ('verifier','disassembly') else 'json'),'diagnostic_input_format')
        check(totals[0]+e['bytes']<=512*1024 and totals[1]+e['canonicalBytes']<=512*1024,'diagnostic_total_budget')
        payloads[e['role']]=read_pinned_bytes(root,e,totals,raw=e['format']=='raw')
    master_path,index_path=catalog['reusedBaseInputs']
    check(master_path=='config/skill-configuration/all-source-skills.v1.json.gz'
          and index_path=='config/skills/source-script-index-v1.json','diagnostic_reused_inputs')
    native=parse(payloads['native-evidence']);projection=parse(payloads['projection'])
    check(native['disassembly']['path']==entries['disassembly']['path']
          and native['disassembly']['sha256']==entries['disassembly']['sha256'],'diagnostic_disassembly_identity')
    # This is the exact published Python configuration verifier, not original
    # GS/Lua. All four optional files are hashed before compiling these bytes;
    # do not import a root-selected or second-read unpinned module.
    namespace={'__name__':'_pinned_empty_script_defaults_v1','__file__':str(root/entries['verifier']['path'])}
    exec(compile(payloads['verifier'],namespace['__file__'],'exec'),namespace)
    try:
        expected=namespace['project'](documents[master_path],documents[index_path],native)
    except (ValueError,KeyError,TypeError) as e:
        raise IntegrityError('diagnostic_verifier_rejected:'+str(e)) from e
    check(projection==expected,'diagnostic_projection_content')
    return join_table_defaults(index,projection,entries)

def load(root, profile='v4', *, table_defaults=False):
    check(type(table_defaults) is bool,'table_defaults_flag_type')
    check(type(profile) is str and profile in ('v1','v2','v3','v4'),'profile_not_declared')
    path=Path(__file__).with_name('input-catalog.v1.json')
    with path.open('rb') as f:raw=f.read(128*1024+1)
    check(len(raw)<=128*1024 and sha(raw)==CATALOG_SHA256,'catalog_identity')
    cat=parse(raw);check(cat['authority']==AUTHORITY and cat['schemaVersion']==1 and cat['publishedInputCommit']==PUBLISHED_INPUT_COMMIT and cat['sourceCommit']==SOURCE_COMMIT,'catalog_schema')
    check(cat['budgets']==dict(files=64,compressedPerFile=MAX_FILE,canonicalPerFile=MAX_CANONICAL,compressedTotal=MAX_TOTAL_FILE,canonicalTotal=MAX_TOTAL_CANONICAL),'catalog_budgets')
    check(len(cat['inputs'])<=64 and len({e['path'] for e in cat['inputs']})==len(cat['inputs']),'catalog_input_count_or_duplicate')
    version=int(profile[1]);check(cat['profiles'][profile]['declaredVersions']==list(range(1,version+1)),'catalog_profile')
    root=Path(root).resolve();totals=[0,0];docs={}
    for e in cat['inputs']:
        if e['version']<=version:docs[e['path']]=read_pinned(root,e,totals)
    index=build_index(cat,docs,version)
    if table_defaults:
        object.__setattr__(index,'_table_defaults_json',load_table_defaults(root,index,docs))
    return index

def main(argv=None):
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('root');p.add_argument('--profile',choices=('v1','v2','v3','v4'),default='v4');p.add_argument('--id',type=int);p.add_argument('--level',type=int);p.add_argument('--version',type=int);p.add_argument('--table-default-diagnostic',action='store_true');a=p.parse_args(argv)
    try:
        if a.table_default_diagnostic:
            check(a.id is not None and a.level is None and a.version is None,'table_default_diagnostic_requires_only_id')
        idx=load(a.root,a.profile,table_defaults=a.table_default_diagnostic)
        if a.table_default_diagnostic:
            result=idx.table_default_diagnostic(a.id)
        elif a.id is None and a.level is None:
            check(a.version is None,'version_requires_query');result=idx.summary()
        else:
            check(a.id is not None and a.level is not None,'query_requires_id_and_level');result=idx.query(a.id,a.level,a.version)
        print(json.dumps(result,ensure_ascii=False,separators=(',',':')));return 0
    except (IntegrityError,KeyError,TypeError,OSError) as e:
        print(json.dumps(dict(status='configuration-integrity-rejected',reason=str(e),grantsRuntimeAdmission=False)),file=sys.stderr);return 2

if __name__=='__main__':
    raise SystemExit(main())
