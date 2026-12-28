# Web Forms 加解密頁面的互通紀錄

[回到索引](README.md) · 原評估 #2 · `AES加密範例`

這個資料夾只有頁面和 code-behind。維護時先從 `OnClick` 找執行路徑，因為檔案中有兩個名稱相似的加密方法。

| 頁面動作 | 實際呼叫順序 |
|---|---|
| 加密 | `TextBox1.Text → Button1_Click → AesEncrypt → Label1.Text` |
| 解密 | `TextBox2.Text → Button2_Click → AESDecrypt → Label2.Text` |

## 哪些約定不能只靠方法名稱猜

按鈕路徑的文字使用 UTF-8，二進位輸出以 Base64 傳遞，模式為 CBC、填充為 PKCS7。另一個 `aesEncryptBase64` 會先經雜湊處理材料，按鈕沒有選它。即使輸出外觀相同，也不能直接把兩條路徑互換。

原範例有寫死的材料，按鈕走的實作還將同一組位元組同時指定給 Key 和 IV。這是歷史相容性紀錄，新功能應避免重複使用 IV。解密例外會被轉成字串送回畫面，也就無法從回傳型別辨別成功或失敗。新介面應將錯誤與一般輸出分流。

## 日後要替換時

1. 先確認是否有頁面以外的呼叫端、舊資料與版本約定。本 repo 無法證明外部系統已停用。
2. 以專用測試材料，讓兩端交互驗證含中文、空白與換行的虛構內容，逐一比對還原後的文字。僅同一端自行往返無法證明互通。
3. 文件僅保存協議與結果，排除實際金鑰、識別資料及正式密文。舊資料的讀取需求與新資料的寫入方案分開決定。

參考 [Microsoft 對 IV 使用的說明](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca5401)。

## 歷史來源（GitHub · `b025bd8`）

[TestEncrypt.aspx L18](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/AES%E5%8A%A0%E5%AF%86%E7%AF%84%E4%BE%8B/TestEncrypt.aspx#L18) · [TestEncrypt.aspx.cs L31](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/AES%E5%8A%A0%E5%AF%86%E7%AF%84%E4%BE%8B/TestEncrypt.aspx.cs#L31) · [TestEncrypt.aspx.cs L122](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/AES%E5%8A%A0%E5%AF%86%E7%AF%84%E4%BE%8B/TestEncrypt.aspx.cs#L122) · [TestEncrypt.aspx.cs L138](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/AES%E5%8A%A0%E5%AF%86%E7%AF%84%E4%BE%8B/TestEncrypt.aspx.cs#L138)
