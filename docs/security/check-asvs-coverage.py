"""Đối chiếu ma trận với CSV ASVS 5.0.0 chính thức truyền qua CLI."""
import csv
import re
import sys
from pathlib import Path

if hasattr(sys.stdout, 'reconfigure'):
    sys.stdout.reconfigure(encoding='utf-8')
if hasattr(sys.stderr, 'reconfigure'):
    sys.stderr.reconfigure(encoding='utf-8')

source = Path(sys.argv[1])
matrix = Path(__file__).with_name('asvs-l2-matrix.md')
with source.open(encoding='utf-8-sig', newline='') as stream:
    rows = list(csv.DictReader(stream))
levels = {r['req_id']: r['L'] for r in rows if r['L'] in ('1', '2')}
expected = set(levels)
if len(expected) != 253:
    raise SystemExit(f'Danh mục nguồn không đúng: {len(expected)} ID L1/L2, cần 253')
found = {}
for line in matrix.read_text(encoding='utf-8').splitlines():
    match = re.match(r'^\| (V\d+\.\d+\.\d+) \|', line)
    if not match:
        continue
    parts = [part.strip() for part in line.strip('|').split('|')]
    if len(parts) != 5 or any(not field for field in parts):
        raise SystemExit(f'Thiếu trường tại {match.group(1)}')
    if match.group(1) in found:
        raise SystemExit(f'ID lặp: {match.group(1)}')
    if parts[0] in levels and parts[1] != levels[parts[0]]:
        raise SystemExit(f'Sai Level tại {parts[0]}: {parts[1]}')
    if parts[2] not in ('Áp dụng', 'Có điều kiện', 'Có điều kiện — Google bật', 'Không áp dụng'):
        raise SystemExit(f'Thiếu quyết định applicability hợp lệ: {parts[0]}')
    found[match.group(1)] = parts
missing, extra = expected - found.keys(), found.keys() - expected
if missing or extra:
    raise SystemExit(f'Sai độ phủ: thiếu {len(missing)} {sorted(missing)}; thừa {sorted(extra)}')
print(f'PASS: {len(found)} ID L1/L2 duy nhất, đủ năm trường')
