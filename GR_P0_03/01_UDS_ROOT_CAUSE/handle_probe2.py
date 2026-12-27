import ctypes, ctypes.wintypes as wt, os, sys, time, subprocess

ntdll = ctypes.WinDLL('ntdll')
kernel32 = ctypes.WinDLL('kernel32', use_last_error=True)
PROCESS_DUP_HANDLE = 0x0040
DUPLICATE_SAME_ACCESS = 0x0002

class E(ctypes.Structure):
    _fields_ = [('Object', ctypes.c_void_p),('UniqueProcessId', ctypes.c_void_p),('HandleValue', ctypes.c_void_p),('GrantedAccess', wt.ULONG),('CreatorBackTraceIndex', wt.USHORT),('ObjectTypeIndex', wt.USHORT),('HandleAttributes', wt.ULONG),('Reserved', wt.ULONG)]
class H(ctypes.Structure):
    _fields_ = [('NumberOfHandles', ctypes.c_void_p),('Reserved', ctypes.c_void_p),('Handles', E * 1)]

ntdll.NtQuerySystemInformation.restype = ctypes.c_long
ntdll.NtQuerySystemInformation.argtypes = [ctypes.c_ulong, ctypes.c_void_p, ctypes.c_ulong, ctypes.POINTER(ctypes.c_ulong)]
kernel32.OpenProcess.restype = wt.HANDLE
kernel32.OpenProcess.argtypes = [wt.DWORD, wt.BOOL, wt.DWORD]
kernel32.DuplicateHandle.restype = wt.BOOL
kernel32.DuplicateHandle.argtypes = [wt.HANDLE, wt.HANDLE, wt.HANDLE, ctypes.POINTER(wt.HANDLE), wt.DWORD, wt.BOOL, wt.DWORD]
kernel32.CloseHandle.argtypes = [wt.HANDLE]
kernel32.GetFileType.restype = wt.DWORD
kernel32.GetFileType.argtypes = [wt.HANDLE]
kernel32.GetFinalPathNameByHandleW.restype = wt.DWORD
kernel32.GetFinalPathNameByHandleW.argtypes = [wt.HANDLE, wt.LPWSTR, wt.DWORD, wt.DWORD]
kernel32.GetCurrentProcess.restype = wt.HANDLE

def query_handles():
    size = 1 << 20
    while size < (1 << 28):
        buf = ctypes.create_string_buffer(size); ret = wt.ULONG(0)
        st = ntdll.NtQuerySystemInformation(64, buf, size, ctypes.byref(ret))
        if st == 0:
            hdr = H.from_buffer(buf); n = hdr.NumberOfHandles
            arr = (E * n).from_buffer(buf, 16)
            return arr
        if (st & 0xffffffff) == 0xC0000004:
            size *= 2; continue
        raise OSError(st)
    return []

def disk_handles(pid):
    arr = query_handles()
    entries = [(int(e.HandleValue), int(e.GrantedAccess)) for e in arr if int(e.UniqueProcessId) == pid]
    hproc = kernel32.OpenProcess(PROCESS_DUP_HANDLE, False, pid)
    if not hproc: return []
    cur = kernel32.GetCurrentProcess(); res = []
    try:
        for hv, ga in entries:
            dup = wt.HANDLE()
            if not kernel32.DuplicateHandle(hproc, wt.HANDLE(hv), cur, ctypes.byref(dup), 0, False, DUPLICATE_SAME_ACCESS):
                continue
            try:
                if kernel32.GetFileType(dup) == 1:
                    buf = ctypes.create_unicode_buffer(1024)
                    n = kernel32.GetFinalPathNameByHandleW(dup, buf, 1024, 0)
                    if n and n < 1024:
                        p = buf.value
                        if 'DataStore' in p or 'Library\\ArtifactDB' in p or 'Library\\SourceAssetDB' in p or 'Editor-UDS' in p:
                            res.append((p, hv, ga))
            finally:
                kernel32.CloseHandle(dup)
    finally:
        kernel32.CloseHandle(hproc)
    return res

if __name__ == '__main__':
    pid = int(sys.argv[1]); dur = float(sys.argv[2]); out = sys.argv[3]
    t0 = time.time(); lines = []; last_u = None; ds_seen = {}
    while time.time() - t0 < dur:
        try:
            ps = subprocess.check_output(['powershell', '-NoProfile', '-Command', "Get-Process | Where-Object { $_.ProcessName -match '^(Unity|Unity\\.DataStore)$' } | ForEach-Object { '{0}:{1}' -f $_.Id,$_.ProcessName }"], text=True, creationflags=0x08000000).strip().replace('\r','').replace('\n',',')
        except Exception as ex:
            ps = f'ERR {ex}'
        ds = []
        for tok in ps.split(','):
            if ':Unity.DataStore' in tok:
                try: ds.append(int(tok.split(':')[0]))
                except: pass
        h = disk_handles(pid)
        key = tuple(sorted((p, ga) for p,hv,ga in h))
        if key != last_u:
            lines.append(f'{time.time()-t0:7.3f} UNITY pid={pid} ds={ds} HANDLES=' + ' | '.join(f'{os.path.basename(p)}[h={hv},ga=0x{ga:x}]' for p,hv,ga in sorted(h)))
            last_u = key
        for d in ds:
            hd = disk_handles(d)
            kd = tuple(sorted((p, ga) for p,hv,ga in hd))
            if ds_seen.get(d) != kd:
                lines.append(f'{time.time()-t0:7.3f} DS pid={d} HANDLES=' + ' | '.join(f'{os.path.basename(p)}[h={hv},ga=0x{ga:x}]' for p,hv,ga in sorted(hd)))
                ds_seen[d] = kd
        time.sleep(0.05)
    open(out,'w',encoding='utf-8').write('\n'.join(lines))
    print('wrote', out, len(lines))