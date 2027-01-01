"""Check the staged books alpha data with Python 3. Run without -O."""
import csv
import random
from collections import Counter
from pathlib import Path

folder = Path(__file__).resolve().parents[1] / 'Data' / 'BooksAlpha'


def rows(name):
    with (folder / (name + '.psv')).open(encoding='utf8') as stream:
        return list(csv.DictReader(stream, delimiter='|', quoting=csv.QUOTE_NONE))


def indexed(name):
    data = rows(name)
    result = {r['id']: r for r in data}
    assert len(result) == len(data) and '' not in result
    return result


courses = indexed('Courses')
books = indexed('Volumes')
active = {b for b, r in books.items() if r['collection'] == 'active'}
assert len({r['title'].casefold() for r in books.values()}) == len(books)
for b, r in books.items():
    assert int(r['fullStock']) == (5 if b in active else 0)
    if r['collection'] == 'retired':
        assert books[r['replacementId']]['collection'] in ('active', 'reserve')
assert Counter(c['enrollment'] for c in courses.values()) == dict(Required=12, Elective=68, Language=40)
for code, c in courses.items():
    assert c['description'].strip() and 1 <= int(c['firstTerm']) <= int(c['lastTerm']) <= 10
    seen = set()
    while code:
        assert code not in seen and code in courses
        seen.add(code)
        code = courses[code]['prerequisite']

lists = {}
for row in rows('ReadingLists'):
    k = (row['courseId'], row['variant'])
    ids = [row[f] for f in ('primary', 'supplement1', 'supplement2') if row[f]]
    assert row['primary'] and k not in lists and k[0] in courses
    assert len(ids) == len(set(ids)) and set(ids) <= active
    lists[k] = set(ids)
assert set.union(*lists.values()) == active
default = {i: lists[i, 'default'] for i in courses}
assert lists['B1', 'default'] ^ lists['B1', 'alternate'] == {'B09-1', 'B10-1'}
print('Stock', Counter(b['collection'] for b in books.values()), 'default', len(set.union(*default.values())))

rng = random.Random(3112)
terms = range(1, 11)
required = {t: [i for i, c in courses.items() if c['enrollment'] == 'Required'
                and int(c['firstTerm']) == t] for t in terms}
options = {t: [i for i, c in courses.items() if c['enrollment'] == 'Elective'
               and int(c['firstTerm']) <= t <= int(c['lastTerm'])] for t in terms}
subject = {i: c['subject'] for i, c in courses.items()}
core = {subject[i] for group in required.values() for i in group}


def career(path):
    done, interests, owned = set(), set(), set()
    sizes, reuse = [], 0
    for t in terms:
        current = [path + str(t), *required[t]]
        assert courses[current[0]]['languagePath'] == path
        while len(current) < 4:
            pool = [i for i in options[t] if i not in done and i not in current
                    and courses[i]['prerequisite'] in done | {''}
                    and (subject[i] not in map(subject.get, current) or subject[i] in map(subject.get, done))]
            if not pool:
                return 'dead end'
            current.extend(rng.choices(pool, weights=[4 if subject[i] in interests else 1 for i in pool]))
        assert len(current) == 4 and not done.intersection(current)
        for i in current:
            c = courses[i]
            assert int(c['firstTerm']) <= t <= int(c['lastTerm'])
            assert c['prerequisite'] in done | {''}
            if c['enrollment'] == 'Elective':
                assert t >= 3
                interests.add(subject[i])
        needed = set.union(*(default[i] for i in current))
        reuse += len(needed & owned)
        sizes.append(len(needed - owned))
        owned.update(needed)
        done.update(current)
    assert len(done) == 40
    return done, owned, sizes, reuse, len(core - interests)


enrollment, demand, orders, rejected = Counter(), Counter(), Counter(), Counter()
subjects = discontinued = reuses = 0
for index in range(10000):
    for attempt in range(1000):
        result = career(('EL', 'DW', 'FA', 'CD')[index % 4])
        if result == 'dead end':
            rejected[result] += 1
            continue
        done, owned, sizes, reuse, stopped = result
        if min(sizes) < 1 or max(sizes) > 6:
            rejected['over six' if max(sizes) > 6 else 'empty'] += 1
            continue
        enrollment.update(done)
        demand.update(owned)
        orders.update(sizes)
        subjects += len(set(map(subject.get, done)))
        discontinued += stopped
        reuses += reuse
        break
    else:
        raise RuntimeError('Unable to produce a complete career')
assert set(enrollment) == set(courses)
print('10000 careers. Rejected', rejected, 'accepted order sizes', orders)
print('Mean subjects, discontinued, purchases, reused', subjects/10000, discontinued/10000,
      sum(demand.values())/10000, reuses/10000)
print('Unused on default lists', len(active - demand.keys()))
for count in (max(demand.values()), min(demand.values())):
    print(count, sorted(books[b]['title'] for b in demand if demand[b] == count))
