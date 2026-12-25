"""Kiểm route Razor và inventory giao tiếp đối chiếu baseline; không thay thước đo đóng băng."""
from pathlib import Path
import re
import sys

if hasattr(sys.stdout, 'reconfigure'):
    sys.stdout.reconfigure(encoding='utf-8')
root = Path(__file__).resolve().parents[2]
baseline = (root / 'docs/security/release-baseline.md').read_text(encoding='utf-8')
errors = []
for page in (root / 'src/TaxManager.Web/Pages').rglob('*.cshtml'):
    first = page.read_text(encoding='utf-8-sig').splitlines()[0]
    match = re.match(r'^@page(?:\s+"([^"]+)")?\s*$', first)
    if not match:
        continue
    route = match.group(1)
    if route is None:
        rel = page.relative_to(root / 'src/TaxManager.Web/Pages').with_suffix('')
        route = '/' if rel.as_posix() == 'Index' else '/' + rel.as_posix()
    if f'`{route}`' not in baseline:
        errors.append(f'Thiếu route {route} ({page.relative_to(root)})')
if '`/signin-google`' not in baseline:
    errors.append('Thiếu callback authentication middleware /signin-google')

heading = '## Inventory luồng dữ liệu và giao tiếp'
if heading not in baseline:
    errors.append('Thiếu inventory luồng dữ liệu và giao tiếp')
else:
    section = baseline.split(heading, 1)[1].split('\n## ', 1)[0]
    table = [line for line in section.splitlines() if line.startswith('|')]
    if len(table) < 3 or any(len(line.strip('|').split('|')) != 4 for line in table):
        errors.append('Bảng inventory cần bốn cột và ít nhất một luồng')
    required = {
        'dữ liệu thuế': ('Browser', 'calculator'),
        'identity': ('Browser', 'Identity'),
        'kho thuế/audit': ('workspace', 'SQLite'),
        'key': ('key ring', 'filesystem'),
        'backup/restore': ('backup/restore', 'TEMP'),
        'export': ('export', 'browser'),
        'Google': ('Google', '/signin-google'),
        'email': ('recovery', 'Resend'),
    }
    for name, terms in required.items():
        if not any(all(term.lower() in row.lower() for term in terms) for row in table[2:]):
            errors.append(f'Thiếu luồng {name} trong bảng inventory')
    if 'G-18' not in section:
        errors.append('Chưa nêu gap inventory giao tiếp chưa được kiểm đầy đủ')
if errors:
    print('\n'.join('FAIL: ' + error for error in errors))
    sys.exit(1)
print('PASS: route Razor, callback Google và tám luồng giao tiếp có trong baseline')
