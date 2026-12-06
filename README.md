# Sweet Catch! 專案內容
目前場景為 `SampleScene`。玩家使用方向鍵在 3×3 盤面移動盤子，接住由上方掉落的 Donut，並避開 Bomb。
場景主要物件：
- `Main Camera`：主攝影機，俯視遊戲盤面。
- `Directional Light`：方向光與場景陰影。
- `Global Volume`：全域後製效果。
- `Stage`：3×3 甜點方塊盤面。
- `Plate`：玩家控制的接物盤，固定在 Y = 1.7。
- `Donut`：掉落甜甜圈 Prefab。
- `Bomb`：掉落炸彈 Prefab。
- `CatchZone`：接物判定區。
- `HUD`：顯示分數、倒數時間與操作提示。
- `SweetCatch_Runtime`：管理遊戲流程、計分與物品產生。

## 製作流程與相關操作

### 1. Unity 專案建立
- 開啟 Unity Hub
- 建立 Unity 3D 專案
- 建立遊戲場景 SampleScene
- 匯入甜甜圈、炸彈、盤面方塊與盤子素材。

### 2. Unity 場景與物件配置
- 建立 3×3 甜點方塊盤面，調整主攝影機角度與 Directional Light。
- 將盤子放置在盤面上，Position Y 固定為 1.7。
- 建立 Donut 與 Bomb Prefab，設定 Rigidbody、Trigger Collider 與 Tag。
- 本專案依遊戲設定使用 Donut 名稱與 `Donut` Tag；Bomb 使用 `Bomb` Tag。
- 掉落物從方塊中央上方向下移動，會穿過方塊並由 CatchZone 判斷是否接到。
- 漏接物品會繼續下落，低於 Y = -0.3 後自動消失。

### 3. 盤子控制與接物功能
- 使用方向鍵控制盤子移動。
- 盤子每次移動到相鄰方塊的正中央，並限制在 3×3 盤面範圍內。
- Donut 接到後加分；Bomb 接到後扣分。
- 使用 CatchZone 的 Trigger Collider 偵測接取事件。

### 4. 分數、Combo 與倒數時間
- 接到 Donut：+1 分。
- 連續接到 3 個 Donut 後啟動 Combo，之後接到的每個 Donut +2 分。
- 接到 Bomb：-1 分，並重置 Combo。
- 漏接 Donut：重置 Combo。
- 漏接 Bomb：不影響 Combo。
- 遊戲時間為 60 秒；時間結束後停止產生物品並顯示最終分數。
- HUD 顯示 Score 與 Time，操作提示為「方向鍵移動盤子｜Donut +1｜Bomb -1」。

### 5. 物品產生與難度設計
- **產生間隔：1.2 秒，加入約 ±20% 隨機變化。** 平均產生頻率穩定，間隔變化則避免物品總是以固定節奏出現。
- **Bomb 機率：22%。** 讓玩家需要留意炸彈並及時移動，同時保留足夠的 Donut 讓玩家累積分數。
- **掉落高度：6。** 讓掉落物從盤面上方進入畫面，提供玩家觀察與移動時間。
- **初始向下速度：2–3.5；最高速度：4–6。** 遊戲開始時讓玩家熟悉操作，並在 60 秒內逐漸加快速度，增加後段挑戰。
- **盤面大小：3×3，格距：2.5。** 產生位置與盤子移動使用相同格距，讓掉落物及盤子對準方塊中央。
- **遊戲時間：60 秒。** 設定清楚的一局長度，讓玩家在時間內挑戰分數與 Combo。

### 6. C# 腳本
- `PlateController.cs`：控制盤子依方向鍵逐格移動，並限制移動範圍。
- `CandySpawner.cs`：依照產生間隔與 Bomb 機率產生掉落物，並逐漸提高掉落速度。
- `CatchGameDirector.cs`：管理分數、倒數時間、Combo 與遊戲結束。
- `CatchZone.cs`：偵測接取事件並通知遊戲計分。
- `CatchItem.cs`：處理漏接物品、Combo 重置與掉出場景後的清除。
- `Editor/SweetCatchSetup.cs`：建立作業場景、Prefab 與 HUD。

### 7. 作業繳交
- **GitHub：** [https://github.com/1unna24/1151VR-HW4-414262442](https://github.com/1unna24/1151VR-HW6-414262442)
- **YouTube：** [https://youtu.be/fjwdkxjOCyg](https://youtu.be/ATQDexyxTgo)
