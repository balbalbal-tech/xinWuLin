"""Read-only, non-loading PPtr index. Object identity is file + signed PathID.

No PPtr.deref for external references, no filesystem searches, no texture decode,
no mesh export, no game-type instantiation. IDs are strings for lossless JSON/JS.
"""
MAX_DEPTH = 64
MAX_VALUES = 2_000_000
MAX_POINTERS = 50_000
REFERENCE_CLASSES = {238: 'NavMeshData', 43: 'Mesh', 213: 'Sprite', 28: 'Texture2D'}


def resolve_pointer(pointer, objects, externals):
    fid, pid = pointer['m_FileID'], pointer['m_PathID']
    if type(fid) is not int or type(pid) is not int:
        raise ValueError('PPtr IDs must be integers, not bool/coercible values')
    if not (0 <= fid < 2**31 and -(2**63) <= pid < 2**63):
        raise ValueError('PPtr ID outside supported signed range')
    result = {'file_id': fid, 'path_id': str(pid)}
    if pid == 0:
        result['resolution'] = 'null'
    elif fid == 0:
        target = objects.get(pid)
        result['resolution'] = 'local_resolved' if target else 'local_missing'
        if target:
            result.update(target_class_id=target.class_id, target_class_name=target.type.name)
    elif fid <= len(externals):
        result.update(resolution='external_not_loaded', external_path=externals[fid - 1].path)
    else:
        result['resolution'] = 'invalid_external_file_id'
    return result


def collect_pointers(tree, objects, externals):
    output, stack, visited = [], [('$', tree, 0)], 0
    while stack:
        path, value, depth = stack.pop()
        visited += 1
        if depth > MAX_DEPTH or visited > MAX_VALUES:
            raise ValueError('reference traversal budget exceeded')
        if isinstance(value, dict):
            if 'm_FileID' in value and 'm_PathID' in value:
                output.append({'field': path, **resolve_pointer(value, objects, externals)})
                if len(output) > MAX_POINTERS:
                    raise ValueError('reference pointer budget exceeded')
            else:
                for key, child in reversed(list(value.items())):
                    stack.append((path + '.' + str(key), child, depth + 1))
        elif isinstance(value, (tuple, list)):
            if len(value) > MAX_VALUES:
                raise ValueError('reference array budget exceeded')
            # Avoid expanding arrays of primitives (mesh vertices / image bytes).
            for i in range(len(value) - 1, -1, -1):
                if isinstance(value[i], (tuple, list, dict)):
                    stack.append((f'{path}[{i}]', value[i], depth + 1))
    return output
