# GR_P0_03 SHA-256 完整性清单

- `GR_P0_03_SHA256SUMS.txt`：覆盖 `Docs/Evidence/GR_P0_03/` 下全部交付文件（不含 `10_HASHES/GR_P0_03_SHA256SUMS.txt` 自身、`10_HASHES/REVIEW_ACCESS_SHA256SUMS.txt` 及其顶层副本），格式为 `SHA256  relative/path`，路径相对 `GR_P0_03/`。
- `REVIEW_ACCESS_SHA256SUMS.txt`：关键入口文件（总报告、访问索引、各目录 README、测试 XML、构建/运行记录）的快速校验子集。
- 根目录 `GR_P0_03_SHA256SUMS.txt` 为 `10_HASHES/GR_P0_03_SHA256SUMS.txt` 的同内容副本，便于 GitHub 目录首页直接打开。

## 校验方式

Windows PowerShell（下载到本地后）：

```powershell
Get-Content .\GR_P0_03_SHA256SUMS.txt | ForEach-Object {
  $hash, $rel = $_ -split '  ', 2
  $actual = (Get-FileHash -LiteralPath $rel -Algorithm SHA256).Hash.ToLower()
  "{0}  {1}" -f ($(if ($actual -eq $hash) { 'OK  ' } else { 'FAIL' })), $rel
}
```

Linux / macOS：

```bash
sha256sum -c GR_P0_03_SHA256SUMS.txt
```

## 说明

- 清单由 `Get-FileHash -Algorithm SHA256` 生成，哈希小写十六进制。
- 大型 Windows 构建产物（约 466 MB）未入 GitHub 仓库，其 EXE SHA-256 已记录于 `04_PLAYMODE/windows_pc/pc-build-record.json` 与 `GR_P0_03_CLOSEOUT_REPORT.md`；本清单不包含未上传的二进制产物。
- 历史 attempt1 重试记录与旧版对照图也在清单内，均属于保留证据，不冒充最终结果。