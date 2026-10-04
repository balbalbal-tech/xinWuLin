#!/usr/bin/env python3
"""Read-only static draft check. Never applies patch, compiles, or executes GS/.NET."""
import argparse
import hashlib
import importlib.util
import json
import re
import struct
import sys

sys.dont_write_bytecode = True
from pathlib import Path

HERE = Path(__file__).resolve().parent

def require(condition, message):
    if not condition:
        raise ValueError(message)

def digest(data):
    return hashlib.sha256(data).hexdigest()

def patch_memory(patch_text, originals):
    """Apply exact hunks to in-memory strings only; no fallback or fuzzy matches."""
    lines = patch_text.splitlines(keepends=True)
    result = {}
    i = 0
    while i < len(lines):
        require(lines[i].startswith('--- '), 'expected old path')
        old_name = lines[i][4:].strip(); i += 1
        require(lines[i].startswith('+++ '), 'expected new path')
        new_name = lines[i][4:].strip(); i += 1
        require(new_name.startswith('b/server/GS/') and '..' not in new_name.split('/'), 'patch destination boundary')
        path = new_name[2:]
        require(path not in result, 'duplicate patch file')
        require(old_name == '/dev/null' or old_name == 'a/' + path, 'old path identity')
        original = [] if old_name == '/dev/null' else originals[path].splitlines(keepends=True)
        output = []; position = 0
        while i < len(lines) and lines[i].startswith('@@ '):
            match = re.fullmatch(r'@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@\n', lines[i])
            require(match is not None, 'exact unified hunk')
            old_start, old_count, new_start, new_count = [int(v) if v is not None else 1 for v in match.groups()]
            i += 1
            start = old_start - 1 if old_count else old_start
            require(position <= start <= len(original), 'ordered old hunk range')
            output.extend(original[position:start]); position = start
            require(len(output) == (new_start - 1 if new_count else new_start), 'new hunk position')
            consumed = produced = 0
            while i < len(lines) and not lines[i].startswith(('@@ ', '--- ')):
                line = lines[i]; i += 1
                require(line[0] in ' +-','hunk prefix')
                if line[0] in ' -':
                    require(position < len(original) and original[position] == line[1:], 'exact before context')
                    position += 1; consumed += 1
                if line[0] in ' +':
                    output.append(line[1:]); produced += 1
            require((consumed, produced) == (old_count, new_count), 'hunk counts')
        output.extend(original[position:]); result[path] = ''.join(output)
    return result

