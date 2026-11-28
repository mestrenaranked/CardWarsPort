import collections,hashlib,json,pathlib,re
ROOT=pathlib.Path(__file__).resolve().parents[1]
EXPORT=ROOT.parent/'CardWars-Recovered'/'ExportedProject'
assets=EXPORT/'Assets'
guids={};duplicates=[];counts=collections.Counter();total=0
files=[]
for p in EXPORT.rglob('*'):
    if not p.is_file():continue
    size=p.stat().st_size;total+=size;counts[p.suffix]+=1
    files.append({'path':p.relative_to(EXPORT).as_posix(),'bytes':size})
    if p.suffix=='.meta':
        m=re.search(rb'^guid:\s*([a-fA-F0-9]{32})',p.read_bytes(),re.M)
        if m:
            guid=m[1].decode().lower()
            if guid in guids:duplicates.append([guid,guids[guid],str(p)])
            guids[guid]=str(p)
scene_settings=EXPORT/'ProjectSettings'/'EditorBuildSettings.asset'
scene_paths=re.findall(r'^\s+path: (.+)$',scene_settings.read_text(encoding='utf-8'),re.M)
missing_scenes=[p for p in scene_paths if not (EXPORT/p).is_file()]
missing_scripts=collections.defaultdict(list);engine_scripts=collections.Counter();checked=0
# Unity 2017 supplies this uGUI assembly in its Editor installation.
# Vendor confirmation: https://github.com/AssetRipper/AssetRipper/issues/1813
engine_guids={'f5f67c52d1564df4a8936ccd202a3bd8':'UnityEngine.UI (Editor built-in; import resolution still untested)'}
for ext in ['*.unity','*.prefab','*.asset']:
    for p in assets.rglob(ext):
        with p.open('rb') as f:
            for line in f:
                if b'm_Script:' not in line:continue
                m=re.search(rb'guid:\s*([a-fA-F0-9]{32})',line)
                if m:
                    checked+=1;g=m[1].decode().lower()
                    if g in engine_guids:engine_scripts[g]+=1
                    elif g not in guids and not g.startswith('0000000000000000'):missing_scripts[g].append(p.relative_to(EXPORT).as_posix())
report={'projectVersion':(EXPORT/'ProjectSettings'/'ProjectVersion.txt').read_text().strip(),'files':len(files),'bytes':total,'extensions':dict(counts),'buildScenes':scene_paths,'missingBuildScenes':missing_scenes,'duplicateGuids':duplicates,'scriptReferencesChecked':checked,'missingScriptGuids':dict(missing_scripts),'externalEngineScripts':[{'guid':g,'description':engine_guids[g],'references':n} for g,n in engine_scripts.items()],'scope':'Static file, scene and script GUID checks. Engine GUID classification is not an Editor import or gameplay test.'}
(ROOT/'evidence'/'unity-project-audit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
(ROOT/'evidence'/'unity-project-files.json').write_text(json.dumps(files,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k not in ['missingScriptGuids','buildScenes']},indent=2));print('missingScriptGuids',len(missing_scripts))
