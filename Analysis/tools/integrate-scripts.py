"""Replace only script text in the exported project; preserve every Unity .meta GUID."""
import hashlib,json,pathlib,shutil,zipfile
ROOT=pathlib.Path(__file__).resolve().parents[1]
SOURCE=ROOT/'recovered-source'/'Assembly-CSharp-Legacy'
PROJECT=ROOT.parent/'CardWars-Recovered'
TARGET=PROJECT/'ExportedProject'/'Assets'/'Scripts'/'Assembly-CSharp'
def key(p):
    parent='' if p.parent==pathlib.Path('.') else p.parent.as_posix().replace('.','/')+'/'
    return parent+p.name
def index(root):
    result={}
    for p in root.rglob('*.cs'):
        k=key(p.relative_to(root))
        if k in result:raise ValueError('Ambiguous script path: '+k)
        result[k]=p
    return result
source,target=index(SOURCE),index(TARGET)
if set(source)!=set(target):raise ValueError('Script file sets differ: '+str(set(source)^set(target)))
if len(source)!=1420:raise ValueError('Unexpected script count')
backup=PROJECT/'AuxiliaryFiles'/'AssetRipperScriptSources.zip'
if backup.exists():raise ValueError('Backup already exists; integration is one-shot')
backup.parent.mkdir(parents=True,exist_ok=True)
with zipfile.ZipFile(backup,'w',zipfile.ZIP_DEFLATED) as z:
    for p in target.values():z.write(p,p.relative_to(TARGET).as_posix())
before={p.relative_to(TARGET).as_posix():hashlib.sha256(p.read_bytes()).hexdigest() for p in TARGET.rglob('*.meta')}
records=[]
for k,p in target.items():
    raw=source[k].read_bytes();old=hashlib.sha256(p.read_bytes()).hexdigest()
    p.write_bytes(raw)
    records.append({'path':p.relative_to(PROJECT).as_posix(),'originalSha256':old,'newSha256':hashlib.sha256(raw).hexdigest()})
after={p.relative_to(TARGET).as_posix():hashlib.sha256(p.read_bytes()).hexdigest() for p in TARGET.rglob('*.meta')}
assert before==after,'A Unity metadata file was modified'
report={'scripts':len(records),'metadataFilesPreserved':len(before),'backup':str(backup),'files':records,'compiledInEditor':False}
(ROOT/'evidence'/'script-integration.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='files'}))
