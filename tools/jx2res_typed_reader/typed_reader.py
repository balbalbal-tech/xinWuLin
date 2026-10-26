"""Bounded Unity 2019.4.40f1 typed reader worker; run through run_guarded.py.

Only explicitly selected native Unity data types are parsed. Game scripts, APKs,
assemblies, MonoBehaviours and original Lua are never loaded or executed.
"""
import argparse
from collections import Counter
import hashlib
import io
import json
import os
from pathlib import Path
import re
import resource
import stat
import sys

ROOT = Path(__file__).absolute().parent
sys.path.insert(0, str(ROOT))
import bounded_unityfs as fs
from reference_index import REFERENCE_CLASSES, collect_pointers, resolve_pointer

MiB = 1 << 20
LIMITS = dict(input_bytes=64*MiB, expansion_bytes=128*MiB, object_bytes=32*MiB,
              text_bytes=16*MiB, total_text_bytes=64*MiB, objects=50_000,
              report_bytes=2*MiB, output_file_bytes=32*MiB,
              memory_bytes=768*MiB, cpu_seconds=45, wall_seconds=60,
              subprocess_output_bytes=128*1024)
UNITY_VERSION = '2019.4.40f1'
UNITYPY_VERSION = '1.25.4'
ALLOWED_CLASSES = {142, 49, *REFERENCE_CLASSES}


def snapshot(path):
    with fs.safe_open(path) as f:
        before = os.fstat(f.fileno())
        fs.require(0 < before.st_size <= LIMITS['input_bytes'], 'input size budget exceeded')
        data = f.read(before.st_size + 1)
        after = os.fstat(f.fileno())
        fs.require(len(data) == before.st_size, 'input changed/truncated during snapshot')
        fs.require((before.st_dev, before.st_ino, before.st_size, before.st_mtime_ns, before.st_ctime_ns) ==
                   (after.st_dev, after.st_ino, after.st_size, after.st_mtime_ns, after.st_ctime_ns),
                   'input changed during snapshot')
    return data


def preflight(data):
    fs.require(0 < len(data) <= LIMITS['input_bytes'], 'input size budget exceeded')
    result = {'sha256': hashlib.sha256(data).hexdigest(), 'file_bytes': len(data)}
    fs.header(io.BytesIO(data), len(data), result)
    fs.require(result['unity_version'] == UNITY_VERSION, 'Unity version not admitted')
    fs.require(not result['object_index_preflight_issues'], 'UnityFS block/expansion preflight failed')
    fs.require(result['declared_expanded_bytes'] <= LIMITS['expansion_bytes'], 'expansion budget exceeded')
    fs.require(result['unused_data_region_bytes'] == 0, 'unaccounted UnityFS data bytes')
    previous_end = 0
    for node in sorted(result['directory'], key=lambda n: n['offset']):
        fs.require(node['offset'] >= previous_end, 'overlapping UnityFS directory nodes')
        previous_end = node['offset'] + node['bytes']
    # Do not carry the older directory-only parser's pending/blocked status forward.
    for key in ('class_id_index_status', 'assetbundle_m_container_status',
                'object_payloads_read', 'data_blocks_decompressed', 'internal_container_kind'):
        result.pop(key, None)
    return result


def validate_object(obj):
    a = obj.assets_file
    fs.require(a.unity_version == UNITY_VERSION and a.header.version == 21,
               'only Unity2019.4.40f1 SerializedFile v21 is admitted')
    fs.require(a.header.file_size == obj.reader.Length, 'SerializedFile declared length mismatch')
    fs.require(0 <= obj.type_id < len(a.types), 'object type index outside table')
    fs.require(a.header.data_offset <= obj.byte_start <= a.header.file_size and
               0 <= obj.byte_size <= min(LIMITS['object_bytes'], a.header.file_size - obj.byte_start),
               'object byte range outside file or budget')


def install_parser_guards():
    import UnityPy
    from UnityPy.files.ObjectReader import ObjectReader
    from UnityPy.helpers import TypeTreeHelper
    fs.require(UnityPy.__version__ == UNITYPY_VERSION, 'UnityPy version must match lock')
    TypeTreeHelper.read_typetree_boost = None
    original_from_reader = ObjectReader.from_reader
    original_read = ObjectReader.read_typetree

    def guarded_from_reader(cls, assets_file, reader):
        fs.require(len(assets_file.objects) < LIMITS['objects'], 'object count budget exceeded')
        obj = original_from_reader(assets_file, reader)
        validate_object(obj)
        fs.require(obj.path_id not in assets_file.objects, 'duplicate PathID in object table')
        return obj

    def guarded_read(self, *args, **kwargs):
        validate_object(self)
        fs.require(self.class_id in ALLOWED_CLASSES, 'object payload class not admitted')
        fs.require(self.serialized_type is not None and self.serialized_type.node is not None,
                   'embedded TypeTree required; no schema guessing or generator')
        fs.require(self.serialized_type.node.m_Type == self.type.name,
                   'embedded TypeTree root does not match ClassID')
        return original_read(self, *args, **kwargs)

    def no_external(*args, **kwargs):
        raise ValueError('external dependency search/loading prohibited')

    ObjectReader.from_reader = classmethod(guarded_from_reader)
    ObjectReader.read_typetree = guarded_read
    UnityPy.Environment.find_file = no_external
    UnityPy.Environment.load_folder = no_external
    UnityPy.Environment.load_zip_file = no_external
    return UnityPy


