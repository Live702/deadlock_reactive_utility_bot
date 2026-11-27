"""HotStove regression delegates to the permanent real-source behavioral matrix.
A successful baseline plus actual Comparison DIVERGED is required, never a crash.
"""
from pathlib import Path
import argparse,subprocess,sys
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');a=p.parse_args()
raise SystemExit(subprocess.call([sys.executable,str(Path(__file__).with_name('matrix-check.py')),'--dotnet',a.dotnet,'--ids','R08']))
