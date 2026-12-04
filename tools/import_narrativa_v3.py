# Importa docs/Narrativa_v3/Datos/dialogos_v3.json en Assets/_Game/Content/Case01/case.json.
# Solo sustituye la lista "dialogues"; el resto del caso no se toca. Uso: python tools/import_narrativa_v3.py
import json, sys, io
SRC = 'docs/Narrativa_v3/Datos/dialogos_v3.json'
DST = 'Assets/_Game/Content/Case01/case.json'
src = json.load(open(SRC, encoding='utf-8'))
case = json.load(open(DST, encoding='utf-8'))
chars = {c['id'] for c in case['characters']}
old = {d['id']: d for d in case['dialogues']}

def cond(c):
    o = {'op': c.get('op', ''), 'targetId': c.get('targetId', ''), 'valueInt': c.get('valueInt', 0),
         'valueString': c.get('valueString', ''), 'negate': c.get('negate', False)}
    o['anyOf'] = [{'op': a.get('op', ''), 'targetId': a.get('targetId', ''), 'valueInt': a.get('valueInt', 0),
                   'valueString': a.get('valueString', ''), 'negate': a.get('negate', False)} for a in c.get('anyOf', [])]
    return o

def eff(e):
    return {'op': e['op'], 'targetId': e.get('targetId', ''), 'valueInt': e.get('valueInt', 0),
            'valueString': e.get('valueString', ''), 'onceKey': e.get('onceKey', '')}

def variants(vs):
    return [{'conditions': [cond(c) for c in v['conditions']], 'text': v['text']} for v in vs or []]

out = []
for D in src['dialogues']:
    assert D['characterId'] in chars, D['id']
    nodes = []
    for nid, nd in D['nodes'].items():
        choices = []
        for ch in nd['choices']:
            branches = [{'to': b['to'], 'conditions': [cond(c) for c in b['conditions']],
                         'effects': [eff(e) for e in b['effects']], 'onceKeys': b.get('onceKeys', []),
                         'guard': b.get('guard', '')} for b in ch['branches']]
            choices.append({'id': ch['id'], 'text': ch['text'], 'repeat': ch.get('repeat', 'onceSession'),
                            'textVariants': variants(ch.get('textVariants')), 'branches': branches,
                            'sourceChoices': sorted({s for b in ch['branches'] for s in b.get('sourceChoices', [])})})
        nodes.append({'id': nid, 'text': nd.get('text', ''), 'auto': nd.get('auto', ''),
                      'textVariants': variants(nd.get('textVariants')), 'choices': choices})
    out.append({'id': D['id'], 'characterId': D['characterId'], 'entryNodeId': D['entry'],
                'reentryNodeId': D.get('reentry') or '', 'nodes': nodes})
case['dialogues'] = out
with io.open(DST, 'w', encoding='utf-8', newline='\n') as f:
    json.dump(case, f, ensure_ascii=False, indent=2)
print('dialogos importados:', len(out), 'nodos:', sum(len(d['nodes']) for d in out))
