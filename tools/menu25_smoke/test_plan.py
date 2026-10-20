"""Fast standard-library-only plan checks; never starts Host/Godot or opens saves."""
import importlib.util
from pathlib import Path
import unittest

spec = importlib.util.spec_from_file_location('menu25_smoke', Path(__file__).with_name('run.py'))
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)

class PlanTests(unittest.TestCase):
    def test_isolated_profile_and_scene(self):
        host, client = module.commands(Path('/source'), Path('/fresh-run'), Path('/maps_s.pak'), 23456, Path('/dotnet'), Path('/godot'))
        self.assertEqual(host[host.index('--data-dir') + 1], '/fresh-run/save')
        self.assertEqual(host[host.index('--port') + 1], '23456')
        self.assertEqual(client[client.index('--business-port') + 1], '23456')
        self.assertIn('res://QA/Menu25Smoke.tscn', client)
        self.assertIn('--mobile-blade-root-endurance', host)
        self.assertIn('--mobile-blade-root-endurance', client)
        self.assertNotIn('--mobile-combat-practice', host)
        self.assertNotIn('TumoLiveProbe', ' '.join(client))
        self.assertNotIn('saves-mobile-blade-root-endurance', ' '.join(host))

if __name__ == '__main__':
    unittest.main()
