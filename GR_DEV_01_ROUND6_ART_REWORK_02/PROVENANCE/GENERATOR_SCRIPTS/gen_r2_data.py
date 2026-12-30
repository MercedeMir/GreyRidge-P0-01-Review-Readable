import json, os
m = json.load(open(r'E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets\unity_export\assets_manifest.json', encoding='utf-8'))
slot = {}
for e in m.values():
    for s in e['slots']:
        slot[s['slot']] = s['diff']
order = {k: e['material_order_blender'] for k, e in m.items()}
L = []
A = L.append
A('// AUTO-GENERATED from out/rework02_assets/unity_export/assets_manifest.json (Poly Haven CC0 1.0)')
A('namespace GreyRidge.P1 {')
A('    public static class P1GoldSampleR2Data {')
A('        public static readonly string[] SlotKeys = new string[] {')
A(',\n'.join('            "%s"' % k for k in sorted(slot)))
A('        };')
A('        public static readonly string[] SlotTexBases = new string[] {')
A(',\n'.join('            "%s"' % slot[k] for k in sorted(slot)))
A('        };')
A('        public static readonly string[] ModelNames = new string[] {')
A(',\n'.join('            "%s"' % k for k in sorted(order)))
A('        };')
A('        public static readonly string[][] ModelSlots = new string[][] {')
A(',\n'.join('            new string[] { ' + ', '.join('"%s"' % s for s in order[k]) + ' }' for k in sorted(order)))
A('        };')
A('    }')
A('}')
open(r'E:\Game_AI_Agent\GreyRidgeGame_DEV01\Assets\_Project\Scripts\Runtime\P1\P1GoldSampleR2Data.cs', 'w', encoding='utf-8').write('\n'.join(L) + '\n')
print('written slots', len(slot), 'models', len(order))