def check_code(texts):
    a = 'server/GS/AsyncStream/'
    n = 'server/GS/SetupSendLinuxX64/'
    formal = texts[n + 'New_LinuxFormalAccept.cs']
    ownership = texts[a + 'New_InstalledAsyncOwnership.cs']
    installed = texts[n + 'New_LinuxInstalledAsyncOwner.cs']
    epoll = texts[n + 'New_EpollRegistration.cs']
    session = texts[a + 'New_AsyncResourceSession.cs']
    access = texts[n + 'New_AsyncCandidateAccess.cs']
    arena = texts[a + 'New_UnpublishedAsyncArena.cs']
    ordered = ['New_AcceptCandidate(', 'New_SendMode0SetupOnce(', 'newFormalArena.NewConstruct()',
               'registration.AddUnpublished(', 'NewLinuxAsyncResourceCore.Recovered_Init(',
               'registration.NewValidateTransfer(', 'stream.NewCommitInstalledTransfer(', 'owner = preparedOutput;']
    positions = [formal.index(s) for s in ordered]
    require(positions == sorted(positions), 'actual fixed accept/setup/construct/ADD/Init/transfer order')
    retry = formal[formal.index('if (setup != 1)'):formal.index('NewFormalAcceptFault.AfterSetup')]
    require('candidate.Dispose();' in retry and 'continue;' in retry and 'return' not in re.sub(r'//[^\n]*','',retry), 'setup failure retries')
    require('return accepted == NewAcceptCandidateStatus.WouldBlock ? -2 : -1;' in formal, 'native helper return domain')
    require('return -1;' in formal and 'return 1;' in formal, 'later source failure/success domain')
    rollback = formal[formal.index('private void NewCleanupCallerState'):formal.index('internal void NewReleaseInstalled')]
    require(re.search(r'Recovered_UnInit\(stream, access\);\s*state.Rollback = NewFormalRollbackProgress.UnInitReturned;', rollback), 'immediate real UnInit-return journal')
    require('state.Rollback == NewFormalRollbackProgress.NotStarted' in rollback and 'NewAsyncResourcePhase.Uninitialized' not in rollback, 'no generic phase rollback shortcut')
    require(rollback.index('state.Rollback = NewFormalRollbackProgress.UnInitReturned;') < rollback.index('NewFormalCleanupFault.AfterUnInit'), 'fault follows committed rollback journal')
    tail = formal[formal.index('// JOINT COMMIT:'):formal.index('return 1;', formal.index('// JOINT COMMIT:'))]
    tail = re.sub(r'//[^\n]*','',tail)
    require(all(s not in tail for s in ['new ', 'throw ', 'inspection', 'Dispose(', 'Recovered_', 'Inject']), 'no fallible joint tail operation')
    require('state.SourceCallerDescriptor = -1;' in tail and 'state.SourceInitializedLocal = true;' in tail, 'source locals remain distinct observations')
    require('if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll();' in epoll, 'successful epilogue skips all retirement')
    require('newPublicationCommitted = true;' in installed, 'registration epilogue commit marker')
    require('NewRequireCreatingThread(); if (ended) return;' in session, 'revoked body session can unlock')
    require('RequireThread(); if (ended) return;' in access, 'revoked candidate access can unlock')
    require('newTransferredAway' in session and 'newTransferredAway' in access and 'newPublicationCommitted' in epoll, 'old borrowed authorities revoked')
    require('body.NewInstalledOwnership is not null ||' in arena, 'old public direct destruction blocked')
    knownness = arena[arena.index('public byte[] NewCopySourceKnownness'):arena.index('private void RequireOwner')]
    require(knownness.index('body.NewInstalledOwnership is not null') < knownness.index('return body.NewCopyKnownness();'), 'old knownness observation revoked')
    require('NewLinuxAsyncResourceRelease.Recovered_Release(stream, access);' in formal, 'installed lifetime uses real source Release')
    require('Session.Acquire(Arena, PreviousOwner, this)' in ownership, 'same physical arena member retained')
    require('NewAcquireCleanup' in installed and 'ObjectDisposedException.ThrowIf(acceptor.closed' not in installed, 'matching cleanup after acceptor shutdown')
    require('private const int NewFormalOwnerLimit = 32;' in formal and formal.index('NewReserveFormalState(inspection)') < formal.index('New_AcceptCandidate('), 'bounded preallocated cleanup ownership')
    require('~NewLinuxInstalledAsyncOwner' not in installed and 'Task.Run' not in formal, 'no added finalizer or reaper')
    for text in [formal, ownership, installed]:
        require('DllImport' not in text and 'NativeLibrary.Load' not in text, 'no new native resolver/import')
        require('.NewBodyForTest(' not in text and '.NewSnapshotForTest' not in text, 'no test getter in production chain')
    return 6

