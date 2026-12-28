# FlowLayoutPanel 每五個核取方塊換欄

[回到索引](README.md) · 原評估 #18 · `FlowLayoutPanelDemo`

這個畫面預設建立十個 CheckBox。`FlowDirection.TopDown` 先往下排列，所以「每五個折行」在畫面上是第六個出現在右邊新欄。

```text
高度足夠時，輸入 12
cb1   cb6    cb11
cb2   cb7    cb12
cb3   cb8
cb4   cb9
cb5   cb10
```

## 重新產生時的順序

1. 原程式在 `count <= 0` 時直接返回，既有項目仍在。若零代表清空，應調整清空與判斷的先後。
2. 有效數量先 `Controls.Clear()`，每個新項目分配名稱與文字，並共用 `CheckedChanged`。
3. `WrapContents = true` 允許碰到面板邊界換欄，`AutoScroll = true` 允許捲動。強制換欄設在每組**最後一個**項目。

以下片段放在產生控制項的迴圈內，`flowDemo` 是表單上的 FlowLayoutPanel，`lblMessage` 是用來顯示狀態的 Label。

```csharp
// 示意片段，i 從 1 開始
var cb = new CheckBox { Name = $"cb{i}", Text = $"cb{i}" };
cb.CheckedChanged += (_, _) =>
    lblMessage.Text = cb.Checked ? $"{cb.Name} 已勾選" : $"{cb.Name} 已取消";
flowDemo.Controls.Add(cb);
flowDemo.SetFlowBreak(cb, i % 5 == 0);
```

面板太矮時，可能不到五個便先換欄。若規格要求每欄精確五個，需另外控制可用高度或改用固定格線。上方片段已分開處理兩種狀態。原事件只按 sender 名稱顯示「正被勾選」，取消勾選也會觸發，應同步讀 `Checked`。驗收時依序輸入 12、3，再勾選和取消同一項。

## 歷史來源（GitHub · `b025bd8`）

[Form1.cs L10](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/FlowLayoutPanelDemo/FlowLayoutPanelDemo/Form1.cs#L10) · [Form1.cs L22](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/FlowLayoutPanelDemo/FlowLayoutPanelDemo/Form1.cs#L22) · [Form1.cs L46](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/FlowLayoutPanelDemo/FlowLayoutPanelDemo/Form1.cs#L46)
