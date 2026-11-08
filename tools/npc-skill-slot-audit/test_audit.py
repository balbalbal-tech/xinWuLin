import unittest
from audit import integer, actor_tuple

class ProjectionTests(unittest.TestCase):
    def test_blank_default(self):
        self.assertEqual(integer(b''), 0)

    def test_no_digits_default(self):
        self.assertEqual(integer(b'word'), 0)

    def test_prefix(self):
        self.assertEqual(integer(b' \t-12suffix'), -12)

    def test_sign(self):
        self.assertEqual(integer(b'+701'), 701)
        self.assertEqual(integer(b'+ 701'), 0)

    def test_int32_bounds(self):
        self.assertEqual(integer(b'-2147483648'), -2147483648)
        self.assertEqual(integer(b'2147483647'), 2147483647)
        self.assertIsNone(integer(b'2147483648'))
        self.assertIsNone(integer(b'-2147483649'))

    def test_native_copy_limit(self):
        self.assertEqual(integer(b' '*30+b'12'), 1)
        self.assertEqual(integer(b' '*31+b'701'), 0)

    def test_text_budget(self):
        self.assertEqual(integer(b' '*4096), 0)
        self.assertIsNone(integer(b' '*4097))

    def test_unsupported_text(self):
        self.assertIsNone(integer(b'701\0'))
        self.assertIsNone(integer('７０１'.encode('utf8')))

    def test_word_is_separate_from_declared_id(self):
        value=integer(b'66237')
        self.assertEqual(value, 66237)
        self.assertEqual(value & 65535, 701)

    def test_weight_is_not_probability(self):
        self.assertEqual(integer(b'2108'), 2108)
        self.assertEqual(integer(b'2108') & 255, 60)
        self.assertEqual(integer(b'500') & 255, 244)

    def test_signed_actor_weight(self):
        self.assertEqual(actor_tuple(2002,5,500),(2002,5,-12))
        self.assertEqual(actor_tuple(1336,12,2108),(1336,12,60))

    def test_zero_level_clears_whole_tuple(self):
        self.assertEqual(actor_tuple(701,0,100),(0,0,0))
        self.assertEqual(actor_tuple(0,2,100),(0,0,0))

    def test_copy_does_not_clamp_to_master_maximum(self):
        self.assertEqual(actor_tuple(1366,12,100),(1366,12,100))
        self.assertEqual(actor_tuple(65535,65535,255),(-1,-1,-1))

if __name__ == '__main__':
    unittest.main()
