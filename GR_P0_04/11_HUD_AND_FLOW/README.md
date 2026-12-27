# 11_HUD_AND_FLOW — HUD、科技面板、分辨率与结算回归

- 真实运行（attempt8 构建 / run attempt5，1280×720 窗口，PC_RPAsset，D3D11）：
  - `HUD_LAYOUT 1280x720 logicalW=1920.0 ... overlaps=0 outOfBounds=0 rightWide=True cardsLeft=True`
  - `TECH_PANEL expanded=True via=header_click`（科技面板真实展开，无遮挡）
  - `RESOLUTION_HI request=1600x900 actual=1600x900 dimsOk=True`
  - `HUD_LAYOUT 1600x900 ... overlaps=0 outOfBounds=0 rightWide=True cardsLeft=True`
  - `TECH_PANEL_HI 1600x900 expanded=True ... overlaps=0 outsideOrLegend=0 insideDock=True`
  - `RESOLUTION_RESTORE actual=1280x720 (resolved=True)`
  - `SETTLEMENT gameOver=True reason=tickets result=DEFEAT - RED WINS`；结算截图 1280×720 正常捕获（974,221 bytes，lum=1..255 ok=True）
- 截图（`captures/`，来自主摄像机真实运行画面）：
  - `PC_run_1280x720_battle.png`（含 HUD、蓝方 V15A/V14 R3 建筑可见）
  - `PC_run_1280x720_tech_expanded.png`
  - `PC_run_1280x720_settlement.png`
  - `PC_run_1600x900_battle.png`
  - `PC_run_1600x900_tech_expanded.png`
- `hud_checks_extracted.txt` 提取自 verify.log；未发现 HUD 功能/布局回归，P0-D-05 修复保持。
- 说明：HUD 为逻辑 1920 单位布局按分辨率缩放；1600×900 下全部越界/重叠检查为 0，并成功恢复 1280×720。