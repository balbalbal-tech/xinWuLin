#!/usr/bin/env python3
"""Pure converter regressions; no assets, game runtime or network required."""
import unittest
import numpy as np
from convert_ambient_audio import transform


def fixture():
    return {'m_LocalRotation': dict(x=0., y=0., z=0., w=1.),
            'm_LocalScale': dict(x=1., y=1., z=1.),
            'm_LocalPosition': dict(x=2., y=3., z=4.)}


class AmbientTransformTests(unittest.TestCase):
    def test_identity_and_translation(self):
        expected = np.eye(4)
        expected[:3, 3] = [2, 3, 4]
        np.testing.assert_array_equal(transform(fixture()), expected)

    def test_zero_quaternion_rejected(self):
        d = fixture()
        d['m_LocalRotation']['w'] = 0.
        with self.assertRaisesRegex(ValueError, 'nonzero length'):
            transform(d)

    def test_nonfinite_components_rejected(self):
        for group in fixture():
            for key in fixture()[group]:
                for value in (float('nan'), float('inf'), float('-inf')):
                    with self.subTest(group=group, key=key, value=value):
                        d = fixture()
                        d[group][key] = value
                        with self.assertRaisesRegex(ValueError, 'must be finite'):
                            transform(d)

    def test_extreme_finite_quaternion_normalization(self):
        reference = fixture()
        reference['m_LocalRotation'].update(y=1., w=1.)
        expected = transform(reference)
        for magnitude in (1e-300, 1e300):
            d = fixture()
            d['m_LocalRotation'].update(y=magnitude, w=magnitude)
            with self.subTest(magnitude=magnitude):
                np.testing.assert_allclose(transform(d), expected)

    def test_zero_and_negative_scale_preserved(self):
        d = fixture()
        d['m_LocalScale'].update(x=0., y=-2., z=3.)
        np.testing.assert_array_equal(transform(d)[:3, :3], np.diag([0., -2., 3.]))

    def test_input_is_not_modified(self):
        d = fixture()
        before = {key: value.copy() for key, value in d.items()}
        transform(d)
        self.assertEqual(d, before)


if __name__ == '__main__':
    unittest.main()
