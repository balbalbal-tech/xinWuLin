"""In-memory codec mutations only; never modify source files or GS modules."""
import importlib.util
import io
import json
import pathlib
import sys
import types
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
source=(ROOT/'mobile_attribute_codec.py').read_text()
mutants={
 'guid_sid_truncation':("return update.guid.raw + prefix", "return update.guid.raw[:6] + b'\\0\\0' + prefix"),
 'msb_first_mask_read':("mask[i >> 3] & (1 << (i & 7))", "mask[i >> 3] & (1 << (7 - (i & 7)))"),
 'bulk64_wrong_width':("width = 32 if opcode in (84, 86) else 64", "width = 32 if opcode in (84, 86) else 32"),
 'single_callbacks_invented':("if self.opcode not in (84, 85):", "if self.opcode not in (84, 85, 86, 87):"),
 'header_big_endian':("struct.pack('<HH', length, update.opcode)", "struct.pack('>HH', length, update.opcode)"),
 'wrong64_event_namespace':("offset = 1000 if self.opcode == 85 else 0", "offset = 0"),
 'ambiguous_hp_unsigned_policy':("if raw32 > 0x7fffffff:", "if raw32 > 0xffffffff:"),
 'unknown_pair_silently_dropped':("unmapped.append((t, v))", "pass # injected missing retention"),
 'hp_halves_swapped':("raw32 = (v << 16) | pairs[i + 1][1]", "raw32 = (pairs[i + 1][1] << 16) | v"),
 'single_index_signed16':("index = int.from_bytes(take(2), 'little')", "index = int.from_bytes(take(2), 'little', signed=True)"),
 'mask_padding_consumes_values':("indices = tuple(i for i in range(count) if mask", "indices = tuple(i for i in range(((count + 7)//8)*8) if mask"),
 'strict_tail_guard_removed':("if consumed != len(body):", "if False:"),
}
results=[]
for name,(old,new) in mutants.items():
 if old not in source: raise RuntimeError(f'missing mutation anchor: {name}')
 changed=source.replace(old,new)
 code=compile(changed, f'<mutant:{name}>', 'exec')
 mod=types.ModuleType('mobile_attribute_codec'); sys.modules['mobile_attribute_codec']=mod
 exec(code,mod.__dict__)
 spec=importlib.util.spec_from_file_location('codec_mutant_test_'+name,ROOT/'tests/test_codec.py')
 test=importlib.util.module_from_spec(spec); spec.loader.exec_module(test)
 suite=unittest.defaultTestLoader.loadTestsFromModule(test)
 log=io.StringIO(); run=unittest.TextTestRunner(stream=log,verbosity=0).run(suite)
 row={'name':name,'compiled':True,'tests_run':run.testsRun,'failures':len(run.failures),'errors':len(run.errors),'killed':not run.wasSuccessful()}
 results.append(row)
 if run.wasSuccessful(): raise RuntimeError(f'mutant survived: {name}')
print(json.dumps({'mutants':results,'all_killed':all(r['killed'] for r in results)},indent=2))
