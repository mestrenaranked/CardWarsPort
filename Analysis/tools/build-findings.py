import collections, hashlib, html, json, pathlib, re, xml.etree.ElementTree as ET

ROOT=pathlib.Path(__file__).resolve().parents[1]
def load(path): return json.loads((ROOT/path).read_text(encoding='utf-8'))
def write(path,obj): (ROOT/path).write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf-8')
audit=load('evidence/managed-audit.json'); assets=load('evidence/unity-assets.json')
types={t['name']:t for t in audit['types']}
localization={};loc_report=[]
for asset in assets:
    for text in asset.get('textAssets',[]):
        name=text['name']
        if name.startswith(('PT_','EN_')):
            raw=(ROOT/text['file']).read_text(encoding='utf-8-sig')
            entries={e.attrib['name']:''.join(e.itertext()) for e in ET.fromstring(raw).findall('entry')}
            language=name[:2];localization.setdefault(language,{}).update(entries)
            loc_report.append({'asset':name,'entries':len(entries)})
write('data/localization.json',localization)
cards=load('data/cards.json')
for c in cards:
    for lang in ['PT','EN']:
        loc=localization[lang]
        name=loc.get(c['Name'],c['Name']);desc=loc.get(c['Desc'],c['Desc'])
        for k,v in c.items():
            if isinstance(v,str):desc=desc.replace('<'+k+'>',v)
        c['name_'+lang.lower()]=name;c['description_'+lang.lower()]=desc
write('data/cards-localized.json',cards)
registry=[]
for table in ['Creatures','Spells','Buildings','Leaders','FloopActions']:
    for row in load(f'data/blueprints/db_{table}.json'):
        name=row.get('ScriptName','')
        if name:registry.append({'table':table,'id':row.get('ID'),'script':name,'resolvedTypeToken':types.get(name,{}).get('token'),'methods':[{'name':m['name'],'token':m['token']} for m in types.get(name,{}).get('methods',[])]})
write('evidence/script-registry.json',registry)
selected={'GameState','GameData','Lane','Deck','CardForm','CardItem','CardScript','CreatureScript','BuildingScript','SpellScript','BattleManagerScript','BattlePhaseManager','BattlePhase','LandscapeType','LeaderItem','LeaderForm','PlayerDeckManager','PlayerInfoScript','ParametersManager','SQSettings','TFServer','SQServer','SQWebFileServer','CWBattleRingTapDelegate'}
selected.update(r['script'] for r in registry)
lines=[];symbols=[]
for t in audit['types']:
    symbols.append({'type':t['name'],'token':t['token'],'baseType':t['baseType'],'methods':[{'name':m['name'],'token':m['token'],'rva':m['rva']} for m in t['methods']]})
    if t['name'] not in selected and t['name'].split('+')[0] not in selected:continue
    lines.append('\n// TYPE '+t['name']+' token='+hex(t['token']))
    for f in t['fields']:
        if f['constant']:lines.append('// CONSTANT '+f['name']+' '+str(f['constant']))
    for m in t['methods']:
        lines.append('\n// METHOD '+t['name']+'::'+m['name']+' token='+hex(m['token'])+' rva='+hex(m['rva']))
        for i in m['instructions'] or []:lines.append(f"IL_{i['offset']:04X}: {i['opcode']:<14} {json.dumps(i['operand'],ensure_ascii=False) if i['operand'] is not None else ''}")
(ROOT/'evidence/core.il').write_text('\n'.join(lines),encoding='utf-8')
write('evidence/symbols.json',symbols)
refs=collections.defaultdict(list)
for t in audit['types']:
    for m in t['methods']:
        for i in m['instructions'] or []:
            if i['opcode'] in ['call','callvirt','newobj'] and isinstance(i['operand'],str):
                refs[i['operand']].append({'caller':t['name']+'::'+m['name'],'token':m['token'],'ilOffset':i['offset']})
