from pathlib import Path
import sys, subprocess
root=Path(__file__).resolve().parents[2]
role=sys.argv[1] if len(sys.argv)>1 else 'male'
tag=sys.argv[2] if len(sys.argv)>2 else 'r1'
raise SystemExit(subprocess.call([sys.executable,str(root/'client/QA/run_starter_training_live.py'),'--tools',str(root.parent/'analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json'),'--output',str(root/'validation'/('training-render-'+role+'-'+tag))]+(['--female']if role=='female'else[])))
