"""Read Unity's actual build list, fileIDs and MonoScript GUIDs. No Unity installation required."""
from pathlib import Path
import re,sys
def one(pattern, text):
    m = re.search(pattern, text, re.M)
    return m[1] if m else None
def verify(root):
    root = Path(root).resolve()
    meta = {}
    for p in (root/'Assets').rglob('*.cs.meta'):
        gid = one(r'^guid: ([0-9a-f]{32})',p.read_text(encoding='utf-8-sig'))
        if gid in meta: raise ValueError('Duplicate MonoScript GUID: '+str(p))
        if gid: meta[gid]=p.name[:-8]
    paths = re.findall(r'- enabled: 1\s+path: (.+?\.unity)\s', (root/'ProjectSettings/EditorBuildSettings.asset').read_text())
    battle = [x for x in paths if Path(x).name in ('Game.unity','Game_BambooGrove.unity','Game_EclipseSanctuary.unity')]
    if len(battle)!=3 or len(set(battle))!=3: raise ValueError('All three campaign scenes must be in the build')
    checked=0
    for fn in battle:
        docs = re.split(r'(?m)^--- !u!(\d+) &(-?\d+)[^\n]*\n', (root/fn).read_text())
        data={docs[i+1]:(int(docs[i]),docs[i+2]) for i in range(1,len(docs),3)}
        comp={}; cams=[]
        for fid,(kind,t) in data.items():
            oid=one(r'^  m_GameObject: \{fileID: (\d+)', t)
            if kind==20 and one(r'^  m_Enabled: (\d+)',t)=='1':cams.append(oid)
            if kind!=114:continue
            classname=one(r'^  m_EditorClassIdentifier: Assembly-CSharp::CatsVsDemons\.([\w.]+)', t)
            if not classname:continue
            name=classname.split('.')[-1]
            gid=one(r'^  m_Script: \{fileID: 11500000, guid: ([0-9a-f]{32})',t)
            if meta.get(gid)!=name:raise ValueError(f'{fn}: {name} has no matching script: {gid}')
            if oid not in data or f'component: {{fileID: {fid}}}' not in data[oid][1]:raise ValueError(f'{fn}: orphan {name}')
            if one(r'^  m_Enabled: (\d+)',t)=='1':comp.setdefault(name,[]).append(oid)
            checked+=1
        def active(oid):return one(r'^  m_IsActive: (\d+)', data[oid][1])=='1'
        players=[o for o in comp.get('KinPrototypeController',[]) if active(o)]
        main=[o for o in cams if active(o) and one(r'^  m_TagString: (.+)$',data[o][1])=='MainCamera']
        if len(players)!=1 or players[0] not in comp.get('KinHealth',[]):raise ValueError(f'{fn}: controllable Kin lacks health')
        if len(main)!=1 or main[0] not in comp.get('CameraModeController',[]):raise ValueError(f'{fn}: camera controller is not on MainCamera')
    return len(battle),checked
if __name__=='__main__':
    n,b=verify(sys.argv[1] if len(sys.argv)>1 else Path(__file__).resolve().parents[3])
    print(f'PASS: {n} shipped scenes, {b} resolved game script bindings; active MainCamera and controllable Kin in each.')
