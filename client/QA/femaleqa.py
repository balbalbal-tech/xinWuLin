"""Short, reviewable existing-terminal entry for the finite female QA wrappers."""
from pathlib import Path
import runpy,sys
root=Path(__file__).resolve().parents[2]
config=root.parent/'analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json'
mode=sys.argv[1] if len(sys.argv)>1 else 'ui-r1'
if mode.startswith('ui-r'):
    script=root/'client/QA/run_female_ui_probe.py'
    sys.argv=[str(script),str(config),str(root/'tests/FemaleClientWire/results'/mode)]
elif mode.startswith('live-r'):
    script=root/'client/QA/run_city_tour_live.py'
    sys.argv=[str(script),'--tools',str(config),'--output',str(root/'tests/FemaleClientWire/results'/mode),'--female']
else:raise RuntimeError('unknown_female_qa_mode')
runpy.run_path(str(script),run_name='__main__')
