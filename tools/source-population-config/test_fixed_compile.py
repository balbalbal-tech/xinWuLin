"""Compiler ingestion tests with synthetic import results; NOT newly recovered GS source records."""
from pathlib import Path
import copy, importlib.util, sys, unittest
from unittest.mock import patch
spec=importlib.util.spec_from_file_location('population_compile',Path(__file__).with_name('compile.py'))
c=importlib.util.module_from_spec(spec);spec.loader.exec_module(c)
ROOT=Path(sys.argv.pop(1));BINDING=ROOT/'new-source-runtime-map-bindings-v1.json'

class CompileInputTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls): cls.original=c.compile_catalog(ROOT,BINDING)
    def imported(self):
        result={}
        for m in self.original['maps']:
            result[m['gsMapId']]={'records':copy.deepcopy(m['fixedRecords']), 'summary':{'gsMapId':m['gsMapId'],'sourceStem':m['sourceEntry']['stem'],
              'fixedRecords':len(m['fixedRecords']),'unresolvedRegions':m['sourceEntry']['regionFilesUnresolved']}}
        return result
    def test_new_actual_count_not_capped_to_old_lower_bound(self):
        imported=self.imported();row=copy.deepcopy(imported[100]['records'][0]);row['record']['index']=999
        row['record']['templateKey']='SYNTHETIC_UNMATERIALIZED_TEMPLATE';imported[100]['records'].append(row);imported[100]['summary']['fixedRecords']+=1
        with patch('read_fixed_input.read_input',return_value=(imported,{'syntheticTestOnly':True})):
            result=c.compile_catalog(ROOT,BINDING,fixed_input=Path('synthetic-not-read'))
        self.assertEqual(result['coverage']['fixedRecordsReportedBySource'],3814)
        self.assertEqual(result['coverage']['fixedRecordsMaterialized'],49)
        m=next(m for m in result['maps'] if m['gsMapId']==100)
        self.assertEqual(m['sourceEntry']['fixedRecordsDecoded'],38)
        self.assertIn('fixed_template_rows_not_materialized',m['activationBlockers'])
    def test_missing_imported_map_rejected(self):
        imported=self.imported();imported.pop(100)
        with patch('read_fixed_input.read_input',return_value=(imported,{})):
            with self.assertRaisesRegex(ValueError,'map_coverage'): c.compile_catalog(ROOT,BINDING,fixed_input=Path('synthetic-not-read'))
    def test_foreign_stem_rejected(self):
        imported=self.imported();imported[100]['summary']['sourceStem']='wrong'
        with patch('read_fixed_input.read_input',return_value=(imported,{})):
            with self.assertRaisesRegex(ValueError,'stem'): c.compile_catalog(ROOT,BINDING,fixed_input=Path('synthetic-not-read'))

if __name__=='__main__':unittest.main()
