"""Validate Unity input files directly, independently of the C# game."""
import csv
from pathlib import Path

root = Path(__file__).resolve().parents[1]
folder = root / 'Assets/StreamingAssets/BooksAlpha'


def rows(name, width):
    file = folder / (name + '.psv')
    source = root / 'Data/BooksAlpha' / file.name
    if source.exists():
        assert file.read_bytes() == source.read_bytes(), file
    with file.open(encoding='utf8') as f:
        data = list(csv.reader(f, delimiter='|', quoting=csv.QUOTE_NONE))
    assert all(len(row) == width for row in data)
    return data[1:]


books = {r[0]: r for r in rows('Volumes', 8) if r[3] == 'active'}
courses = {r[0]: r for r in rows('Courses', 9)}
sections = {r[0]+'.'+r[1]: list(filter(bool, r[3:])) for r in rows('ReadingLists', 6)}
assert len(books) == 178 and len(courses) == 120 and len(sections) == 193
assert {r[1] for r in courses.values()} == {r[2] for r in books.values()}
assert all(int(b[7]) == 5 and int(b[0][1:].split('-')[0]) > 0 for b in books.values())
assert all(set(ids) <= books.keys() and len(ids) == len(set(ids)) for ids in sections.values())
assert sections['B1.alternate'] == ['B01-1', 'B09-1']
faculty = rows('Faculty', 3)
assert {r[0] for r in faculty} == {r[1] for r in courses.values()}
assert all(a and b and a != b for _, a, b in faculty)
owned = set()
orders = []
for visit in rows('Visits', 8):
    required = {vol for s in visit[2:6] if s for vol in sections[s]}
    orders.append(sorted(required - owned))
    owned.update(required)
assert orders == [['A01-1'], ['B01-1', 'B10-1'], ['C01-1', 'O01-1', 'O02-1']]
roster = rows('Roster', 2)
assert len(set(r[0] for r in roster)) == len(roster) <= min(int(r[7]) for r in books.values())
for _, path in roster:
    assert len([r for r in courses.values() if r[7] == path]) == 10
print('Tutorial and runtime tables passed:', orders)
