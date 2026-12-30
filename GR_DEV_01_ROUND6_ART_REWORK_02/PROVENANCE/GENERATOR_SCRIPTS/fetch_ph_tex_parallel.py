import json, sys, pathlib, time, concurrent.futures, hashlib
sys.path.insert(0, r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets")
from fetch_ph_parallel import fetch_json, dl, sha256
ROOT=pathlib.Path(r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets\polyhaven_tex")
ROOT.mkdir(parents=True, exist_ok=True)
REG=ROOT/"texture_registry.json"
reg=json.loads(REG.read_text(encoding="utf-8")) if REG.exists() else {}
assets=sys.argv[1:] or ["leafy_grass","sparse_grass","forrest_ground_01","dry_ground_01","stony_dirt_path","gravel_road","brown_mud_leaves_01","muddy_tracks"]
def do(a):
    info=fetch_json(f"https://api.polyhaven.com/info/{a}")
    files=fetch_json(f"https://api.polyhaven.com/files/{a}")
    adir=ROOT/a; adir.mkdir(parents=True, exist_ok=True)
    entries=[]
    def rec(key, v):
        j=v["2k"]["jpg"]; dest=adir/f"{a}_{key}_2k.jpg"
        n=dl(j["url"], dest, j.get("size"), workers=12, chunk=2*1024*1024)
        entries.append({"map":key,"path":dest.name,"url":j["url"],"bytes":n,"md5_api":j.get("md5"),"sha256":sha256(dest)})
    with concurrent.futures.ThreadPoolExecutor(max_workers=4) as ex:
        futs=[ex.submit(rec,k,files[k]) for k in ["Diffuse","nor_gl","arm","Displacement"] if k in files and "2k" in files[k]]
        for f in futs: f.result()
    r={"asset":a,"name":info.get("name"),"source_page":f"https://polyhaven.com/a/{a}","license":"CC0 1.0 Universal",
       "license_url":"https://creativecommons.org/publicdomain/zero/1.0/","polyhaven_license":"https://polyhaven.com/license",
       "commercial_use":"allowed (CC0)","modification_allowed":"allowed (CC0)","redistribution":"allowed (CC0)",
       "resolution":"2k","authors":info.get("authors"),"dimensions_mm":info.get("dimensions"),"files":entries,
       "total_bytes":sum(e["bytes"] for e in entries)}
    print(f"[tex {a}] files={len(entries)} {r['total_bytes']/1e6:.1f}MB", flush=True)
    return r
for a in assets:
    try:
        r=do(a); reg[r["asset"]]=r
    except Exception as e: print("FAILED",a,repr(e),flush=True)
REG.write_text(json.dumps(reg,indent=2,ensure_ascii=False),encoding="utf-8")
print("done",len(reg))