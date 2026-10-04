#!/usr/bin/env python3
"""Compile and execute bounded source mutants of our managed code only."""
import hashlib, json, os, shutil, subprocess
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
SOURCE = Path('server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs')
FILES = [SOURCE, Path('server/GS/TransportBuffer/GsFoundation.TransportBuffer.csproj'),
    Path('tests/GsFoundation.TransportBuffer/Program.cs'), Path('tests/GsFoundation.TransportBuffer/GsFoundation.TransportBuffer.Tests.csproj')]
MUTANTS = [
 ('zero_size_refused', 'requestedSize < 0 || requestedSize > Budget.PayloadBytes', 'requestedSize <= 0 || requestedSize > Budget.PayloadBytes'),
 ('wrong_headroom', 'public const int SourceHeadroomBytes = 8;', 'public const int SourceHeadroomBytes = 7;'),
 ('wrong_reported_size', 'ReportedSize = size;', 'ReportedSize = size + 1;'),
 ('missing_aggregate_byte_budget', ' || ownedBytes + backingSize > Budget.StorageBytes', ''),
 ('missing_body_count_budget', 'bodies.Count >= Budget.Buffers || ', ''),
 ('per_body_instead_of_total_reference_budget', 'if (references.Count >= Budget.References) throw', 'if (body.References >= Budget.References) throw'),
 ('missing_retain_increment', 'resultingCount = ++body.References;', 'resultingCount = body.References;'),
 ('premature_final_cleanup', 'if (remaining == 0)', 'if (remaining <= 1)'),
 ('missing_final_scrub', 'Array.Clear(bytes); // NEW actual clearing, absent from the source destructor.', '// MUTANT omits final scrub.'),
 ('missing_unpublished_scrub', 'if (bytes is not null) Array.Clear(bytes);', '// MUTANT omits unpublished scrub.'),
 ('retain_count_commits_before_failure', 'references.Add(retained, body);\n                Fail(probe, NewBufferFault.BeforeRetainPublication);\n                resultingCount = ++body.References;', 'references.Add(retained, body);\n                body.References++;\n                Fail(probe, NewBufferFault.BeforeRetainPublication);\n                resultingCount = body.References;'),
 ('missing_cross_owner_guard', 'if (!ReferenceEquals(reference.Owner, this))', 'if (ReferenceEquals(reference.Owner, null))'),
 ('duplicate_release_fabricates_count', 'new(Recovered_KgBufferReleaseStatus.AlreadyReleased, null)', 'new(Recovered_KgBufferReleaseStatus.AlreadyReleased, 0)'),
 ('missing_failed_body_rollback', 'bodies.Remove(body); body.Bytes = null;', 'body.Bytes = null;'),
 # BEGIN SETUP_HEADROOM_MUTANTS
 ('header_wrong_start', 'body.Bytes![SourceHeadroomBytes - 2] = 44;', 'body.Bytes![SourceHeadroomBytes - 1] = 44;'),
 ('header_wrong_total', 'body.Bytes![SourceHeadroomBytes - 2] = 44;', 'body.Bytes![SourceHeadroomBytes - 2] = 42;'),
 ('header_high_byte_not_written', 'body.Bytes![SourceHeadroomBytes - 1] = 0;', '// MUTANT preserves the poisoned high byte.'),
 ('header_wrong_size_accepted', 'if (body.RequestedSize != 42 || body.ReportedSize != 42)', 'if (body.RequestedSize < 0 || body.ReportedSize < 0)'),
 # END SETUP_HEADROOM_MUTANTS
]

def main():
    output = ROOT / 'runtime/gs-foundation/transport-buffer/mutations'; output.mkdir(parents=True, exist_ok=True)
    dotnet = os.environ.get('DOTNET', 'dotnet'); original = (ROOT / SOURCE).read_text(); results = []
    for name, before, after in MUTANTS:
        assert original.count(before) == 1, (name, original.count(before))
        trial = output / name; trial.mkdir(exist_ok=True)
        for path in FILES:
            dest = trial / path; dest.parent.mkdir(parents=True, exist_ok=True); shutil.copyfile(ROOT/path, dest)
        (trial/SOURCE).write_text(original.replace(before, after))
        build = subprocess.run([dotnet, 'build', 'tests/GsFoundation.TransportBuffer/GsFoundation.TransportBuffer.Tests.csproj', '-c', 'Release', '-p:UseSharedCompilation=false', '-m:1'], cwd=trial, capture_output=True, text=True, timeout=60)
        if build.returncode != 0: raise RuntimeError(name + ' failed compilation, not a killed executable mutant\n' + build.stdout + build.stderr)
        run = subprocess.run([dotnet, 'runtime/gs-foundation/transport-buffer/bin/tests/Release/net8.0/GsFoundation.TransportBuffer.Tests.dll'], cwd=trial, capture_output=True, text=True, timeout=30)
        if run.returncode == 0: raise RuntimeError('SURVIVED: '+name)
        diagnostic = next((line.strip() for line in (run.stdout+run.stderr).splitlines() if 'Exception:' in line), 'nonzero executable result')
        results.append(dict(name=name, compiled=True, executableExitCode=run.returncode, diagnostic=diagnostic))
        print('KILLED ' + name, flush=True)
    artifact = dict(sourceSha256=hashlib.sha256((ROOT/SOURCE).read_bytes()).hexdigest(), count=len(results), allCompiledAndKilled=True, nativeExecuted=False, results=results)
    (ROOT/'docs/gs-foundation/setup-headroom/evidence/transport-buffer-mutations.json').write_text(json.dumps(artifact, indent=2)+'\n')

if __name__ == '__main__': main()
