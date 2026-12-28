# ASP.NET 匯出 Excel 時保留同一格內的換行

[回到索引](README.md) · 原評估 #3 · `ASP.NET匯出excel跨行合併`

當舊網站以 HTML 表格供 Excel 開啟，一個欄位有兩行文字，匯入後第二行若被 Excel 當成下一列，資料就可能與旁邊的欄位錯開。

原筆記只留下一個拼接片段。值得保留的是 `br` 上的 `mso-data-placement:same-cell`。前面的 `~` 只是當年字串的一部分，原檔沒有說明它的業務用途。

```html
<tr>
  <td>001</td>
  <td>第一行<br style="mso-data-placement:same-cell;">第二行</td>
  <td>待確認</td>
</tr>
```

## 如何判斷要解的是哪個問題

- 同一格放多行文字，才對應這個 HTML 匯入技巧。
- 多個實體儲存格合成一格，屬另一項需求。這段沒有設定 `rowspan` 或活頁簿的合併範圍。
- 若已改用原生 XLSX，應在儲存格內容放換行並設定文字換行，毋須把 HTML 標記當成儲存格值。

驗收時多放第二筆 `002`，用實際交付的 Excel 版本開啟，確認仍有兩筆、每筆三欄，且第一筆第二行仍在同一格。這份 repo 沒有匯出端或活頁簿可重播。動態資料應先依 [HTML 文字情境](白箱檢測-HTML與URL編碼及資料存取權限.md) 編碼，再插入固定標記。

[原筆記所附文章](https://blog.csdn.net/aocheng1859/article/details/101412233)

## 歷史來源（GitHub · `b025bd8`）

[ASP.NET匯出excel跨行合併.txt L5](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/ASP.NET%E5%8C%AF%E5%87%BAexcel%E8%B7%A8%E8%A1%8C%E5%90%88%E4%BD%B5/ASP.NET%E5%8C%AF%E5%87%BAexcel%E8%B7%A8%E8%A1%8C%E5%90%88%E4%BD%B5.txt#L5)
