"""Immutable 695 resource binding, not a scheduler, trajectory or cast capability."""
from dataclasses import dataclass
from hashlib import sha256

@dataclass(frozen=True)
class Missile:
    id: int
    source_line: int
    life_time: int
    height: int
    speed: int
    z_speed: int | None
    z_acceleration: int | None
    move_kind: int
    collision_width: int
    collision_height: int
    damage_width: int
    damage_height: int
    damage_limit: int | None

@dataclass(frozen=True)
class Stage:
    skill_id: int
    source_line: int
    target_type: int
    next_id: int | None
    next_wait: int | None
    missile_wait: int
    count: int
    form: int
    order: int
    generate_data: int | None
    missile: Missile

@dataclass(frozen=True)
class SourcePlan:
    stages: tuple[Stage, ...]
    skills_sha256: str
    missiles_sha256: str
    runtime_admitted: bool = False

def _rows(data, wanted):
    lines = data.decode('gb18030', errors='strict').splitlines()
    headers = lines[0].split('\t')
    if headers.count('ID') != 1: raise ValueError('Unique ID header required')
    result = {}
    for line, text in enumerate(lines[1:], 2):
        cells = text.split('\t')
        raw = cells[headers.index('ID')] if len(cells) > headers.index('ID') else ''
        if raw not in {str(x) for x in wanted}: continue
        if len(cells) != len(headers): raise ValueError('Incomplete resource row')
        sid = int(raw)
        if sid in result: raise ValueError('Duplicate resource ID')
        result[sid] = (line, headers, cells)
    if set(result) != set(wanted): raise ValueError('Missing resource row')
    return result

def _integer(row, name, optional=False):
    _, headers, cells = row
    if headers.count(name) != 1: raise ValueError('Unique field required: ' + name)
    raw = cells[headers.index(name)]
    if optional and raw == '': return None
    digits = raw[1:] if raw.startswith('-') else raw
    if not digits or not digits.isascii() or not digits.isdecimal(): raise ValueError('Unsupported integer: ' + name)
    value = int(raw)
    if not -(2**31) <= value < 2**31: raise ValueError('Out of int32: ' + name)
    return value

def bind(skills: bytes, missiles: bytes) -> SourcePlan:
    """Require pinned source bytes. Blank cells stay None, never guessed defaults."""
    sh, mh = sha256(skills).hexdigest(), sha256(missiles).hexdigest()
    if sh != SKILLS_SHA or mh != MISSILES_SHA: raise ValueError('Source identity mismatch')
    sr, mr = _rows(skills, range(695, 699)), _rows(missiles, range(241, 245))
    stages = []
    for sid in range(695, 699):
        row = sr[sid]; mid = _integer(row, 'MissleID'); m = mr[mid]
        missile = Missile(mid, m[0], *[_integer(m, k, optional) for k, optional in (
            ('LifeTime',False),('Height',False),('Speed',False),('ZSpeed',True),('ZAcceleration',True),
            ('MoveKind',False),('CollidRangeW',False),('CollidRangeH',False),('DamageRangeW',False),
            ('DamageRangeH',False),('DamageNumLimit',True))])
        stages.append(Stage(sid,row[0],*[_integer(row,k,optional) for k,optional in (
            ('TargetType',False),('NextSkillID',True),('NextSkillWaitTime',True),('MissleWaitTime',False),
            ('MissleNum',False),('MisslesForm',False),('MissleGenerateOrder',False),('MissleGenerateData',True))],missile))
    return SourcePlan(tuple(stages),sh,mh)

SKILLS_SHA = '6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5'
MISSILES_SHA = '1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870'