write('evidence/callers.json',refs)
write('evidence/findings-summary.json',{'localization':loc_report,'localizedCards':len(cards),'ptNamesResolved':sum(not c['name_pt'].startswith('!!') for c in cards),'scriptBindings':len(registry),'uniqueScripts':len(set(r['script'] for r in registry)),'unresolvedScripts':sorted(set(r['script'] for r in registry if r['resolvedTypeToken'] is None))})
payload=json.dumps(cards,ensure_ascii=False).replace('<','\\u003c')
page='''<!doctype html><html lang="pt-BR"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>CardWars · Catálogo recuperado</title>
<style>*{box-sizing:border-box}body{margin:0;background:#101622;color:#e9edf5;font:16px system-ui}header{padding:28px 20px;background:#192237;border-bottom:1px solid #394560}h1{margin:0;font-size:30px;color:#ffd56b}header p{max-width:800px;color:#bac7dc}nav{display:flex;gap:10px;flex-wrap:wrap;position:sticky;top:0;background:#101622;padding:14px 20px;z-index:1}input,select{background:#243047;color:white;border:1px solid #586781;border-radius:8px;padding:12px;min-height:46px}input{flex:1;min-width:170px}main{display:grid;grid-template-columns:repeat(auto-fill,minmax(255px,1fr));gap:14px;padding:16px 20px}article{border:1px solid #394560;border-top:4px solid var(--color,#c1c9dc);background:#1b2537;border-radius:12px;padding:20px}h2{font-size:21px;margin:10px 0}small{color:#bac7dc}article p{line-height:1.5}code{word-break:break-word;color:#a6c4f6;font-size:12px}footer,#count{padding:8px 20px;color:#bac7dc}.stats{color:#ffd56b;font-weight:700}</style>
<header><small>ENGENHARIA REVERSA · REFERÊNCIA OFFLINE</small><h1>CardWars</h1><p>416 cartas recuperadas da build original, com textos em português. Este catálogo funciona por toque e sem conexão. É uma ferramenta de consulta para reconstrução; não é uma versão jogável.</p></header>
<nav><input id="query" type="search" aria-label="Buscar carta" placeholder="Buscar carta ou habilidade…"><select id="kind" aria-label="Tipo"><option value="">Todos os tipos</option><option value="creature">Criaturas</option><option value="spell">Feitiços</option><option value="building">Construções</option></select><select id="faction" aria-label="Facção"><option value="">Todas as facções</option></select></nav><div id="count" role="status"></div><main></main><footer>Valores de nível base, conforme tabelas da build. Artes e modelos 3D ainda não exportados.</footer><script>
const cards=__DATA__;const colors={Corn:'#ffe28b',Plains:'#8bd7ff',Cotton:'#f4aeeb',Swamp:'#a3dc7a',Sand:'#edbe80',Universal:'#c4b7fc'};
const q=document.querySelector('#query'),k=document.querySelector('#kind'),f=document.querySelector('#faction'),main=document.querySelector('main');
for(const faction of [...new Set(cards.map(c=>c.Faction))].sort()){const o=document.createElement('option');o.value=o.textContent=faction;f.append(o)}
const text=(tag,value,parent)=>{const el=document.createElement(tag);el.textContent=value;parent.append(el);return el};
function render(){const search=q.value.toLocaleLowerCase('pt-BR');const list=cards.filter(c=>(!k.value||c.kind===k.value)&&(!f.value||c.Faction===f.value)&&[c.name_pt,c.description_pt,c.ID,c.ScriptName].join(' ').toLocaleLowerCase('pt-BR').includes(search));main.replaceChildren();document.querySelector('#count').textContent=list.length+' cartas';for(const c of list){const a=document.createElement('article');a.style.setProperty('--color',colors[c.Faction]||'#c1c9dc');text('small',c.Faction+' · '+({creature:'Criatura',spell:'Feitiço',building:'Construção'}[c.kind])+' · Raridade '+c.Rarity,a);text('h2',c.name_pt,a);text('p','Custo '+c.Cost+(c.ATK!==undefined?' · ATQ '+c.ATK:'')+(c.DEF!==undefined?' · DEF '+c.DEF:''),a).className='stats';text('p',c.description_pt,a);if(c.AbilityType)text('small',c.AbilityType+(c.FloopCost?' · Custo FLOOP '+c.FloopCost:''),a);text('p',c.ID,a);text('code','Script: '+c.ScriptName+' · val1: '+(c.val1||'—')+' · val2: '+(c.val2||'—'),a);main.append(a)}}
q.addEventListener('input',render);k.addEventListener('change',render);f.addEventListener('change',render);render();
</script></html>'''.replace('__DATA__',payload)
(ROOT/'catalogo-mobile.html').write_text(page,encoding='utf-8')
print(json.dumps(load('evidence/findings-summary.json'),ensure_ascii=False))
