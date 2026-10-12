import copy
import json
import unittest
from pathlib import Path
from validate_result import strict, validate


class ResultTests(unittest.TestCase):
    def setUp(self):
        self.contract = strict(Path(__file__).with_name('EXPECTED_RESULT.json').read_bytes())
        self.good = {'schema': self.contract['schema'], 'passed': True, 'checks': 52,
                     'labels': self.contract['labels'], 'error': None, **self.contract['scope']}

    def encode(self, value):
        return json.dumps(value).encode()

    def test_exact(self):
        self.assertEqual(validate(self.encode(self.good), self.contract)['checks'], 52)

    def test_partial(self):
        self.good['labels'] = self.good['labels'][:-1]
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_order(self):
        self.good['labels'] = list(reversed(self.good['labels']))
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_failure(self):
        self.good['passed'] = False
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_error(self):
        self.good['error'] = 'failed'
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_counter_type(self):
        self.good['checks'] = 52.0
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_unknown(self):
        self.good['extra'] = True
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_missing(self):
        del self.good['actualServiceStore']
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_scope(self):
        for field in self.contract['scope']:
            with self.subTest(field=field):
                item = copy.deepcopy(self.good); item[field] = not item[field]
                with self.assertRaises(ValueError): validate(self.encode(item), self.contract)

    def test_scope_int(self):
        self.good['actualServiceStore'] = 1
        with self.assertRaises(ValueError): validate(self.encode(self.good), self.contract)

    def test_duplicate(self):
        with self.assertRaises(ValueError): strict(b'{"passed":false,"passed":true}')

    def test_nonfinite(self):
        for value in [b'NaN', b'Infinity', b'-Infinity']:
            with self.assertRaises(ValueError): strict(b'{"x":'+value+b'}')

    def test_oversize(self):
        with self.assertRaises(ValueError): strict(b' '*(1024*1024+1))

    def test_invalid_utf8(self):
        with self.assertRaises(ValueError): strict(b'\xff')


if __name__ == '__main__': unittest.main()
