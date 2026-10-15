"""Static launcher contract; does not execute Windows cmd or start a server."""
from pathlib import Path
import sys
root=Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).resolve().parents[2]
base=(root/'Start-MobileEquipmentCrossMap-Server.bat').read_bytes()
actual=(root/'Start-MobileEquipmentCrossMap-BoundedExperimental-Server.bat').read_bytes()
expected=base.replace(b'title EXPERIMENTAL two-player equipment preview cross-map25/8 - Server',b'title EXPERIMENTAL BOUNDED idle-only two-player equipment cross-map25/8 - Server').replace(b'echo EXPERIMENTAL two-player equipment preview cross-map25/8 - separate save only.',b'echo EXPERIMENTAL BOUNDED idle-only transfer. Original gameplay map events are deferred.').replace(b'-Target Server -EquipmentCrossMap\r\n',b'-Target Server -EquipmentCrossMap -BoundedPortalLifetime\r\n')
assert actual==expected, 'only explicit label/opt-in argument may differ from existing launcher'
text=actual.decode('ascii')
checks=[
 '\r\n' in text and '\n' not in text.replace('\r\n',''),
 'setlocal DisableDelayedExpansion' in text,
 '"%PS%" -NoLogo -NoProfile -File "%~dp0scripts\\Start-MobileRepeatedLocal.ps1" -Target Server -EquipmentCrossMap -BoundedPortalLifetime' in text,
 'Sysnative\\WindowsPowerShell\\v1.0\\powershell.exe' in text,
 'if not exist "%PS%" (' in text,
 'set "RESULT=%ERRORLEVEL%"' in text,
 text.count('pause')==2,
 'exit /b %RESULT%' in text,
 '-BoundedPortalLifetime' not in base.decode('ascii'),
 '-ExecutionPolicy' not in text,
]
assert all(checks), checks
script=(root/'scripts/Start-MobileRepeatedLocal.ps1').read_text()
assert '[switch]$BoundedPortalLifetime' in script
assert "@('--mobile-bounded-portal-lifetime', 'true')" in script
print(f'PASS {len(checks)+3} static BAT/script contract assertions; Windows execution not performed')
