# Work_Memo｜工作心得與 C# 範例

我把工作中遇到的問題、試過的解法和演算法練習記在這裡，方便日後回查。每個資料夾記錄一個主題，從 ODS 匯入、WinForms 表單回填，到用不同演算法解同一道題。

**[閱讀 30 篇工作心得](notes/README.md)** · [按主題找 67 個範例與紀錄](#主題索引) · [在本機執行範例](#快速開始)

## 從碰到的問題開始

| 我想查… | 從這裡看 |
|---|---|
| ODS 匯入讀哪張表？從哪一行檢查必填欄位？ | [工作表篩選](TestOdsReader_P1/TestOdsReader_P1/Form2.cs#L202) · [欄位對照與檢查條件](TestOdsReader_P1/TestOdsReader_P1/Form2.cs#L389) |
| 取消對話框後，為什麼下一列出現上一筆理由？ | [表單實例、靜態欄位與取消操作](notes/WinForms-對話框回填與靜態欄位殘值.md) |
| 為什麼 2023/2/29 也能轉成民國日期？ | [先驗證日期，再換算民國年](notes/西元轉民國年與日期驗證.md) |
| 多個工作依序輸出，代表它們依序完成嗎？ | [工作完成時間與結果排列](notes/Task.WaitAll與Task.WhenAll的等待及回傳順序.md) |
| 固定長度最大平均為什麼會漏掉第一個數？ | [用 `[9,1,2]` 和 `k = 1` 重現問題](notes/前綴和與滑動視窗-固定長度最大平均.md) |
| 想比較同一題的幾種解法？ | [矩陣搜尋的三種走法](二維陣列中的查找/) · [差分陣列與零陣列轉換](差分陣列/) |

## 快速開始

根目錄沒有共用方案。執行主控台範例時，請指定個別的 `.csproj`。查閱筆記、圖解或 SQL 時可直接開啟文件。

在 macOS 安裝 .NET 10 SDK 後，從儲存庫根目錄用 zsh 或 bash 執行下列指令。若使用較新的 SDK，請確認也裝有 .NET 10 執行階段。範例將建置輸出放進暫存目錄，避免改動專案裡既有的 `bin`、`obj` 檔案。

```sh
dotnet --list-sdks
dotnet --list-runtimes
dotnet run --project "PriorityQueue介紹/PriorityQueue介紹/PriorityQueue介紹.csproj" --artifacts-path "$(mktemp -d)"
```

[優先佇列範例](PriorityQueue介紹/PriorityQueue介紹/Program.cs) 放入元素 `1、2、3`，各自的優先權為 `100、10、50`。預設比較器先取較小的優先權數字，所以元素依 `2 → 3 → 1` 出隊。每一步檢查 `Count`、`Peek`、`Dequeue`，成功時會顯示以下摘要。

```text
Summary: 9/9 checks passed.
```

有些範例只印出結果，沒有檢查摘要。另有兩個範例會等待鍵盤輸入，執行時請留在終端機操作。

- [BackTrack](BackTrack/BackTrack/Program.cs) 輸入 `1` 到 `6` 選題，按任意鍵回選單，輸入 `0` 離開。
- [C# OOP 多型](C%23%20OOP%20多型/C%23%20OOP%20多型/Program.cs) 輸入整數加速值。例如輸入 `250`，加速後與呼叫 `Turbo()` 後的速度都是 `230`。

### 如何選擇執行環境

67 個主題中，59 個資料夾包含 60 份 C# 專案檔，另外 8 個收錄文字、SQL 或 Web Forms 片段。下表依專案檔宣告整理，個別範例仍可能需要額外套件或作業系統功能。

| 索引標示 | 閱讀或執行方式 |
|---|---|
| .NET 10、.NET 11 | 主控台範例。從根目錄將上方 `--project` 後的路徑換成目標 `.csproj`。其中 53 個主控台專案以 .NET 10 為目標，只有 `prefixSum` 使用 .NET 11。 |
| Windows | WinForms 專案，需在 Windows 上執行。WebView2 列印另需對應執行環境與印表機。 |
| Framework | Windows 上的舊版 .NET Framework 專案。請先確認對應開發工具與參考組件。 |
| 文件、SQL、Web Forms | 沒有獨立的 `.csproj`。可直接閱讀，Web Forms 頁面需搭配舊版 ASP.NET 網站環境。 |

**滑動視窗有兩套檢查。** [主程式](滑動視窗/SlidingWindow/SlidingWindow.csproj) 的 8 項內建檢查可單獨執行。[xUnit 測試專案](滑動視窗/SlidingWindow.Tests/SlidingWindow.Tests.csproj) 以 `net9.0` 引用 `net10.0` 主程式，執行 `dotnet test` 會在還原階段出現 `NU1201`。需先調整目標框架才能執行這套測試。

## 主題索引

展開分類後，點選資料夾可查看實作與原始紀錄。「筆記」連到可獨立閱讀的繁體中文文章，部分文章另有反例與修正寫法。若資料夾沿用早期名稱，可按實際主題找，例如 `呼叫其他class` 收錄 Trie，`動態規劃測試` 收錄物件導向範例。

<details>
<summary><strong>資料交換、SQL 與舊網站</strong>（6）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **ODS 匯入**<br>[`TestOdsReader_P1`](TestOdsReader_P1/) | 逐表建立資料表，僅對「匯入範例」或「{匯入範例}」讀取資料列，從第三行檢查廠商名稱及兩個類型欄位。 | Framework 4.5.2 | — |
| **Excel 格內換行**<br>[`ASP.NET匯出excel跨行合併`](ASP.NET匯出excel跨行合併/) | 記錄 HTML 匯出時指定同一格換行的 `<br>` 片段，未附完整匯出程式。 | 文件 | [閱讀](notes/ASP.NET匯出Excel-儲存格內換行.md) |
| **巢狀 JSON**<br>[`Json_reader`](Json_reader/) | 讀取 `data` 各筆資料，最後只印出整批狀態。筆記說明如何保留空格與陣列結構。 | .NET 10 | [閱讀](notes/巢狀JSON解析與欄位型別.md) |
| **SQL Server**<br>[`SQL知識`](SQL知識/) | 查詢欄位說明、預存程序原文與阻塞來源。部分腳本會異動資料，請先逐段閱讀。 | SQL | — |
| **Web Forms 加解密**<br>[`AES加密範例`](AES加密範例/) | 按鈕呼叫 `AesEncrypt` 和 `AESDecrypt`。另一個 `aesEncryptBase64` 未接到按鈕。 | Web Forms | [閱讀](notes/WebForms-AES加解密與系統互通.md) |
| **白箱檢測**<br>[`白箱應對`](白箱應對/) | 原文整理 HTML 與 URL 編解碼。筆記補充資料存取授權的檢查方式。 | 文件 | [閱讀](notes/白箱檢測-HTML與URL編碼及資料存取權限.md) |

</details>

<details>
<summary><strong>日期、隱碼與文字格式</strong>（6）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **民國年**<br>[`西元年轉民國年`](西元年轉民國年/) | 拆字串、年份減 1911、月日補零。原方法未驗證日期，筆記補上 `DateOnly` 寫法。 | .NET 10 | [閱讀](notes/西元轉民國年與日期驗證.md) |
| **電話隱碼**<br>[`資料隱碼中間三位`](資料隱碼中間三位/) | 比較一般長度、11 碼和 14 碼以上的左右保留量。 | .NET 10 | [閱讀](notes/隱碼規則-電話長度與遮蔽範圍.md) |
| **身分證隱碼**<br>[`身分證隱碼`](身分證隱碼/) | 遮住第 5 至 7 碼。不足十碼會照印原文，超過十碼會截掉尾端。 | .NET 10 | [閱讀](notes/隱碼規則-身分證索引與長度檢查.md) |
| **地址隱碼**<br>[`隱碼-保留前六個字`](隱碼-保留前六個字/) | 保留前六個 UTF-16 碼元，其餘補星號。長度不超過六時照印原文。 | .NET 10 | [閱讀](notes/隱碼規則-地址保留前六字.md) |
| **空格替換**<br>[`替換空格`](替換空格/) | 比較逐字附加與逆向填入 %20，涵蓋連續及頭尾空格。 | .NET 10 | [閱讀](notes/空格替換與雙指標逆向填充.md) |
| **羅馬數字**<br>[`Tuple方法介紹`](Tuple方法介紹/) | 用有序對照表處理 IV、IX 等減法記號。 | .NET 10 | [閱讀](notes/羅馬數字轉換與有序對照表.md) |

</details>

<details>
<summary><strong>Windows 桌面與列印</strong>（4）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **表格事件**<br>[`DG互傳在觸發按鈕`](DG互傳在觸發按鈕/) | 跨表單複製資料。Form2 只回應 `btnuse` 欄，Form3 只檢查列索引，另為第七欄手繪底線。 | Framework 4.5 | [閱讀](notes/WinForms-DataGridView跨表單顯示與手繪底線.md) |
| **對話框回填**<br>[`WinFormsApp1-測試dg按鈕`](WinFormsApp1-測試dg按鈕/) | 對話框關閉後從靜態欄位回填，未檢查是否取消。筆記示範用 `DialogResult` 避免沿用舊值。 | Windows · .NET 8 | [閱讀](notes/WinForms-對話框回填與靜態欄位殘值.md) |
| **動態排版**<br>[`FlowLayoutPanelDemo`](FlowLayoutPanelDemo/) | 在 FlowLayoutPanel 動態建立核取方塊，每五個換欄。 | Windows · .NET 6 | [閱讀](notes/WinForms-FlowLayoutPanel動態換欄.md) |
| **WebView2 列印**<br>[`webview2_test`](webview2_test/) | 比較列印預覽、直接列印與還原預設印表機。條碼目錄映射在 `ShowBarcode()`，載入時的呼叫已註解。 | Windows · .NET 7 | — |

</details>

<details>
<summary><strong>語言與物件導向</strong>（5）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **物件導向**<br>[`動態規劃測試`](動態規劃測試/) | 從帳戶、車輛、付款及圖形四個案例看封裝、繼承、多型與抽象。 | .NET 10 | — |
| **方法派送**<br>[`C# OOP 多型`](C%23%20OOP%20多型/) | 以 `Car` 變數呼叫 Honda 覆寫的加速方法和 Car 的 `Turbo()`，筆記補上轉型後的差異。 | .NET 10 | [閱讀](notes/CSharp多型-override與new.md) |
| **參考傳回**<br>[`參考傳回ref用法`](參考傳回ref用法/) | 用 `ref return` 將陣列中的 30 改為 0，另以整數變數比較傳值、回傳值、`out` 與 `ref`。 | .NET 10 | — |
| **頂層陳述式**<br>[`最上層陳述式必須在命名空間和型別宣告之前`](最上層陳述式必須在命名空間和型別宣告之前/) | 排查入口與型別宣告順序，搭配鏈結串列逐位加法。 | .NET 10 | [閱讀](notes/CSharp頂層陳述式與鏈結串列進位.md) |
| **C 指標**<br>[`c語言指標`](c語言指標/) | 逐步追蹤 `*p++`、`(*p)++` 和 `*++p` 各自改變的值與位置。 | 文件 | — |

</details>

<details>
<summary><strong>執行緒、工作與非同步</strong>（7）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **選用原則**<br>[`___隨手筆記`](___隨手筆記/) | 比較多工與平行處理，另收錄組合、排列的回溯選擇。 | 文件 | [閱讀](notes/多工與平行處理的選擇及回溯法比較.md) |
| **平行迴圈**<br>[`多工處理-使用 Parallel 類練習`](多工處理-使用%20Parallel%20類練習/) | 用獨立寫入位置維持 Parallel.ForEach 的輸出順序。 | .NET 10 | [閱讀](notes/Parallel.ForEach與結果順序.md) |
| **工作結果**<br>[`多工處理-使用 Task 類練習`](多工處理-使用%20Task%20類練習/) | 用 `Task.WaitAll` 等待兩個工作，再按陣列順序取值。筆記另示範 `await Task.WhenAll`。 | .NET 10 | [閱讀](notes/Task.WaitAll與Task.WhenAll的等待及回傳順序.md) |
| **執行緒**<br>[`多工處理-使用 Thread 類練習`](多工處理-使用%20Thread%20類練習/) | 先啟動兩條執行緒再 Join，觀察何時可讀取結果。 | .NET 10 | [閱讀](notes/Thread.Start與Join的執行順序.md) |
| **執行緒池**<br>[`多工處理-使用 ThreadPool練習`](多工處理-使用%20ThreadPool練習/) | 傳遞工作狀態，在 finally 通知 CountdownEvent 工作已結束。 | .NET 10 | — |
| **非同步彙總**<br>[`多工處理-使用 async 和 await練習`](多工處理-使用%20async%20和%20await練習/) | 用 Task.WhenAll 收集多筆結果，涵蓋空工作量與負值。 | .NET 10 | — |
| **取消工作**<br>[`catch使用差異`](catch使用差異/) | 原文討論 `ThreadAbortException` 被捕捉後仍會重拋的情況。筆記補充合作式取消。 | 文件 | [閱讀](notes/ThreadAbortException與合作式取消.md) |

</details>

<details>
<summary><strong>字典、排序與二分搜尋</strong>（9）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **單一數字**<br>[`Dic.FirstorDefault用法`](Dic.FirstorDefault用法/) | 以兩種字典查找方式及 XOR 找出只出現一次的數。 | .NET 10 | — |
| **雙向映射**<br>[`DictionaryEquals用法`](DictionaryEquals用法/) | 同時檢查字元到單字、單字到字元的對應關係。 | .NET 10 | — |
| **異位詞**<br>[`Dictionary存陣列資料輸出`](Dictionary存陣列資料輸出/) | 以排序後的字母作為鍵，保留原拼法與重複次數。 | .NET 10 | [閱讀](notes/異位詞分組與結果比對.md) |
| **排序與標記**<br>[`Array_Sort進階用法`](Array_Sort進階用法/) | 按數值和原索引決定取值順序，再標記相鄰元素。 | .NET 10 | — |
| **頻率排序**<br>[`list排序`](list排序/) | 出現次數由少到多，同頻時依數值降冪排列。 | .NET 10 | [閱讀](notes/頻率排序與同頻降冪比較器.md) |
| **第 k 小分數**<br>[`list內含二維陣列輸出範例`](list內含二維陣列輸出範例/) | 列舉分子分母組合，再以交叉乘積比較大小。 | .NET 10 | [閱讀](notes/第K小分數-交叉相乘比較法.md) |
| **計數排序**<br>[`計數排序`](計數排序/) | 由累積次數求位置，反向填入以維持相同值的順序。 | .NET 10 | [閱讀](notes/計數排序-反向填入與穩定性.md) |
| **二分搜尋**<br>[`二分法查找標準題`](二分法查找標準題/) | 在閉區間更新左右界，檢查命中及找不到的情況。 | .NET 10 | — |
| **重複數字**<br>[`陣列中重複的數字`](陣列中重複的數字/) | 對照 HashSet 與原地交換的值域限制和輸入副作用。 | .NET 10 | — |

</details>

<details>
<summary><strong>樹、堆疊、佇列與鏈結串列</strong>（7）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **優先佇列**<br>[`PriorityQueue介紹`](PriorityQueue介紹/) | 逐步比對 Count、Peek 和 Dequeue，區分元素與優先權。 | .NET 10 | — |
| **前綴樹 Trie**<br>[`呼叫其他class`](呼叫其他class/) | 共用節點走訪，區分完整單字與前綴命中。 | .NET 10 | — |
| **二元樹**<br>[`二元樹輸出`](二元樹輸出/) | 對同一棵樹做前序、中序、後序走訪與左右反轉。 | .NET 10 | — |
| **單調棧**<br>[`單調棧`](單調棧/) | 以柱狀圖追蹤左右最近的較小值，以及等高時的出棧規則。 | 文件 | — |
| **雙向串列**<br>[`linklist_Palindrome`](linklist_Palindrome/) | 從首尾向內比對回文，留意偶數長度時指標交錯的停止條件。 | .NET 10 | — |
| **單向串列**<br>[`linklist_Palindrome_single`](linklist_Palindrome_single/) | 快慢指標找中點，反轉後半段、比較並還原。 | .NET 10 | — |
| **含環串列**<br>[`linklist_Palindrome_cycle`](linklist_Palindrome_cycle/) | 先找環入口，再控制走訪範圍並用堆疊比對回文。 | .NET 10 | — |

</details>

<details>
<summary><strong>前綴和、差分與滑動視窗</strong>（5）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **區間查詢**<br>[`prefixSum`](prefixSum/) | 用 long 前綴表計算區間和，逐區間與直接加總交叉驗證。 | .NET 11 | — |
| **最大平均**<br>[`前綴和 Prefix Sum`](前綴和%20Prefix%20Sum/) | 就地計算前綴和，預設 `k = 4` 得到 12.75。筆記重現 `k = 1` 漏算首項並提供修法。 | .NET 10 | [閱讀](notes/前綴和與滑動視窗-固定長度最大平均.md) |
| **差分陣列**<br>[`差分陣列`](差分陣列/) | 以三種方法核對區間操作次數能否使陣列歸零。 | .NET 10 | — |
| **滑動視窗**<br>[`滑動視窗`](滑動視窗/) | 比較固定長度最大和、最長不重複子字串，另附 xUnit 測試。 | .NET 10（測試 9） | — |
| **不重複視窗**<br>[`Dic.TryAdd方法示範`](Dic.TryAdd方法示範/) | 用 `TryAdd` 維護頻率，求長度為 k 且所有元素互異的子陣列最大和。 | .NET 10 | — |

</details>

<details>
<summary><strong>圖論與矩陣</strong>（10）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **先修課程**<br>[`拓扑排序`](拓扑排序/) | 用三種 DFS 狀態區分回到祖先和重訪已完成的節點。 | .NET 10 | [閱讀](notes/先修課程-三狀態DFS判斷循環.md) |
| **DFS 拓樸排序**<br>[`拓樸排序_DFS`](拓樸排序_DFS/) | 追蹤遞迴路徑並檢查產生的順序是否滿足每條邊。 | .NET 10 | — |
| **Kahn 拓樸排序**<br>[`拓樸排序_Kahn's Algorithm`](拓樸排序_Kahn%27s%20Algorithm/) | 從零入度佇列開始移除邊，用處理數量判斷是否有環。 | .NET 10 | — |
| **帳戶合併**<br>[`進階排序string_CompareOrdinal`](進階排序string_CompareOrdinal/) | 以電子郵件串連帳戶，用 DFS 合併、去重並排序。 | .NET 10 | — |
| **全點對最短路徑**<br>[`Floyd-Warshall算法`](Floyd-Warshall算法/) | 逐一引入中繼點，更新距離矩陣並標示不可達位置。 | .NET 10 | — |
| **雙向 BFS**<br>[`雙向廣度優先搜尋`](雙向廣度優先搜尋/) | 從較小的一側擴展，檢查兩端何時相遇。 | .NET 10 | — |
| **島嶼數量**<br>[`Grid題目類型解法`](Grid題目類型解法/) | 用四向 DFS 標記陸地，示範重複測試前為何要逐列複製。 | .NET 10 | [閱讀](notes/島嶼數量-DFS與網格深層複製.md) |
| **矩陣搜尋**<br>[`二維陣列中的查找`](二維陣列中的查找/) | 比較逐格掃描、逐列二分及從右上角排除整列或整欄。 | .NET 10 | — |
| **向外螺旋**<br>[`二維陣列輸出`](二維陣列輸出/) | 從任意起點向外走，離開矩陣後仍繼續，只收集界內座標。 | .NET 10 | — |
| **向內螺旋**<br>[`順時針_螺旋_輸出矩陣內容`](順時針_螺旋_輸出矩陣內容/) | 順時針向內讀值，以 `int.MaxValue` 覆寫已走訪的格子，輸入需避開這個標記值。 | .NET 10 | — |

</details>

<details>
<summary><strong>回溯、動態規劃與位元運算</strong>（8）</summary>

| 主題與原始資料夾 | 內容 | 環境 | 筆記 |
|---|---|---|---|
| **回溯選單**<br>[`BackTrack`](BackTrack/) | 切換組合、排列、子集、括號、八皇后及數獨，對照狀態還原。 | .NET 10 | — |
| **組合總和**<br>[`Backtracking 回溯法`](Backtracking%20回溯法/) | 限制起始索引，允許重用候選值並避免重複排列。 | .NET 10 | [閱讀](notes/回溯法-組合總和與候選值重用.md) |
| **遞增子序列**<br>[`BitwiseSubsequence`](BitwiseSubsequence/) | 回溯列舉嚴格遞增子序列，收集相異的位元 OR 結果。 | .NET 10 | — |
| **爬樓梯**<br>[`優化遞迴方式`](優化遞迴方式/) | 由最後一步推導遞迴式，改用兩個變數滾動更新。 | .NET 10 | [閱讀](notes/爬樓梯-遞迴與滾動更新.md) |
| **回文切割**<br>[`回文切割`](回文切割/) | 用前綴最佳值求長度至少 k 的不重疊回文最大數量。 | .NET 10 | — |
| **整數回文**<br>[`迴文範例1`](迴文範例1/) | 比較字串反轉、反轉一半數字和雙指標，處理尾零與負數。 | .NET 10 | — |
| **最大偶數和**<br>[`Maximum even sum`](Maximum%20even%20sum/) | 分奇偶組選 K 個數。原方法在 `[1,2]` 選 2 個時會陷入無窮迴圈，筆記附無解判斷。 | .NET 10 | [閱讀](notes/最大偶數和-選取K個數與無解判斷.md) |
| **位元加減法**<br>[`計算兩數總和且不使用加減法`](計算兩數總和且不使用加減法/) | 用 XOR 和進位計算加法，再以補數延伸到減法。 | .NET 10 | — |

</details>

## 整理紀錄

[Markdown 評估報告](WorkMemo.md) 與 [HTML 互動報告](WorkMemo.html) 保存整理前 98 個主題的去留評估，部分連結沿用當時的本機路徑。查找目前仍保留的內容，請使用上方主題索引。
