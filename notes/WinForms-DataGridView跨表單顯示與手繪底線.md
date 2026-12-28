# DataGridView 跨表單顯示與手繪底線

[回到索引](README.md) · 原評估 #12 · `DG互傳在觸發按鈕`

畫面上看起來像按鈕的「變更」欄，在 Designer 中實際是唯讀的 `DataGridViewTextBoxColumn`。查點擊事件和文字樣式時，先辨認控制項型別，比依欄位名稱 `btnuse` 猜用途可靠。

## 從來源追到畫面

1. Form1 將五欄 DataTable 綁到 Grid。按鈕分別把整個 Grid 傳入 Form2、Form3 建構式，再以 `ShowDialog()` 開啟。
2. 子表單逐列複製前五格的值，另補用途與操作文字。這是一份快照，沒有自動雙向繫結。對話框返回後，原流程還會關閉 Form1。
3. Form2 只檢查 `btnuse` 和非負列索引。Form3 這段欄位判斷已被註解，執行中的 `CellContentClick` 只檢查列索引。所以點其他有內容的欄位也可能跳出訊息。

以下是事件處理片段。`grid` 是顯示資料的 DataGridView，`e` 是事件傳入的 DataGridViewCellEventArgs。

```csharp
// 建議放在 CellContentClick 開頭，先排除表頭和其他欄位
if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
if (grid.Columns[e.ColumnIndex].Name != "btnuse") return;
if (grid.Rows[e.RowIndex].IsNewRow) return;
```

## 底線偏掉時先看三個數字

`CellPainting` 判斷 `ColumnIndex == 6`，是從零算的第七欄。原註解寫第六欄，應以 Designer 的欄位順序為準。原程式先呼叫 `e.Paint`，再用 `TextRenderer.MeasureText` 量寬，將線畫在 `textRect.Y + textSize.Height + 6`，最後設 `e.Handled = true`。

其中 `+6` 是手動微調值。調字型、DPI、列高或對齊方式後，重新檢查底線是否超出儲存格。`CellFormatting` 雖有掛接，內部兩段格式實驗都被註解。若只是要可點擊的文字，優先評估連結欄位。

回傳編輯結果另見 [對話框如何回填同一列](WinForms-對話框回填與靜態欄位殘值.md)。

## 歷史來源（GitHub · `b025bd8`）

[Form1.cs L59](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form1.cs#L59) · [Form2.cs L54](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form2.cs#L54) · [Form3.cs L39](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form3.cs#L39) · [Form3.cs L113](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form3.cs#L113) · [Form3.Designer.cs L39](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form3.Designer.cs#L39)
