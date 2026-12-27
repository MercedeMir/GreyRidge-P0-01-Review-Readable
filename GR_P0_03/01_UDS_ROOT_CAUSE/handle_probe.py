import ctypes, ctypes.wintypes as wt, os, sys, time, subprocess, threading

ntdll = ctypes.WinDLL('ntdll')
kernel32 = ctypes.WinDLL('kernel32', use_last_error=True)

PROCESS_DUP_HANDLE = 0x0040
DUPLICATE_SAME_ACCESS = 0x0002
SystemExtendedHandleInformation = 64

class SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX(ctypes.Structure):
    _fields_ = [
        ('Object', ctypes.c_void_p),
        ('UniqueProcessId', ctypes.c_void_p),
        ('HandleValue', ctypes.c_void_p),
        ('GrantedAccess', wt.ULONG),
        ('CreatorBackTraceIndex', wt.USHORT),
        ('ObjectTypeIndex', wt.USHORT),
        ('HandleAttributes', wt.ULONG),
        ('Reserved', wt.ULONG),
    ]

class SYSTEM_HANDLE_INFORMATION_EX(ctypes.Structure):
    _fields_ = [
        ('NumberOfHandles', ctypes.c_void_p),
        ('Reserved', ctypes.c_void_p),
        ('Handles', SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX * 1),
    ]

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
        buf = ctypes.create_string_buffer(size)
        ret = wt.ULONG(0)
        st = ntdll.NtQuerySystemInformation(SystemExtendedHandleInformation, buf, size, ctypes.byref(ret))
        if st == 0:
            hdr = SYSTEM_HANDLE_INFORMATION_EX.from_buffer(buf)
            n = hdr.NumberOfHandles
            arr = (SYSTEM_HANDLE_TABLE_ENTRY_INFO_EX * n).from_buffer(buf, 16)
            return [(int(arr[i].UniqueProcessId), int(arr[i].HandleValue), int(arr[i].ObjectTypeIndex)) for i in range(n)]
        if (st & 0xffffffff) == 0xC0000004:
            size *= 2
            continue
        raise OSError(f'NtQuerySystemInformation failed {st:#x}')
    return []

def disk_paths_for_pid(pid, max_handles=None):
    entries = [e for e in query_handles() if e[0] == pid]
    hproc = kernel32.OpenProcess(PROCESS_DUP_HANDLE, False, pid)
    if not hproc:
        return {}
    cur = kernel32.GetCurrentProcess()
    res = {}
    try:
        for (_, hv, ti) in entries:
            if max_handles and len(res) >= max_handles:
                break
            dup = wt.HANDLE()
            ok = kernel32.DuplicateHandle(hproc, wt.HANDLE(hv), cur, ctypes.byref(dup), 0, False, DUPLICATE_SAME_ACCESS)
            if not ok:
                continue
            try:
                if kernel32.GetFileType(dup) == 1:  # FILE_TYPE_DISK
                    buf = ctypes.create_unicode_buffer(1024)
                    n = kernel32.GetFinalPathNameByHandleW(dup, buf, 1024, 0)
                    if n and n < 1024:
                        res[hv] = buf.value
            finally:
                kernel32.CloseHandle(dup)
    finally:
        kernel32.CloseHandle(hproc)
    return res

if __name__ == '__main__':
    if len(sys.argv) > 1 and sys.argv[1] == 'self':
        f = open(r'E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\uds_diag\_selftest.txt', 'a')
        try:
            paths = disk_paths_for_pid(os.getpid())
            hits = [v for v in paths.values() if 'DataStore' in v or '_selftest' in v]
            print('self handles', len(paths), 'hits', hits)
        finally:
            f.close()
        sys.exit(0)
    # Monitor mode: wait for Unity.DataStore processes and dump relevant paths
    pid = int(sys.argv[1])
    dur = float(sys.argv[2]) if len(sys.argv) > 2 else 30.0
    out = sys.argv[3] if len(sys.argv) > 3 else 'handle_probe_out.txt'
    t0 = time.time()
    lines = []
    seen_ds = set()
    last_unity = None
    while time.time() - t0 < dur:
        try:
            out_ps = subprocess.check_output(['powershell', '-NoProfile', '-Command', "Get-Process | Where-Object { $_.ProcessName -match '^(Unity|Unity\\.DataStore|AssetImportWorker)' } | ForEach-Object { '{0}:{1}' -f $_.Id,$_.ProcessName }"], text=True, creationflags=0x08000000)
        except Exception as e:
            out_ps = f'ERR {e}'
        ps = out_ps.strip().replace('\r', '').replace('\n', ',')
        ds_pids = []
        for tok in ps.split(','):
            if ':Unity.DataStore' in tok:
                try: ds_pids.append(int(tok.split(':')[0]))
                except: pass
        # Sample Unity handles periodically (not every loop to reduce overhead)
        if int((time.time() - t0) * 10) % 5 == 0:
            paths = disk_paths_for_pid(pid)
            rel = sorted(v for v in paths.values() if ('DataStore' in v or 'Library' in v or 'uds' in v.lower()))
            if rel != last_unity:
                lines.append(f'{time.time()-t0:7.2f} UNITY_HANDLES {rel}')
                last_unity = rel
        for dspid in ds_pids:
            if dspid not in seen_ds:
                seen_ds.add(dspid)
                lines.append(f'{time.time()-t0:7.2f} DATASTORE_SPAWN pid={dspid} procs=[{ps}]')
            paths = disk_paths_for_pid(dspid)
            rel = sorted(paths.values())
            lines.append(f'{time.time()-t0:7.2f} DS_{dspid}_HANDLES {rel}')
        time.sleep(0.1)
    open(out, 'w', encoding='utf-8').write('\n'.join(lines))
    print('wrote', out, len(lines))