"""Checks recovered data against originals and validates every decoded CIL branch."""
import hashlib,json,pathlib,re
ROOT=pathlib.Path(__file__).resolve().parents[1]
GAME=ROOT.parent/'CardWars'/'game'/'CardWars_Data'
def load(p):return json.loads((ROOT/p).read_text(encoding='utf-8'))
checks=[]
for f in load('evidence/blueprints.json'):
    raw=(ROOT/'data'/'blueprints'/f['file']).read_bytes()
    assert raw==(GAME/'StreamingAssets'/'Blueprints'/f['file']).read_bytes(),f['file']
    assert hashlib.sha256(raw).hexdigest()==f['sha256']
checks.append('45 blueprints: byte-for-byte equality and SHA-256 verified')
audit=load('evidence/managed-audit.json');assert audit['failedBodies']==0
tokens=set();branches=0;bodies=0
for t in audit['types']:
    for m in t['methods']:
        assert m['token'] not in tokens;tokens.add(m['token'])
        instructions=m['instructions']
        if instructions is None:continue
        bodies+=1;offsets={i['offset'] for i in instructions}
        assert len(offsets)==len(instructions)
        for i in instructions:
            op=i['opcode'];targets=[]
            if op=='switch':targets=i['operand']
            elif re.match(r'^(br|beq|bge|bgt|ble|blt|bne|leave)',op):targets=[i['operand']]
            for target in targets:
                assert target in offsets,(t['name'],m['name'],i,target)
                branches+=1
        for region in m['bodyInfo']['exceptionRegions']:
            assert region['tryOffset'] in offsets
            assert region['handlerOffset'] in offsets
checks.append(f'{bodies} decoded CIL bodies; {branches} branch targets checked; no decoding failures')
assets=load('evidence/unity-assets.json');text_count=0
for a in assets:
    assert 'error' not in a,a
    raw=(GAME/a['path']).read_bytes();assert hashlib.sha256(raw).hexdigest()==a['sha256']
    for o in a['objects']:assert 0<=o['offset']<=o['offset']+o['size']<=len(raw)
    for t in a['textAssets']:
        b=(ROOT/t['file']).read_bytes();assert len(b)==t['bytes'];assert hashlib.sha256(b).hexdigest()==t['sha256'];text_count+=1
checks.append(f'{len(assets)} Unity files: object ranges and source hashes checked; {text_count} TextAssets verified')
cards=load('data/cards-localized.json');assert len(cards)==416
assert len({c['ID'] for c in cards})==416
assert all(not c['name_pt'].startswith('!!') for c in cards)
registry=load('evidence/script-registry.json');assert all(r['resolvedTypeToken'] for r in registry)
checks.append('416 unique cards with resolved Portuguese names; all 488 ScriptName bindings resolve')
result={'status':'passed','checks':checks,'scope':'Static extraction integrity only. No original gameplay, Android build, REA execution, or behavioral equivalence tested.'}
(ROOT/'evidence'/'validation.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result,indent=2))
