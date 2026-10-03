#!/usr/bin/env python3
"""Validate static catalogs and reference contracts, never execute target ELF."""
import collections,hashlib,json,sqlite3,struct,sys,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1];sys.path.insert(0,str(ROOT))
from reference_contracts import read_task,write_task,drain_with_budget
E=ROOT/'evidence'

class SemanticContractTests(unittest.TestCase):
    def test_task_bounds_and_access(self):
        values={}
        for task in [-1,65536]:
            self.assertFalse(write_task(values,task,9,0,0).accepted)
            self.assertEqual(read_task(values,task),0)
        self.assertFalse(write_task(values,20,9,0,42).accepted)
        self.assertEqual(values,{})
        self.assertTrue(write_task(values,0,-1,42,42).accepted)
        self.assertTrue(write_task(values,65535,0xffffffff,42,42).accepted)
        self.assertEqual(read_task(values,0),-1)
        self.assertEqual(read_task(values,65535),-1)

    def test_same_value_still_syncs(self):
        r=write_task({1:7},1,7,0,0)
        self.assertEqual(r.sync_packet,bytes.fromhex('500100000007000000'))
        self.assertFalse(r.changed_sync_event)
        self.assertEqual(r.notify_item_slots,tuple(range(36)))
        self.assertIsNone(write_task({},1,7,0,0,link_index=-1).sync_packet)
        self.assertIsNone(write_task({},1,7,0,0,need_sync=False).sync_packet)

    def test_new_save_budget_does_not_discard_seventh(self):
        q=collections.deque(range(1,8))
        self.assertEqual(drain_with_budget(q,6),[1,2,3,4,5,6])
        self.assertEqual(list(q),[7])
        self.assertEqual(drain_with_budget(q,0),[])
        self.assertEqual(drain_with_budget(q,6),[7])

if __name__=='__main__':unittest.main(verbosity=2)