def prohibit_network_and_subprocess():
    def hook(event, args):
        if event.startswith('socket.') or event in ('subprocess.Popen', 'os.system', 'os.posix_spawn', 'os.posix_spawnp'):
            raise PermissionError('reader worker prohibits network/subprocess activity')
    sys.addaudithook(hook)


def safe_write(outdir_fd, name, data, cap):
    fs.require(re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9_.-]{0,150}', name) is not None,
               'output must be a fixed simple basename')
    fs.require(len(data) <= cap, 'output file byte budget exceeded')
    fd = os.open(name, os.O_WRONLY | os.O_CREAT | os.O_EXCL | os.O_NOFOLLOW, 0o600, dir_fd=outdir_fd)
    with os.fdopen(fd, 'wb') as output:
        output.write(data)


def inspect(data, outdir_fd, expected_sha=None, expected_bytes=None, expected_git_blob=None, expected_raw=None):
    bundle = preflight(data)
    UnityPy = install_parser_guards()
    from fsspec.implementations.memory import MemoryFileSystem
    prohibit_network_and_subprocess()
    env = UnityPy.Environment(data, fs=MemoryFileSystem(), path='')
    fs.require(env.typetree_generator is None, 'TypeTreeGenerator is prohibited')
    report = dict(schema='jx2res-unity-typed-readonly-v1', status='typed_indexed',
                  parser={'name': 'UnityPy', 'version': UNITYPY_VERSION, 'type_tree_reader': 'Python',
                          'schema_source': 'embedded TypeTree only'}, limits=LIMITS,
                  input=bundle, serialized_files=[], objects=[], containers=[], text_assets=[],
                  references=[], original_code_executed=False, external_files_loaded=0,
                  extraction_uses_original_asset_paths=False)
    class_counts, total_text = Counter(), 0
    for file_index, asset in enumerate(env.assets):
        fs.require(len(asset.objects) <= LIMITS['objects'], 'object count budget exceeded')
        fs.check_internal_name(asset.name)
        ranges = sorted((o.byte_start, o.byte_start + o.byte_size) for o in asset.objects.values())
        fs.require(all(a[1] <= b[0] for a, b in zip(ranges, ranges[1:])), 'overlapping object ranges')
        report['serialized_files'].append(dict(name=asset.name, unity_version=asset.unity_version,
            format_version=asset.header.version, file_bytes=asset.header.file_size,
            metadata_bytes=asset.header.metadata_size, data_offset=asset.header.data_offset,
            endian=asset.header.endian, type_tree_enabled=asset._enable_type_tree,
            type_count=len(asset.types), object_count=len(asset.objects),
            script_type_count=len(asset.script_types), external_count=len(asset.externals),
            class_types=[{'class_id': t.class_id, 'embedded_type_tree': t.node is not None} for t in asset.types]))
        for obj in asset.objects.values():
            validate_object(obj)
            class_counts[obj.type.name] += 1
            row = dict(serialized_file=asset.name, path_id=str(obj.path_id), class_id=obj.class_id,
                       class_name=obj.type.name, byte_start=obj.byte_start, byte_size=obj.byte_size,
                       embedded_type_tree=obj.serialized_type.node is not None,
                       payload_status='not_admitted' if obj.class_id not in ALLOWED_CLASSES else 'parsed')
            report['objects'].append(row)
            if obj.class_id not in ALLOWED_CLASSES:
                continue
            tree = obj.parse_as_dict(check_read=True)
            row['name'] = tree.get('m_Name')
            pointers = collect_pointers(tree, asset.objects, asset.externals)
            for ptr in pointers:
                report['references'].append({'source_file': asset.name, 'source_path_id': str(obj.path_id), **ptr})
            if obj.class_id == 142:
                preloads = tree['m_PreloadTable']
                for path, entry in tree['m_Container']:
                    fs.check_internal_name(path)
                    start, size = entry['preloadIndex'], entry['preloadSize']
                    fs.require(type(start) is int and type(size) is int and
                               0 <= start <= len(preloads) and 0 <= size <= len(preloads) - start,
                               'm_Container preload span invalid')
                    resolved = resolve_pointer(entry['asset'], asset.objects, asset.externals)
                    report['containers'].append(dict(source_file=asset.name, bundle_path_id=str(obj.path_id),
                        path=path, preload_index=start, preload_size=size, asset=resolved,
                        preload=[resolve_pointer(p, asset.objects, asset.externals) for p in preloads[start:start+size]]))
                # Prove the mature parser's native PPtr resolves only already-validated local refs.
                for _, entry in asset.assetbundle.m_Container:
                    ptr = entry.asset
                    if ptr.m_FileID == 0 and ptr.m_PathID in asset.objects:
                        fs.require(ptr.deref() is asset.objects[ptr.m_PathID], 'UnityPy local PPtr mismatch')
            elif obj.class_id == 49:
                text_data = tree['m_Script']
                fs.require(isinstance(text_data, str), 'unexpected TextAsset script representation')
                raw = text_data.encode('utf-8', 'surrogateescape')
                total_text += len(raw)
                fs.require(total_text <= LIMITS['total_text_bytes'], 'total TextAsset output budget exceeded')
                digest = hashlib.sha256(raw).hexdigest()
                git_blob = hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
                output = f'textasset-{file_index}-{obj.path_id}.bin'
                safe_write(outdir_fd, output, raw, LIMITS['text_bytes'])
                report['text_assets'].append(dict(serialized_file=asset.name, path_id=str(obj.path_id),
                    name=tree['m_Name'], bytes=len(raw), sha256=digest, git_blob=git_blob, output=output,
                    byte_equal_to_expected_file=None if expected_raw is None else raw == expected_raw))
    report['class_counts'] = dict(sorted(class_counts.items()))
    report['reference_capabilities'] = {
        name: {'class_id': cid, 'observed_objects': class_counts.get(name, 0),
               'status': 'references_indexed' if class_counts.get(name, 0) else 'not_observed_in_this_input',
               'geometry_decoded': False, 'navigation_runtime_validated': False}
        for cid, name in REFERENCE_CLASSES.items()}
    if expected_sha is not None:
        matches = [t for t in report['text_assets'] if t['sha256'] == expected_sha
                   and (expected_bytes is None or t['bytes'] == expected_bytes)
                   and (expected_git_blob is None or t['git_blob'] == expected_git_blob)]
        fs.require(len(matches) == 1, 'expected exact TextAsset identity did not match exactly once')
        target = matches[0]
        fs.require(expected_raw is None or target['byte_equal_to_expected_file'] is True,
                   'TextAsset differs byte-for-byte from expected input file')
        matching_container = [c for c in report['containers'] if c['source_file'] == target['serialized_file']
                              and c['asset']['resolution'] == 'local_resolved'
                              and c['asset']['path_id'] == target['path_id']]
        fs.require(matching_container, 'matching TextAsset has no verified m_Container reference')
        report['exact_text_verification'] = dict(status='matched', sha256=expected_sha,
            bytes=target['bytes'], git_blob=target['git_blob'],
            byte_equal_to_expected_file=target['byte_equal_to_expected_file'],
            container_paths=[c['path'] for c in matching_container])
    return report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('input')
    parser.add_argument('--output-dir-fd', type=int, required=True)
    parser.add_argument('--input-sha256')
    parser.add_argument('--expected-text-sha256')
    parser.add_argument('--expected-text-bytes', type=int)
    parser.add_argument('--expected-git-blob')
    parser.add_argument('--expected-text-file', help='optional explicit regular file for byte-for-byte comparison')
    args = parser.parse_args()
    for key, value in [('RLIMIT_AS', LIMITS['memory_bytes']), ('RLIMIT_CPU', LIMITS['cpu_seconds']),
                       ('RLIMIT_FSIZE', LIMITS['output_file_bytes']), ('RLIMIT_NOFILE', 64)]:
        resource.setrlimit(getattr(resource, key), (value, value))
    fs.require(stat.S_ISDIR(os.fstat(args.output_dir_fd).st_mode), 'output fd must be a directory')
    try:
        data = snapshot(args.input)
        if args.input_sha256:
            fs.require(hashlib.sha256(data).hexdigest() == args.input_sha256, 'input SHA256 mismatch')
        expected_raw = snapshot(args.expected_text_file) if args.expected_text_file else None
        if expected_raw is not None and args.expected_text_sha256 is None:
            args.expected_text_sha256 = hashlib.sha256(expected_raw).hexdigest()
        result = inspect(data, args.output_dir_fd, args.expected_text_sha256,
                         args.expected_text_bytes, args.expected_git_blob, expected_raw)
        exitcode = 0
    except Exception as exc:
        result = {'schema': 'jx2res-unity-typed-readonly-v1', 'status': 'rejected',
                  'error_type': type(exc).__name__, 'reason': str(exc)[:2000], 'limits': LIMITS}
        exitcode = 2
    payload = (json.dumps(result, indent=2, ensure_ascii=True) + '\n').encode()
    safe_write(args.output_dir_fd, 'report.json', payload, LIMITS['report_bytes'])
    print(json.dumps({'status': result['status'], 'class_counts': result.get('class_counts'),
                      'exact_text_verification': result.get('exact_text_verification'),
                      'reason': result.get('reason')}, ensure_ascii=True))
    return exitcode


if __name__ == '__main__':
    raise SystemExit(main())
