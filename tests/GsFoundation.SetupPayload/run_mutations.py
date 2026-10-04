#!/usr/bin/env python3
"""Finite compiled mutations of our pure-memory producer/field consumer only."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PRODUCER=Path('server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs')
FIELDS=Path('server/GS/SetupPayload/Recovered_Mode0SetupFields.cs')
FILES=[PRODUCER,FIELDS,Path('server/GS/SetupPayload/GsFoundation.SetupPayload.csproj'),Path('server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs'),Path('server/GS/TransportBuffer/GsFoundation.TransportBuffer.csproj'),Path('tests/GsFoundation.SetupPayload/Program.cs'),Path('tests/GsFoundation.SetupPayload/GsFoundation.SetupPayload.Tests.csproj')]
MUTANTS=[
 ('clock_scalar_consumed_eagerly',PRODUCER,'NewLiveOutputLimit = liveOutputLimit;','NewLiveOutputLimit = liveOutputLimit; state = unchecked((uint)suppliedFirstUseEpochSeconds); clockConsumed = true;'),
 ('clock_top_bit_lost',PRODUCER,'state = unchecked((uint)suppliedFirstUseEpochSeconds);','state = unchecked((uint)suppliedFirstUseEpochSeconds) & 0x7fffffffU;'),
 ('wrong_recurrence',FIELDS,'value * 0x343fdU','value * 0x343fcU'),
 ('truncated_rng_output',FIELDS,'unchecked(value * 0x343fdU + 0x269ec3U);','unchecked(value * 0x343fdU + 0x269ec3U) & 0x7fffU;'),
 ('full_swap_instead_of_outer_swap',FIELDS,'(value >> 24) | (value << 24) | (value & 0x00ffff00U);','BinaryPrimitives.ReverseEndianness(value);'),
 ('second_state_not_advanced',PRODUCER,'uint second = Next(probe);','uint second = first;'),
 ('first_state_wrong_offset',PRODUCER,'buffers.NewWrite(temporary, 17, encoded);','buffers.NewWrite(temporary, 8, encoded);'),
 ('wrong_source_marker',PRODUCER,'buffers.NewWrite(temporary, 0, [0x20]);','buffers.NewWrite(temporary, 0, [0x21]);'),
 ('long_payload_accepted',FIELDS,'payload.Length != SourcePayloadBytes','payload.Length < SourcePayloadBytes'),
 ('second_marker_ignored',FIELDS,' || payload[1] != 0',''),
 ('zero_range_overwrites_source_byte',PRODUCER,'buffers.NewWrite(buffer, 2, bytes[..6]);','buffers.NewWrite(buffer, 2, bytes[..7]);'),
 ('missing_explicit_unread_zero_fill',PRODUCER,'FillUnread(temporary, 0, probe);','// MUTANT omits NEW unread-byte zero fill.'),
 ('failure_rolls_back_consumed_rng',PRODUCER,'// Keep every already-consumed clock/RNG step; do not invent rollback.','state = unchecked((uint)suppliedFirstUseEpochSeconds); clockConsumed = false; advances = 0;'),
 ('failed_temporary_leaked',PRODUCER,'temporary.Dispose(); probe?.Record(NewSetupStep.TemporaryReleased);','probe?.Record(NewSetupStep.TemporaryReleased);'),
 ('failed_map_entry_retained',PRODUCER,'if (result is not null) active.Remove(result);','// MUTANT keeps a ghost active entry after publication failure.'),
 ('foreign_owner_guard_missing',PRODUCER,'if (!payload.BelongsTo(this))','if (payload is null)'),
 ('peer_state_directions_not_reversed',FIELDS,'payload[8..12]','payload[17..21]'),
 # BEGIN SETUP_HEADROOM_MUTANTS
 ('header_forward_omitted',PRODUCER,'payload.WriteMode0Header(buffers);','/* MUTANT omits actual header write. */'),
 ('header_consumes_rng',PRODUCER,'payload.WriteMode0Header(buffers);','_ = Next(null); payload.WriteMode0Header(buffers);'),
 ('header_releases_private_buffer',PRODUCER,'payload.WriteMode0Header(buffers);','payload.WriteMode0Header(buffers); payload.ReleaseBuffer();'),
 # END SETUP_HEADROOM_MUTANTS
]
def main():
    output=ROOT/'runtime/gs-foundation/setup-payload/mutations';output.mkdir(parents=True,exist_ok=True)
    dotnet=os.environ.get('DOTNET','dotnet');results=[]
    for name,source,before,after in MUTANTS:
        original=(ROOT/source).read_text();assert original.count(before)==1,(name,original.count(before))
        trial=output/name;trial.mkdir(exist_ok=True)
        for p in FILES:
            dest=trial/p;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,dest)
        (trial/source).write_text(original.replace(before,after))
        build=subprocess.run([dotnet,'build','tests/GsFoundation.SetupPayload/GsFoundation.SetupPayload.Tests.csproj','-c','Release','-p:UseSharedCompilation=false','-m:1'],cwd=trial,capture_output=True,text=True,timeout=60)
        if build.returncode:raise RuntimeError(name+' did not compile; not a killed executable mutant\n'+build.stdout+build.stderr)
        run=subprocess.run([dotnet,'runtime/gs-foundation/setup-payload/bin/tests/Release/net8.0/GsFoundation.SetupPayload.Tests.dll'],cwd=trial,capture_output=True,text=True,timeout=30)
        if run.returncode==0:raise RuntimeError('SURVIVED '+name)
        diagnostic=next((s.strip() for s in (run.stdout+run.stderr).splitlines() if 'Exception:' in s),'nonzero executable result')
        results.append(dict(name=name,compiled=True,exitCode=run.returncode,diagnostic=diagnostic));print('KILLED '+name,flush=True)
    (ROOT/'docs/gs-foundation/setup-headroom/evidence/setup-payload-mutations.json').write_text(json.dumps({'sourceSha256':{str(p):hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in [PRODUCER,FIELDS]},'count':len(results),'allCompiledAndKilled':True,'nativeExecuted':False,'results':results},indent=2)+'\n')
if __name__=='__main__':main()
