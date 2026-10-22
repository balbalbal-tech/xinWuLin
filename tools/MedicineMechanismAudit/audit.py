"""Read-only mechanism coverage. Requires freshly generated real C# parser output.
No grant, account, inventory, source configuration, or runtime state is modified.
"""
import argparse, hashlib, json
from pathlib import Path
SHA='3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7'
BLOB='55597aab9f4d748a925bdc056cccb6c22c6d3dcb'
def digest(b): return hashlib.sha256(b).hexdigest()
def build(root, parser):
    source=root/'server-business/Online/MobileMedicine/Resources/usable.txt'
    raw=source.read_bytes()
    if digest(raw)!=SHA or hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()!=BLOB: raise ValueError('source identity')
    lines=raw.splitlines(); cells=[line.decode('gbk',errors='strict').split('\t') for line in lines]
    if len(cells)!=481 or any(len(c)!=30 for c in cells): raise ValueError('full 480 x 30 required')
    report=json.loads(parser.read_text())
    if report['SourceSha256']!=SHA or report['OriginalHeader']!=cells[0] or len(report['Rows'])!=480: raise ValueError('parser report provenance')
    readable={tuple(r['Identity']) for r in report['Rows'] if r['ParserReadable']}
    if readable!={('1','0','42'),('1','0','45'),('1','0','422')}: raise ValueError('parser capability set changed; review mechanisms')
    rows=[]
    for index,(c,r) in enumerate(zip(cells[1:],report['Rows']),2):
        if r['OriginalColumns']!=c or r['PhysicalLine']!=index or r['RawRowSha256']!=digest(lines[index-1]): raise ValueError('parser row provenance')
        if r['Identity']!=c[1:4] or r['ParserReadable']!=any(a['Readable'] for a in r['Attempts']): raise ValueError('parser decision consistency')
        identity=c[1:4]; admitted=identity in [['1','0','42'],['1','0','45']]
        rows.append({'physicalLine':index,'rawRowSha256':digest(lines[index-1]),'all30OriginalCells':c,'parserReadable':r['ParserReadable'],'classification':'NEW-adapter-admitted-with-legacy-v1' if admitted else 'parser-readable-no-grant-or-use-authority' if r['ParserReadable'] else 'missing-mechanism-or-unsupported-domain','actualGsFunctionBodyProven':False,'grantAuthorityAdded':False,'reasons':r['ReviewReasons']})
    labels={0:'definition-name -> NEW inventory metadata',1:'tuple identity',2:'tuple identity',3:'tuple identity',4:'numeric weight -> inventory metadata',5:'numeric price -> inventory metadata; no trading',6:'numeric maximum stack -> fixed v1 inventory guard, not supply quota',7:'supported symbol guard -> NEW effect dispatch',8:'percentage -> existing multiply/divide/clamp, original body unavailable',9:'must be empty; multi-effect absent',10:'must be empty; multi-effect absent',11:'must equal primary symbol; not independently executed twice',12:'must equal primary value; not independently executed twice',13:'must be empty; multi-effect absent',14:'must be empty; multi-effect absent',15:'must be empty; duration/tick absent',16:'must equal 1; replacement engine not implemented',17:'must equal -1; current NEW non-PK/status domain only',18:'preserved raw; no automatic GS sprite display',19:'preserved raw; no automatic GS sprite display',20:'preserved raw; not authoritative runtime use logic',21:'preserved raw; reserved semantics unavailable',22:'preserved raw; ground drop not implemented',23:'must be empty; script execution absent',24:'numeric SourceGrade metadata; role-level semantics unproven; NEW RequiredLevel0',25:'preserved raw; no trade operation authorized',26:'preserved raw; no discard operation authorized',27:'numeric SourceCooldown metadata; NEW closed domain skips timing, units unproven',28:'numeric SourceEffect metadata; not native effect-id dispatch',29:'preserved raw; value semantics unavailable'}
    paths=['server-business/Online/MobileImmediateMedicineCatalog.cs','server-business/Online/MobileMedicineDefinitionRegistry.cs','server-business/Online/BusinessStore.MobileRootMedicine.cs','server-business/Online/BusinessStore.MobileRootMedicineV2.cs','server-business/Online/BusinessServer.MobileRootMedicine.cs','server/GS/WalkStep/NewMobileRuntimeRegistry.MetricHealthRecovery.cs','server/GS/WalkStep/FiniteMetricHealthRecovery.cs','server/GS/WalkStep/FiniteMetricManaRecovery.cs','shared/MobileRootMedicineProtocol.cs','shared/MobileRootMedicineV2Protocol.cs','client/Networking/MobileBootstrap/MobileBootstrapClient.RootMedicine.cs']
    return {'schema':1,'source':{'repository':'balbalbal-tech/gs','commit':'5988037fa7f800370581c30c23d3b12a37655a9c','path':'settings/item/usable.txt','gitBlob':BLOB,'sha256':SHA,'bytes':len(raw)},'parserReportSha256':digest(parser.read_bytes()),'consumerSourcePins':[{'path':p,'sha256':digest((root/p).read_bytes())} for p in paths],'coverage':{'originalRows':480,'columnsPerRow':30,'parserReadable':sum(r['parserReadable'] for r in rows),'currentClosedRootTuples':2,'parserReadableButNotAuthorized':1,'unsupportedRows':477,'newPermissions':0,'originalPercentFunctionBodiesLocated':0},'columnConsumption':[{'zeroBasedIndex':i,'originalHeader':cells[0][i],'consumerMeaning':labels[i]} for i in range(30)],'nonTableRules':{'consumeQuantity':'NEW one per accepted use; not a column in usable.txt','grantLimit':'NEW once 100 per kind, 99+1, fixed instances4..7; maximum stack is NOT grant quota','v1':'frozen +63/+66 receipts, digest unchanged','v2':'source/row/definition SHA archived; 42/45 only; preserves v1 history','native':'Registry validates and commits already-calculated HP/MP; it does not prove original GS effect function behavior'},'instantPercentCandidates':[r for r in rows if r['all30OriginalCells'][7] in ('imme_life_percent_add','imme_mana_percent_add')],'rows':rows}
def main():
    p=argparse.ArgumentParser();p.add_argument('root',type=Path);p.add_argument('parser',type=Path);p.add_argument('output',type=Path);a=p.parse_args();root=a.root.resolve();parser=a.parser.resolve();output=a.output.resolve()
    # Audit outputs cannot overwrite any source file, even via symlink aliases.
    source=root/'server-business/Online/MobileMedicine/Resources/usable.txt'
    if output in {source.resolve(),parser} or output.exists(): raise ValueError('fresh audit output required; source aliases prohibited')
    result=build(root,parser);output.parent.mkdir(parents=True,exist_ok=True)
    with output.open('x') as f:json.dump(result,f,ensure_ascii=False,indent=2);f.write('\n')
    print('PASS full original cells and consumer source pins; '+json.dumps(result['coverage']))
if __name__=='__main__':main()
