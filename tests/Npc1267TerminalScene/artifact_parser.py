"""Reuse the published read-only metadata parser; never invoke its CLI."""
import importlib.util
from pathlib import Path
_path=Path(__file__).resolve().parent.parent/'Npc1267ReadingScene/artifact_parser.py'
_spec=importlib.util.spec_from_file_location('npc1267_published_raw_metadata',_path)
_module=importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(_module)
globals().update({k:v for k,v in vars(_module).items() if not k.startswith('__')})
