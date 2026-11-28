"""Lossless blueprint export and Unity 2017 serialized-file inventory; stdlib only.
Does not execute the game, contact its server, or modify original files.
"""
import argparse, collections, hashlib, json, pathlib, re, struct

ROOT = pathlib.Path(__file__).resolve().parents[1]
def write(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2), encoding='utf-8')

class Reader:
    def __init__(self, data, pos=0): self.data, self.pos = data, pos
    def get(self, fmt):
        value = struct.unpack_from('<'+fmt, self.data, self.pos)
        self.pos += struct.calcsize('<'+fmt)
        return value[0] if len(value)==1 else value
    def align(self): self.pos = (self.pos+3)&~3
    def string(self):
        n = self.get('i')
        if n<0 or n>len(self.data)-self.pos: raise ValueError('Invalid string length')
        v=self.data[self.pos:self.pos+n]; self.pos+=n; self.align()
        return v.decode('utf-8',errors='replace')

def unity(path, export):
    data=path.read_bytes()
    meta_size, file_size, version, offset = struct.unpack_from('>4I', data)
    if version != 17 or data[16]!=0: raise ValueError(f'Unsupported format {version}')
    r=Reader(data,20)
    end=data.index(b'\0',r.pos); engine=data[r.pos:end].decode();r.pos=end+1
    platform=r.get('i');tree=r.get('B');types=[]
    for _ in range(r.get('i')):
        cid=r.get('i');r.get('B');scriptidx=r.get('h')
        if cid==114:r.pos+=16
        r.pos+=16
        if tree:
            nodes=r.get('i');strings=r.get('i');r.pos+=nodes*24+strings
        types.append({'classID':cid,'scriptTypeIndex':scriptidx})
    objects=[];texts=[];scripts=[]
    for _ in range(r.get('i')):
        r.align();pid=r.get('q');start=r.get('I')+offset;size=r.get('I');tid=r.get('i')
        if tid<0 or tid>=len(types) or start+size>len(data):raise ValueError('Invalid object range')
        cid=types[tid]['classID']; obj={'pathID':pid,'offset':start,'size':size,'classID':cid};objects.append(obj)
        if cid==49:
            a=Reader(data,start);name=a.string();n=a.get('i')
            if n<0 or a.pos+n>start+size: raise ValueError('Invalid TextAsset range')
            raw=data[a.pos:a.pos+n]
            safe=re.sub(r'[^a-zA-Z0-9_.-]','_',name)[:100] or 'unnamed'
            target=export/f'{path.name}__{pid}__{safe}.bytes';target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(raw)
            texts.append({'name':name,'pathID':pid,'bytes':n,'file':str(target.relative_to(ROOT)),'sha256':hashlib.sha256(raw).hexdigest()})
        if cid==115:
            a=Reader(data,start)
            try:
                name=a.string();order=a.get('i');a.pos+=16
                cls=a.string();namespace=a.string();assembly=a.string()
                scripts.append({'name':name,'class':cls,'namespace':namespace,'assembly':assembly,'pathID':pid})
            except (ValueError,struct.error): pass
    return {'path':path.name,'sha256':hashlib.sha256(data).hexdigest(),'version':version,'unity':engine,'platform':platform,'objectCount':len(objects),'classCounts':dict(collections.Counter(o['classID'] for o in objects)),'textAssets':texts,'monoScripts':scripts,'objects':objects}

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--game',type=pathlib.Path,default=ROOT.parent/'CardWars'/'game');args=parser.parse_args()
    game=args.game.resolve();data=game/'CardWars_Data';bp=data/'StreamingAssets'/'Blueprints'
    catalog={};manifest=[]
    for f in sorted(bp.glob('*.json')):
        raw=f.read_bytes();rows=json.loads(raw.decode('utf-8-sig'));catalog[f.stem]=rows
        (ROOT/'data'/'blueprints').mkdir(parents=True,exist_ok=True)
        (ROOT/'data'/'blueprints'/f.name).write_bytes(raw)
        manifest.append({'file':f.name,'rows':len(rows),'bytes':len(raw),'sha256':hashlib.sha256(raw).hexdigest()})
    write(ROOT/'evidence'/'blueprints.json',manifest)
    cards=[]
    for table,kind in [('db_Creatures','creature'),('db_Spells','spell'),('db_Buildings','building')]:
        for row in catalog[table]:cards.append({'kind':kind,**row})
    write(ROOT/'data'/'cards.json',cards)
    decks=[];current=None
    for index,row in enumerate(catalog['db_Decks']):
        if row['DeckID']:
            current={'id':row['DeckID'],'sourceRow':index,'landscapes':[],'cards':[]};decks.append(current)
        if current is None: raise ValueError('Deck continuation without header')
        if row['Landscapes']:current['landscapes'].append(row['Landscapes'])
        if row['Cards']:current['cards'].append(dict(row))
    write(ROOT/'data'/'decks-grouped.json',decks)
    files=[]
    for f in sorted(game.rglob('*')):
        if f.is_file():files.append({'path':f.relative_to(game).as_posix(),'bytes':f.stat().st_size})
    write(ROOT/'evidence'/'file-inventory.json',files)
    assets=[]
    for f in sorted(data.iterdir()):
        if f.name in ['globalgamemanagers','resources.assets'] or f.suffix=='.assets' or re.fullmatch('level[0-9]+',f.name):
            try:assets.append(unity(f,ROOT/'data'/'text-assets'))
            except Exception as e:assets.append({'path':f.name,'error':str(e)})
    write(ROOT/'evidence'/'unity-assets.json',assets)
    summary={'blueprints':len(manifest),'cards':len(cards),'decks':len(decks),'quests':len(catalog['db_Quest']),'leaders':len(catalog['db_Leaders']),'files':len(files),'totalBytes':sum(f['bytes'] for f in files),'textAssets':sum(len(a.get('textAssets',[])) for a in assets),'assetFailures':[a for a in assets if 'error' in a]}
    write(ROOT/'evidence'/'summary.json',summary);print(json.dumps(summary,indent=2))
if __name__=='__main__':main()
