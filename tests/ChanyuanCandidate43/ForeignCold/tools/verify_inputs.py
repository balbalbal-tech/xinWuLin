#!/usr/bin/env python3
"""Explicit-input adapter. No implicit workspace or production path."""
from pathlib import Path
import runpy,sys
common=Path(__file__).resolve().parents[2]/"tools"/"portable.py"
sys.argv=[str(common),"verify",*sys.argv[1:]]
runpy.run_path(str(common),run_name="__main__")
