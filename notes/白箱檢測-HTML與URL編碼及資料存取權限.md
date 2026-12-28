# 白箱報告中的 HTML、URL 與資料存取問題

[回到索引](README.md) · 原評估 #83 · `白箱應對`

舊筆記的第一步是搜尋「白箱」尋找歷史修改。找到相似改法後，仍要追到這筆值最後被誰解讀。同一個 `A&B` 放進 HTML 文字、查詢參數和查詢權限判斷，需要三種不同處理。

| 最後的使用位置 | 期望 | 舊 ASP.NET 的處理方式 |
|---|---|---|
| HTML 文字節點 | 畫面看到 `A&B` | 若輸出層未自動編碼，對文字用 `HttpUtility.HtmlEncode`，原始標記含 `A&amp;B` |
| 查詢參數 q | 伺服器收到一個值 `A&B` | 對值用 `Server.UrlEncode`，形成 `q=A%26B` |
| 查詢結果的存取 | 僅允許有權限的使用者讀取該筆 | 由伺服器逐次驗證使用者對該資源的權限 |

## 常見的二次處理

連結帶兩個參數時，先編碼個別參數，再組成 URL。若手工寫入帶引號的 HTML 屬性，還要依屬性情境編碼。若框架已代勞，重複處理可能使使用者看到字面上的 `&amp;`。HTML 文字的做法不能直接套用到 JavaScript 或 CSS。

`HtmlDecode`、`UrlDecode` 用於還原已知編碼。先查框架取出的參數是否已經解碼，不能只為消除掃描提示就多做一次轉換。

原檔只列出 `Access Control: Database` 和 XSS 分類，沒有實際受影響的查詢或複測結果。交接時應留下報告項次、資料來源、輸出位置、修正前後的顯示結果，以及有權與無權兩種帳號的驗證紀錄。

參考 [OWASP 輸出編碼指引](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html) 與 [授權檢查指引](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)。

## 歷史來源（GitHub · `b025bd8`）

[白箱調整.MD L1](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E7%99%BD%E7%AE%B1%E6%87%89%E5%B0%8D/%E7%99%BD%E7%AE%B1%E8%AA%BF%E6%95%B4.MD#L1) · [白箱調整.MD L16](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E7%99%BD%E7%AE%B1%E6%87%89%E5%B0%8D/%E7%99%BD%E7%AE%B1%E8%AA%BF%E6%95%B4.MD#L16) · [白箱調整.MD L46](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E7%99%BD%E7%AE%B1%E6%87%89%E5%B0%8D/%E7%99%BD%E7%AE%B1%E8%AA%BF%E6%95%B4.MD#L46)
