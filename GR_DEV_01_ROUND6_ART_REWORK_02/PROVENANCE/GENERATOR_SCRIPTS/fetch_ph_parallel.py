"""Parallel range downloader for Poly Haven CC0 assets (glTF + textures), provenance + SHA-256."""
import json, os, sys, hashlib, urllib.request, time, pathlib, concurrent.futures, threading
ROOT = pathlib.Path(r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\rework02_assets\polyhaven")
UA = {"User-Agent": "GreyRidge-R2-art-pipeline/1.0"}

def fetch_json(url, retries=5):
    last=None
    for i in range(retries):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=60) as r: return json.load(r)
        except Exception as e: last=e; time.sleep(2+i*2)
    raise last

def head_size(url):
    req=urllib.request.Request(url, headers=UA, method="HEAD")
    with urllib.request.urlopen(req, timeout=30) as r:
        return int(r.headers.get("Content-Length", "0")), r.headers.get("Accept-Ranges","")

def get_range(url, start, end, dest, retries=6):
    last=None
    for i in range(retries):
        try:
            req=urllib.request.Request(url, headers={**UA, "Range": f"bytes={start}-{end}"})
            with urllib.request.urlopen(req, timeout=120) as r:
                data=r.read()
            if len(data) != end-start+1: raise IOError(f"short range {len(data)} != {end-start+1}")
            with open(dest,"wb") as f: f.write(data)
            return len(data)
        except Exception as e:
            last=e; time.sleep(1.5+i*1.5)
    raise last

def dl(url, dest, expected=None, workers=10, chunk=4*1024*1024):
    dest=pathlib.Path(dest); dest.parent.mkdir(parents=True, exist_ok=True)
    if dest.exists() and dest.stat().st_size>0 and (expected is None or dest.stat().st_size==expected):
        return dest.stat().st_size
    size = expected
    if not size:
        try: size,_=head_size(url)
        except Exception: size=None
    tmp=pathlib.Path(str(dest)+".part")
    if not size or size <= chunk*2:
        last=None
        for i in range(5):
            try:
                with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=180) as r, open(tmp,"wb") as f:
                    while True:
                        b=r.read(524288)
                        if not b: break
                        f.write(b)
                os.replace(tmp,dest); return dest.stat().st_size
            except Exception as e: last=e; time.sleep(2+i*2)
        raise last
    # parallel chunks
    nchunks=(size+chunk-1)//chunk
    part_dir=pathlib.Path(str(dest)+".parts"); part_dir.mkdir(exist_ok=True)
    jobs=[]
    for idx in range(nchunks):
        s=idx*chunk; e=min(size-1,(idx+1)*chunk-1)
        p=part_dir/f"{idx:04d}.{s}-{e}.part"
        exp=e-s+1
        if p.exists() and p.stat().st_size==exp: continue
        jobs.append((idx,s,e,p))
    if jobs:
        with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as ex:
            futs=[ex.submit(get_range,url,s,e,str(p)) for _,s,e,p in jobs]
            for f in concurrent.futures.as_completed(futs): f.result()
    with open(tmp,"wb") as out:
        for idx in range(nchunks):
            s=idx*chunk; e=min(size-1,(idx+1)*chunk-1)
            p=part_dir/f"{idx:04d}.{s}-{e}.part"
            with open(p,"rb") as f:
                while True:
                    b=f.read(2*1024*1024)
                    if not b: break
                    out.write(b)
    os.replace(tmp,dest)
    for f in part_dir.glob("*.part"): f.unlink()
    try: part_dir.rmdir()
    except OSError: pass
    return dest.stat().st_size

def sha256(path):
    h=hashlib.sha256()
    with open(path,"rb") as f:
        for b in iter(lambda:f.read(1048576), b""): h.update(b)
    return h.hexdigest()

REG=ROOT/"asset_registry.json"
reg=json.loads(REG.read_text(encoding="utf-8")) if REG.exists() else {}

def do_asset(asset, res="2k", workers=10):
    info=fetch_json(f"https://api.polyhaven.com/info/{asset}")
    files=fetch_json(f"https://api.polyhaven.com/files/{asset}")
    res = res if res in files.get("gltf", {}) else list(files["gltf"].keys())[0]
    g=files["gltf"][res]["gltf"]
    adir=ROOT/asset; adir.mkdir(parents=True, exist_ok=True)
    entries=[]
    def rec(rel, url, size):
        dest=adir/rel
        t0=time.time(); n=dl(url, dest, size, workers=workers)
        entries.append({"path":rel,"url":url,"bytes":n,"sha256":sha256(dest)})
        print(f"  {asset}:{rel} {n/1e6:.1f}MB in {time.time()-t0:.1f}s", flush=True)
    rec(pathlib.Path(g["url"]).name, g["url"], g.get("size"))
    # textures in parallel too
    inc=g.get("include",{})
    with concurrent.futures.ThreadPoolExecutor(max_workers=3) as ex:
        futs=[ex.submit(rec, rel, v["url"], v.get("size")) for rel,v in inc.items() if not rel.endswith(".bin")]
        for f in futs: f.result()
    for rel, v in inc.items():
        if rel.endswith(".bin"):
            rec(rel, v["url"], v.get("size"))
    r={"asset":asset,"name":info.get("name"),"source_page":f"https://polyhaven.com/a/{asset}",
       "api_info":f"https://api.polyhaven.com/info/{asset}","api_files":f"https://api.polyhaven.com/files/{asset}",
       "license":"CC0 1.0 Universal (public domain dedication)","license_url":"https://creativecommons.org/publicdomain/zero/1.0/",
       "polyhaven_license":"https://polyhaven.com/license","commercial_use":"allowed (CC0)",
       "modification_allowed":"allowed (CC0)","redistribution":"allowed (CC0), no attribution required; provenance recorded voluntarily",
       "resolution":res,"authors":info.get("authors"),"dimensions_mm":info.get("dimensions"),
       "polycount_source":info.get("polycount"),"categories":info.get("categories"),"files":entries,
       "total_bytes":sum(e["bytes"] for e in entries)}
    print(f"[{asset}] DONE {r['total_bytes']/1e6:.1f}MB", flush=True)
    return r

if __name__=="__main__":
    args=sys.argv[1:]; res="2k"; workers=12
    if args and args[0].startswith("res="): res=args.pop(0).split("=",1)[1]
    if args and args[0].startswith("workers="): workers=int(args.pop(0).split("=",1)[1])
    lock=threading.Lock()
    def save(r):
        with lock:
            reg[r["asset"]]=r; REG.write_text(json.dumps(reg,indent=2,ensure_ascii=False),encoding="utf-8")
    for a in args:
        try:
            r=do_asset(a,res,workers); save(r)
        except Exception as e:
            print("FAILED",a,repr(e),flush=True)
    print("registry",len(reg),flush=True)