def verify_elf(elf, evidence):
    for row in evidence['regions']:
        expected = bytes.fromhex(row['bytes'])
        require(elf.read(int(row['address'],16),len(expected)) == expected, row['meaning'])
    for row in evidence['calls']:
        va = int(row['address'],16); data = elf.read(va,5)
        require(data[0] == 0xe8 and va + 5 + struct.unpack('<i',data[1:])[0] == int(row['target'],16), 'direct call target')
    for row in evidence['functions']:
        require(digest(elf.read(int(row['address'],16),row['size'])) == row['sha256'], row['name'])
    for address, names in evidence['aliases'].items():
        require(sorted({s['symbol'] for s in elf.symbols if s['address'] == int(address,16)}) == names, 'allocation/deallocation aliases')
    require(struct.unpack('<Q',elf.read(0x1c207a0,8))[0] == 0x4aa144, 'Release vtable slot')
    function = elf.read(0x4ab4e6,676)
    stores = [struct.unpack('<i',match.group(1))[0] for match in re.finditer(rb'\xc7\x45\xc8(.{4})',function,re.S)]
    require(stores == [-1,-2,1], 'exact source helper result-local assignments')

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source-root',type=Path,required=True)
    parser.add_argument('--elf',type=Path,required=True)
    args = parser.parse_args()
    manifest = json.loads((HERE/'draft-manifest.json').read_text())
    require(manifest['status'] == 'UNCOMPILED_UNTESTED_NOT_ACCEPTED_DRAFT','draft status')
    originals = {}
    for row in manifest['dependencies']:
        data = (args.source_root/row['path']).read_bytes()
        require(digest(data) == row['sha256'] and len(data) == row['bytes'],'baseline '+row['path'])
        originals[row['path']] = data.decode()
    patch = (HERE/'formal-accept.draft.patch').read_bytes()
    require(digest(patch) == manifest['patch_sha256'],'inert patch pin')
    changes = patch_memory(patch.decode(), originals)
    require(set(changes) == {row['path'] for row in manifest['changes']},'exact 5 shared / 3 new scope')
    require(sum(row['before_sha256'] is not None for row in manifest['changes']) == 5 and len(changes) == 8,'scope counts')
    for row in manifest['changes']:
        if row['before_sha256'] is not None:
            require(digest(originals[row['path']].encode()) == row['before_sha256'],'before pin')
        else:
            require(not (args.source_root/row['path']).exists(),'new path already exists')
        require(digest(changes[row['path']].encode()) == row['after_sha256'],'after pin')
    texts = {**originals,**changes}
    groups = check_code(texts)
    require(sum(text.count('.NewRecordReleaseUnInitReturned()') for text in texts.values()) == 1,'one production Release journal caller')
    evidence = json.loads((HERE/'source-evidence.json').read_text())
    reader_path = args.source_root/'tools/gs_network/verify_elf.py'
    require(digest(reader_path.read_bytes()) == evidence['reader_sha256'],'static reader pin')
    spec = importlib.util.spec_from_file_location('gs_static_reader',reader_path)
    module = importlib.util.module_from_spec(spec); spec.loader.exec_module(module)
    require(module.PIN == evidence['elf_sha256'],'ELF authority pin')
    verify_elf(module.Elf(args.elf),evidence)
    # In-memory negative checks exercise these static conditions only. They are
    # not compiled mutants and establish no runtime behavior.
    cases = [
        ('server/GS/SetupSendLinuxX64/New_LinuxFormalAccept.cs','state.Rollback = NewFormalRollbackProgress.UnInitReturned;','state.Rollback = NewFormalRollbackProgress.NotStarted;'),
        ('server/GS/SetupSendLinuxX64/New_LinuxFormalAccept.cs','if (setup != 1)','if (setup == 1)'),
        ('server/GS/SetupSendLinuxX64/New_EpollRegistration.cs','if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll();','registry.RetireAll();'),
        ('server/GS/AsyncStream/New_UnpublishedAsyncArena.cs','body.NewInstalledOwnership is not null ||','false ||'),
        ('server/GS/SetupSendLinuxX64/New_LinuxFormalAccept.cs','NewLinuxAsyncResourceRelease.Recovered_Release(stream, access);','NewLinuxAsyncResourceCore.Recovered_UnInit(stream, access);'),
        ('server/GS/SetupSendLinuxX64/New_LinuxFormalAccept.cs','private const int NewFormalOwnerLimit = 32;','private const int NewFormalOwnerLimit = 320;')]
    rejected = 0
    for path,old,new in cases:
        require(old in texts[path],'negative case target')
        changed = dict(texts); changed[path] = texts[path].replace(old,new,1)
        try: check_code(changed)
        except (ValueError,IndexError): rejected += 1
        else: raise ValueError('static negative survived')
    print(json.dumps({'status':'PASS_STATIC_ONLY_DRAFT','baseline_files':len(originals),'shared':5,'new':3,
        'code_check_groups':groups,'static_negative_cases_rejected':rejected,'elf_regions':len(evidence['regions']),
        'direct_calls':len(evidence['calls']),'function_hashes':len(evidence['functions']),
        'compiled':False,'dotnet_executed':False,'original_executed':False,'production_accepted':False},sort_keys=True))

if __name__ == '__main__':
    main()
