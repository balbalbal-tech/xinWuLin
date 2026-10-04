"""Exact, reviewable transformation of the two pinned published sources."""
import difflib,hashlib,json
from pathlib import Path
GENERAL='server/GS/MomentumGeneral/Recovered_MomentumGeneral.cs'
SPECIFIED='server/GS/MomentumSpecified/New_MomentumSpecified.cs'
E='docs/gs-foundation/momentum-owned-reader/evidence'
def once(text,before,after):
 if text.count(before)!=1:raise ValueError('non-unique exact source selector '+before)
 return text.replace(before,after,1)
def general(old):
 old=once(old,'public Recovered_MomentumGeneralObservation Recovered_ApplyGeneralAtA8d446(KIniFile ini)=>Apply(ini,null);','public Recovered_MomentumGeneralObservation Recovered_ApplyGeneralAtA8d446(KIniFile ini)=>Apply(ini,null);\n    public Recovered_MomentumGeneralObservation Recovered_ApplyGeneralAtA8d446(Recovered_IIniRead ini)=>Apply(ini,null);')
 old=once(old,'internal Recovered_MomentumGeneralObservation Apply(KIniFile ini,MomentumGeneralFaults? faults)\n    {','internal Recovered_MomentumGeneralObservation Apply(KIniFile ini,MomentumGeneralFaults? faults)=>Apply((Recovered_IIniRead)ini,faults);\n    internal Recovered_MomentumGeneralObservation Apply(Recovered_IIniRead ini,MomentumGeneralFaults? faults)\n    {')
 return once(old,'private void ExecuteQueries(KIniFile ini,MomentumGeneralFaults? faults)','private void ExecuteQueries(Recovered_IIniRead ini,MomentumGeneralFaults? faults)')
ENTRY='''    /// <summary>
    /// NEW composition of an already parsed, live resource-owned reader with the existing rule loop.
    /// Arguments and lease liveness are checked before ownership transfers. After that point this method
    /// always attempts the real lease Release, including rule-construction and loop failures.
    /// Returned owners hold independent rule/vector/map state; they never retain the reader.
    /// Release failure destroys any unpublished owner and wins over an in-flight loop exception,
    /// as with a CLR finally. The caller retains the lease/pool for terminal resource cleanup.
    /// This does not perform or claim native Open/Length/Read/FileRelease or the attempt flag.
    /// </summary>
    public static New_OwnedMomentumSpecified New_LoadParsedOwnedReaderAndRelease(Recovered_KIniLease lease,New_MomentumSpecifiedLimits? limits=null)
        =>LoadParsedOwnedReaderAndRelease(lease,limits??new(),null);
    internal static New_OwnedMomentumSpecified LoadParsedOwnedReaderAndRelease(Recovered_KIniLease lease,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)
    {
        ArgumentNullException.ThrowIfNull(lease);Validate(limits);_ = lease.Observe();
        New_OwnedMomentumSpecified? owner=null; // Ownership transfers after the checks above.
        try
        {
            try
            {
                owner=new(limits);faults?.CaptureOwner(owner);
                owner.RunParsedReader(lease,limits,faults);
            }
            catch(MomentumSpecifiedRefusal error) when(owner is not null){owner.failure=error.Message;owner.stage=New_MomentumSpecifiedStage.Stopped;}
            catch(MomentumSpecifiedInjectedFailure) when(owner is not null){owner.failure="NEW injected managed failure";owner.stage=New_MomentumSpecifiedStage.Stopped;}
            catch(OutOfMemoryException) when(owner is not null){owner.failure="NEW CLR allocation failure; retained actual owned prefix";owner.stage=New_MomentumSpecifiedStage.Stopped;}
            catch{owner?.Dispose();throw;}
            return owner!;
        }
        finally
        {
            try{lease.Dispose();}
            catch{owner?.Dispose();throw;} // No result escapes a failed real Release.
        }
    }
'''
def specified(old):
 old=once(old,'[assembly: InternalsVisibleTo("GsFoundation.MomentumSpecified.Tests")]','[assembly: InternalsVisibleTo("GsFoundation.MomentumSpecified.Tests")]\n[assembly: InternalsVisibleTo("GsFoundation.IniClearRecycle.Tests")]')
 old=once(old,'    private void At(New_MomentumSpecifiedStage point,MomentumSpecifiedFaults? faults)',ENTRY+'    private void At(New_MomentumSpecifiedStage point,MomentumSpecifiedFaults? faults)')
 start=old.index('            At(New_MomentumSpecifiedStage.ApplyGeneral,faults);');end=old.index('\n        }\n        finally{if(input is not null)Array.Clear(input.Bytes);}',start)
 loop=old[start:end]
 # Every original query/copy/order statement is retained. Only one indentation level is removed.
 method='    private void RunParsedReader(Recovered_IIniRead ini,New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)\n    {\n'+'\n'.join(line[4:] if line.startswith('    ') else line for line in loop.splitlines())+'\n    }\n'
 old=old[:start]+'            RunParsedReader(ini,limits,faults);'+old[end:]
 old=once(old,'    private void ParseWorldIds(New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)',method+'    private void ParseWorldIds(New_MomentumSpecifiedLimits limits,MomentumSpecifiedFaults? faults)')
 old=once(old,'internal int StopOccurrence=1,seen;','internal int StopOccurrence=1,seen;\n    internal bool ThrowUnexpectedAtStop;')
 return once(old,'{if(stage==StopStage&&++seen==StopOccurrence)throw new MomentumSpecifiedInjectedFailure();}','{if(stage==StopStage&&++seen==StopOccurrence){if(ThrowUnexpectedAtStop)throw new InvalidOperationException("NEW unexpected loop test failure");throw new MomentumSpecifiedInjectedFailure();}}')
def verify(root):
 data=json.loads((root/E/'shared-delta.json').read_text())
 for label,path,transform in [('General',GENERAL,general),('Specified',SPECIFIED,specified)]:
  before=(root/E/(label+'.before.cs.txt')).read_text();actual=(root/path).read_text();expected=transform(before)
  if actual!=expected:raise ValueError('outside exact '+label+' transformation')
  row=data[label]
  if hashlib.sha256(before.encode()).hexdigest()!=row['beforeSha256'] or hashlib.sha256(actual.encode()).hexdigest()!=row['afterSha256']:raise ValueError('delta hashes '+label)
  diff=''.join(difflib.unified_diff(before.splitlines(True),actual.splitlines(True),fromfile='before/'+path,tofile='after/'+path))
  if (root/E/(label+'.cs.diff')).read_text()!=diff:raise ValueError('delta diff '+label)
