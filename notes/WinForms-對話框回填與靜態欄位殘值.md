# 對話框關閉後為什麼讀到上一次的變更理由

[回到索引](README.md) · 原評估 #33 · `WinFormsApp1-測試dg按鈕`

原例從 `Change` 欄取出該列第 5 格 ID，開啟 Form2。按下送出時，Form2 建立另一個 `new Form1(data, reason)`。畫面上等待結果的仍是先前那個 Form1，所以把欄位改成 `static` 才會「讀得到」。代價是所有視窗共用同一份值。

## 回填規則與重現步驟

| 條件 | 原本寫入 edit 欄的值 |
|---|---|
| 理由去除前後空白後仍有內容 | 理由 |
| 理由空白、資料有值 | 資料 |
| 兩者皆空 | `no-data` |

Form2 雖按 ID 算出 a～e，最後傳回的卻是隨機大寫字母和輸入理由。文字框設 `MaxLength = 30`，另外在長度達 30 時提示。這些是示範行為，正式欄位規格仍須確認。

先在甲列輸入理由並送出，再開乙列直接關閉。原流程未檢查取消，也沒有重設靜態欄位，乙列可能寫進甲列理由。

## 建議讓同一個對話框交回結果

以下是主表單的事件片段。假設已確認點到有效資料列的 `Change` 欄，`grid` 是主表格，`e.RowIndex` 是點選列號。

```csharp
// 假設 Form2 公開 Reason、Data，送出時才設定 DialogResult.OK
var row = grid.Rows[e.RowIndex];
string id = row.Cells[4].Value?.ToString()?.Trim() ?? "";
using var dialog = new Form2(id);
if (dialog.ShowDialog(this) != DialogResult.OK) return;
string reason = dialog.Reason?.Trim() ?? "";
string data = dialog.Data?.Trim() ?? "";
row.Cells["edit"].Value = reason != "" ? reason : data != "" ? data : "no-data";
```

把取消定義成「不改動原值」。若開窗期間資料會重新繫結，請用穩定 ID 重新找列，避免依賴舊的列位置。另見 [Grid 點擊範圍](WinForms-DataGridView跨表單顯示與手繪底線.md)。

## 歷史來源（GitHub · `b025bd8`）

[Form1.cs L17](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form1.cs#L17) · [Form1.cs L92](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form1.cs#L92) · [Form2.cs L52](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form2.cs#L52) · [Form2.Designer.cs L58](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form2.Designer.cs#L58)
