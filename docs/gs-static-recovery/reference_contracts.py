"""Bounded semantic transcriptions, not native emulation or a complete server.

Task fields/gates: GS 0x7e61e2, 0x7e6212. Native item events are recorded only
as obligations; their downstream semantics are deliberately not implemented.
"""
from dataclasses import dataclass
import struct

def i32(value):
    value=int(value)&0xffffffff
    return value-0x100000000 if value&0x80000000 else value

@dataclass(frozen=True)
class TaskWrite:
    accepted: bool
    old_value: int = 0
    new_value: int = 0
    notify_item_slots: tuple = ()
    changed_sync_event: bool = False
    sync_packet: bytes | None = None

def read_task(values, task_id):
    """0x7e61e2: invalid ID is indistinguishable from saved zero."""
    return i32(values.get(task_id,0)) if 0<=task_id<=65535 else 0

def write_task(values, task_id, value, access_code, configured_access_code,
               need_sync=True, owner_exists=True, link_index=0):
    """Validation/write/sync plan only. Does not call Lua or item/event hosts.

    Zero return/failure on bad ID/access code; do not mutate in those cases.
    Native iteration attempts positions 0..35; only real items receive events.
    A changed-value event requires need_sync and old != new. The sync packet
    requires owner, nonnegative link and need_sync, but not a changed value.
    """
    if not 0<=task_id<=65535 or i32(access_code)!=i32(configured_access_code):
        return TaskWrite(False)
    old=read_task(values,task_id);new=i32(value);values[task_id]=new
    return TaskWrite(True,old,new,tuple(range(36)) if owner_exists else (),
                     bool(need_sync and old!=new),
                     struct.pack('<Bii',0x50,task_id,new) if owner_exists and link_index>=0 and need_sync else None)

def drain_with_budget(queue, budget):
    """NEW reconstruction invariant; deliberately avoids GS pop-before-limit.

    Not a transcription of the old queue bug. A budget never removes an item
    it does not return to the persistence caller.
    """
    return [queue.popleft() for _ in range(min(max(0,budget),len(queue)))]
