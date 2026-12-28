# Work_Memo 工作筆記去留評估

**98 個資料夾｜31 個可直接刪除、30 個先萃取、37 個完整保留**

**先看哪幾項**　先檢視 #59 空殼、#35 重複解法、#74 和 #75 的簡化版本，再看其餘入門練習。#24 與 #32、#66 與 #73 用法各異，建議刪除的理由是重建成本低。

**哪些要等到萃取完成**　先集中處理 #87、#88、#96 的隱碼規則，接著整理 #12、#33 的表單互動。每則記下原始問題、限制、最小片段、正常與例外輸入，逐一回查後才考慮移除。#2 尚需確認外部互通需求。已是 Markdown 的項目只需併入主題筆記。

**哪些值得保留**　優先保護 #30 ODS 匯入、#49 WebView2 列印和 #28 SQL 查詢。其餘保留項多有跨方法比較、配圖、規格或可檢查的測資。#40 有偶數長度的邊界疑點，#82 有目標版本差異，保留代表有參考價值，未保證程式正確。

**相依性與 Mac**　90 份 csproj 分布在 89 夾，82 份 net10.0、net9.0 與 net11.0 各一、4 份 Windows 目標、2 份舊 Framework。其餘 9 夾含 Web Forms 與純筆記。專案與方案檔未見跨頂層引用。#82 的測試引用同夾主程式，#30 引用同夾 packages，請保留這些關係。

**空間與內容分開看**　3,780 個追蹤檔中，obj 有 1,411 個、bin 有 813 個、.vs 有 463 個。三者共 77.4 MiB，約占追蹤檔案大小的 80.6%。光 #49 就有 26.5 MiB。可另案檢視產物，先核對有無無法重建的檔案。這些數字不等於 Git 歷史可縮減量。

**判讀限制**　以 c7da17d 的 Git 頂層目錄為準，檢視主要原始碼、註解、文件與專案設定。未逐一審查第三方套件、產物及編輯器設定。AI 可重建性是依標準程度、現有替代與特殊條件判斷，未實測生成。未建置或執行，無法排除執行期、外部使用方及本機未追蹤檔案的依賴。清單僅供決策，未執行摘錄或刪除。

## 可直接刪除

### #1　3乘5陣列取總和　·　net10.0

固定矩陣的亂數、走訪及加總，與 #51 同屬基礎練習。附帶的 .github 範本在 #15 有逐檔相同副本。

- [3乘5陣列取總和/Program.cs:55](/Users/qiuzili/WorkMemo/Work_Memo/3%E4%B9%985%E9%99%A3%E5%88%97%E5%8F%96%E7%B8%BD%E5%92%8C/3%E4%B9%985%E9%99%A3%E5%88%97%E5%8F%96%E7%B8%BD%E5%92%8C/Program.cs#L55)

### #9　C# OOP 封裝　·　net10.0

車速透過加速和煞車方法改變。封裝與狀態限制可由 #60 的帳戶範例涵蓋。

- [C# OOP 封裝/Program.cs:39](/Users/qiuzili/WorkMemo/Work_Memo/C%23%20OOP%20%E5%B0%81%E8%A3%9D/C%23%20OOP%20%E5%B0%81%E8%A3%9D/Program.cs#L39)

### #10　C# OOP 抽象　·　net10.0

只有具體 Car 類別及兩個操作，#60 已有更完整的抽象與實作示範。

- [C# OOP 抽象/Program.cs:28](/Users/qiuzili/WorkMemo/Work_Memo/C%23%20OOP%20%E6%8A%BD%E8%B1%A1/C%23%20OOP%20%E6%8A%BD%E8%B1%A1/Program.cs#L28)

### #11　C# OOP 繼承　·　net10.0

Honda、Nissan 共用 Car 的基礎練習。#60 的車輛案例和 #8 的差異筆記足以承接。

- [C# OOP 繼承/Program.cs:62](/Users/qiuzili/WorkMemo/Work_Memo/C%23%20OOP%20%E7%B9%BC%E6%89%BF/C%23%20OOP%20%E7%B9%BC%E6%89%BF/Program.cs#L62)
- [C# OOP 繼承/Program.cs:100](/Users/qiuzili/WorkMemo/Work_Memo/C%23%20OOP%20%E7%B9%BC%E6%89%BF/C%23%20OOP%20%E7%B9%BC%E6%89%BF/Program.cs#L100)

### #17　Fibonacci　·　net10.0

單純滾動兩項的 Fibonacci。範例取第 100 項已超過 long 範圍，不適合拿輸出當答案。遞推概念見 #57。

- [Fibonacci/Program.cs:17](/Users/qiuzili/WorkMemo/Work_Memo/Fibonacci/Fibonacci/Program.cs#L17)
- [Fibonacci/Program.cs:29](/Users/qiuzili/WorkMemo/Work_Memo/Fibonacci/Fibonacci/Program.cs#L29)

### #21　IList宣告與初始化方法　·　net10.0

以巢狀清單表示路徑，收集出發城市再找終點。標準集合查找，沒有額外路線規則。

- [IList宣告與初始化方法/Program.cs:23](/Users/qiuzili/WorkMemo/Work_Memo/IList%E5%AE%A3%E5%91%8A%E8%88%87%E5%88%9D%E5%A7%8B%E5%8C%96%E6%96%B9%E6%B3%95/IList%E5%AE%A3%E5%91%8A%E8%88%87%E5%88%9D%E5%A7%8B%E5%8C%96%E6%96%B9%E6%B3%95/Program.cs#L23)
- [IList宣告與初始化方法/Program.cs:45](/Users/qiuzili/WorkMemo/Work_Memo/IList%E5%AE%A3%E5%91%8A%E8%88%87%E5%88%9D%E5%A7%8B%E5%8C%96%E6%96%B9%E6%B3%95/IList%E5%AE%A3%E5%91%8A%E8%88%87%E5%88%9D%E5%A7%8B%E5%8C%96%E6%96%B9%E6%B3%95/Program.cs#L45)

### #23　ListNode輸出範例　·　net10.0

遞迴先處理尾端，再跳過指定值。標準鏈結串列刪除題，沒有特殊節點契約。

- [ListNode輸出範例/Program.cs:58](/Users/qiuzili/WorkMemo/Work_Memo/ListNode%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/ListNode%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/Program.cs#L58)

### #24　List去除重複項目　·　net10.0

逐筆排除 B 已含的 A 元素，A 自身的重複仍可能留下。這是差集式篩選，與 #32 的去重用途不同，兩者皆容易重建。

- [List去除重複項目/Program.cs:38](/Users/qiuzili/WorkMemo/Work_Memo/List%E5%8E%BB%E9%99%A4%E9%87%8D%E8%A4%87%E9%A0%85%E7%9B%AE/List%E5%8E%BB%E9%99%A4%E9%87%8D%E8%A4%87%E9%A0%85%E7%9B%AE/Program.cs#L38)

### #26　OOP-class-1　·　net10.0

建立兩隻貓、讀取名稱、呼叫物件方法。#60 已涵蓋類別與實例的教學需求。

- [OOP-class-1/Program.cs:28](/Users/qiuzili/WorkMemo/Work_Memo/OOP-class-1/OOP-class-1/Program.cs#L28)
- [OOP-class-1/Program.cs:86](/Users/qiuzili/WorkMemo/Work_Memo/OOP-class-1/OOP-class-1/Program.cs#L86)

### #29　Stack練習　·　net10.0

固定數列 Push 與 Pop 的後進先出驗證。#64 和 #41 已展示堆疊在問題中的用途。

- [Stack練習/Program.cs:38](/Users/qiuzili/WorkMemo/Work_Memo/Stack%E7%B7%B4%E7%BF%92/Stack%E7%B7%B4%E7%BF%92/Program.cs#L38)
- [Stack練習/Program.cs:55](/Users/qiuzili/WorkMemo/Work_Memo/Stack%E7%B7%B4%E7%BF%92/Stack%E7%B7%B4%E7%BF%92/Program.cs#L55)

### #32　Unique_List　·　net10.0

同一 List 以 Distinct 去重，另包成函式重做。標準 API 即可重現。

- [Unique_List/Program.cs:36](/Users/qiuzili/WorkMemo/Work_Memo/Unique_List/Unique_List/Program.cs#L36)
- [Unique_List/Program.cs:51](/Users/qiuzili/WorkMemo/Work_Memo/Unique_List/Unique_List/Program.cs#L51)

### #34　WinFormsApp_CreateLog_Fun　·　net7.0-windows

按日期命名、建立目錄、附時間追加文字。註解提到開通流程，實作只有測試訊息，未見各步驟的記錄規格。

- [WinFormsApp_CreateLog_Fun/Form1.cs:32](/Users/qiuzili/WorkMemo/Work_Memo/WinFormsApp_CreateLog_Fun/WinFormsApp_CreateLog_Fun/Form1.cs#L32)
- [WinFormsApp_CreateLog_Fun/Form1.cs:55](/Users/qiuzili/WorkMemo/Work_Memo/WinFormsApp_CreateLog_Fun/WinFormsApp_CreateLog_Fun/Form1.cs#L55)

### #35　XOR用法,判斷數字只出現一次　·　net10.0

SingleNumber3 的 XOR 累積已在 #13 第 161 行保留，可由同一組方法比較替代。

- [XOR用法,判斷數字只出現一次/Program.cs:64](/Users/qiuzili/WorkMemo/Work_Memo/XOR%E7%94%A8%E6%B3%95%2C%E5%88%A4%E6%96%B7%E6%95%B8%E5%AD%97%E5%8F%AA%E5%87%BA%E7%8F%BE%E4%B8%80%E6%AC%A1/XOR%E7%94%A8%E6%B3%95%2C%E5%88%A4%E6%96%B7%E6%95%B8%E5%AD%97%E5%8F%AA%E5%87%BA%E7%8F%BE%E4%B8%80%E6%AC%A1/Program.cs#L64)

### #37　bebblesort　·　net10.0

典型雙層迴圈、相鄰交換與縮短右界，僅固定輸入。沒有客製比較規則。

- [bebblesort/Program.cs:35](/Users/qiuzili/WorkMemo/Work_Memo/bebblesort/bebblesort/Program.cs#L35)

### #43　list_reverse　·　net10.0

字串 List 的反轉與列印。不同於 #42 的節點重接，API 範例可隨時重建。

- [list_reverse/Program.cs:19](/Users/qiuzili/WorkMemo/Work_Memo/list_reverse/list_reverse/Program.cs#L19)
- [list_reverse/Program.cs:46](/Users/qiuzili/WorkMemo/Work_Memo/list_reverse/list_reverse/Program.cs#L46)

### #46　post-increment　·　net10.0

單一整數示範前後遞增與輸出時機。#39 已有更需逐步追蹤的案例。

- [post-increment/Program.cs:26](/Users/qiuzili/WorkMemo/Work_Memo/post-increment/post-increment/Program.cs#L26)

### #48　return array output　·　net10.0

字典記下已掃過的索引並查補數，回傳兩個索引。典型 Two Sum，沒有額外需求。

- [return array output/Program.cs:47](/Users/qiuzili/WorkMemo/Work_Memo/return%20array%20output/return%20array%20output/Program.cs#L47)

### #50　不規則陣列　·　net10.0

各列長度不同的 jagged array，以每列 Length 走訪加總。標準語法範例。

- [不規則陣列/Program.cs:24](/Users/qiuzili/WorkMemo/Work_Memo/%E4%B8%8D%E8%A6%8F%E5%89%87%E9%99%A3%E5%88%97/%E4%B8%8D%E8%A6%8F%E5%89%87%E9%99%A3%E5%88%97/Program.cs#L24)
- [不規則陣列/Program.cs:48](/Users/qiuzili/WorkMemo/Work_Memo/%E4%B8%8D%E8%A6%8F%E5%89%87%E9%99%A3%E5%88%97/%E4%B8%8D%E8%A6%8F%E5%89%87%E9%99%A3%E5%88%97/Program.cs#L48)

### #51　亂數產生陣列做加總　·　net10.0

一維亂數、逐項輸出和加總，與 #1 的核心練習相同，未見額外資料約束。

- [亂數產生陣列做加總/Program.cs:35](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%82%E6%95%B8%E7%94%A2%E7%94%9F%E9%99%A3%E5%88%97%E5%81%9A%E5%8A%A0%E7%B8%BD/%E4%BA%82%E6%95%B8%E7%94%A2%E7%94%9F%E9%99%A3%E5%88%97%E5%81%9A%E5%8A%A0%E7%B8%BD/Program.cs#L35)
- [亂數產生陣列做加總/Program.cs:69](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%82%E6%95%B8%E7%94%A2%E7%94%9F%E9%99%A3%E5%88%97%E5%81%9A%E5%8A%A0%E7%B8%BD/%E4%BA%82%E6%95%B8%E7%94%A2%E7%94%9F%E9%99%A3%E5%88%97%E5%81%9A%E5%8A%A0%E7%B8%BD/Program.cs#L69)

### #53　二分法找mid寫法　·　net10.0

比較兩種中點公式，範例僅用 0 到 11。#54 第 98 行已有差值寫法與實際區間更新。

- [二分法找mid寫法/Program.cs:34](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%88%86%E6%B3%95%E6%89%BEmid%E5%AF%AB%E6%B3%95/%E4%BA%8C%E5%88%86%E6%B3%95%E6%89%BEmid%E5%AF%AB%E6%B3%95/Program.cs#L34)
- [二分法找mid寫法/Program.cs:50](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%88%86%E6%B3%95%E6%89%BEmid%E5%AF%AB%E6%B3%95/%E4%BA%8C%E5%88%86%E6%B3%95%E6%89%BEmid%E5%AF%AB%E6%B3%95/Program.cs#L50)

### #59　動態決定迴圈次數以及要跑資料　·　net10.0

Main 是空的，README 第 9 行也確認沒有行為。名稱提到的動態迴圈尚未實作，是最明確的刪除候選。

- [動態決定迴圈次數以及要跑資料/Program.cs:11](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8B%95%E6%85%8B%E6%B1%BA%E5%AE%9A%E8%BF%B4%E5%9C%88%E6%AC%A1%E6%95%B8%E4%BB%A5%E5%8F%8A%E8%A6%81%E8%B7%91%E8%B3%87%E6%96%99/%E5%8B%95%E6%85%8B%E6%B1%BA%E5%AE%9A%E8%BF%B4%E5%9C%88%E6%AC%A1%E6%95%B8%E4%BB%A5%E5%8F%8A%E8%A6%81%E8%B7%91%E8%B3%87%E6%96%99/Program.cs#L11)

### #62　各型態大小　·　net10.0

逐型別比對 sizeof 與固定數字，屬可直接重建的語言參考表，沒有外部資料布局需求。

- [各型態大小/Program.cs:22](/Users/qiuzili/WorkMemo/Work_Memo/%E5%90%84%E5%9E%8B%E6%85%8B%E5%A4%A7%E5%B0%8F/%E5%90%84%E5%9E%8B%E6%85%8B%E5%A4%A7%E5%B0%8F/Program.cs#L22)
- [各型態大小/Program.cs:26](/Users/qiuzili/WorkMemo/Work_Memo/%E5%90%84%E5%9E%8B%E6%85%8B%E5%A4%A7%E5%B0%8F/%E5%90%84%E5%9E%8B%E6%85%8B%E5%A4%A7%E5%B0%8F/Program.cs#L26)

### #72　常見數學除法題目用法　·　net10.0

按十進位逐位取餘數，再測能否整除原數。只適合沒有零位數的題目輸入，無特殊業務規則。

- [常見數學除法題目用法/Program.cs:32](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B8%B8%E8%A6%8B%E6%95%B8%E5%AD%B8%E9%99%A4%E6%B3%95%E9%A1%8C%E7%9B%AE%E7%94%A8%E6%B3%95/%E5%B8%B8%E8%A6%8B%E6%95%B8%E5%AD%B8%E9%99%A4%E6%B3%95%E9%A1%8C%E7%9B%AE%E7%94%A8%E6%B3%95/Program.cs#L32)
- [常見數學除法題目用法/Program.cs:40](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B8%B8%E8%A6%8B%E6%95%B8%E5%AD%B8%E9%99%A4%E6%B3%95%E9%A1%8C%E7%9B%AE%E7%94%A8%E6%B3%95/%E5%B8%B8%E8%A6%8B%E6%95%B8%E5%AD%B8%E9%99%A4%E6%B3%95%E9%A1%8C%E7%9B%AE%E7%94%A8%E6%B3%95/Program.cs#L40)

### #73　平行處理-Parallel練習　·　net10.0

Parallel.For 逐索引算平方，與 #66 使用的 ForEach 有別，但索引獨立寫入原則相同，可用一行重建。

- [平行處理-Parallel練習/Program.cs:15](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-Parallel%E7%B7%B4%E7%BF%92/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-Parallel%E7%B7%B4%E7%BF%92/Program.cs#L15)

### #74　平行處理-Task練習　·　net10.0

與 #67 相同的雙 Task、WaitAll 和取結果流程，主要差異為加總算式，沒有另一種排程策略。

- [平行處理-Task練習/Program.cs:15](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-Task%E7%B7%B4%E7%BF%92/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-Task%E7%B7%B4%E7%BF%92/Program.cs#L15)
- [平行處理-Task練習/Program.cs:36](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-Task%E7%B7%B4%E7%BF%92/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-Task%E7%B7%B4%E7%BF%92/Program.cs#L36)

### #75　平行處理-async 和 await練習　·　net10.0

兩個工作各讓出三次後回報次數。#70 已包含 Yield、WhenAll 和較完整的結果核對。

- [平行處理-async 和 await練習/Program.cs:19](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/Program.cs#L19)
- [平行處理-async 和 await練習/Program.cs:40](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86-async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/Program.cs#L40)

### #79　插入排序　·　net10.0

標準插入排序、搬移元素後放回鍵值。附檔也是通用教學，未見特殊排序需求。

- [插入排序/Program.cs:62](/Users/qiuzili/WorkMemo/Work_Memo/%E6%8F%92%E5%85%A5%E6%8E%92%E5%BA%8F/%E6%8F%92%E5%85%A5%E6%8E%92%E5%BA%8F/Program.cs#L62)

### #89　輸入整數排序　·　net10.0

固定讀取十五個整數再 Array.Sort。沒有輸入驗證或特殊排序需求。

- [輸入整數排序/Program.cs:17](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BC%B8%E5%85%A5%E6%95%B4%E6%95%B8%E6%8E%92%E5%BA%8F/%E8%BC%B8%E5%85%A5%E6%95%B4%E6%95%B8%E6%8E%92%E5%BA%8F/Program.cs#L17)
- [輸入整數排序/Program.cs:26](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BC%B8%E5%85%A5%E6%95%B4%E6%95%B8%E6%8E%92%E5%BA%8F/%E8%BC%B8%E5%85%A5%E6%95%B4%E6%95%B8%E6%8E%92%E5%BA%8F/Program.cs#L26)

### #90　輸出執行結果　·　無 csproj

Java 子類別呼叫 super(2) 後印出自己的訊息。單純建構順序題，未帶工作情境。

- [顯示執行結果1.MD:9](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BC%B8%E5%87%BA%E5%9F%B7%E8%A1%8C%E7%B5%90%E6%9E%9C/%E9%A1%AF%E7%A4%BA%E5%9F%B7%E8%A1%8C%E7%B5%90%E6%9E%9C1.MD#L9)
- [顯示執行結果1.MD:14](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BC%B8%E5%87%BA%E5%9F%B7%E8%A1%8C%E7%B5%90%E6%9E%9C/%E9%A1%AF%E7%A4%BA%E5%9F%B7%E8%A1%8C%E7%B5%90%E6%9E%9C1.MD#L14)

### #91　輸出符號　·　net10.0

四行輸出單雙引號的逸出練習，沒有格式協定或檔案輸出限制。

- [輸出符號/Program.cs:14](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BC%B8%E5%87%BA%E7%AC%A6%E8%99%9F/%E8%BC%B8%E5%87%BA%E7%AC%A6%E8%99%9F/Program.cs#L14)

### #95　陣列計算最大_最小_平均值　·　net10.0

LINQ 與手算最大、最小、平均的基礎比較，手算另做兩位捨入。未見專屬精度規範或特殊計算流程。

- [陣列計算最大_最小_平均值/Program.cs:32](/Users/qiuzili/WorkMemo/Work_Memo/%E9%99%A3%E5%88%97%E8%A8%88%E7%AE%97%E6%9C%80%E5%A4%A7_%E6%9C%80%E5%B0%8F_%E5%B9%B3%E5%9D%87%E5%80%BC/%E9%99%A3%E5%88%97%E8%A8%88%E7%AE%97%E6%9C%80%E5%A4%A7_%E6%9C%80%E5%B0%8F_%E5%B9%B3%E5%9D%87%E5%80%BC/Program.cs#L32)
- [陣列計算最大_最小_平均值/Program.cs:47](/Users/qiuzili/WorkMemo/Work_Memo/%E9%99%A3%E5%88%97%E8%A8%88%E7%AE%97%E6%9C%80%E5%A4%A7_%E6%9C%80%E5%B0%8F_%E5%B9%B3%E5%9D%87%E5%80%BC/%E9%99%A3%E5%88%97%E8%A8%88%E7%AE%97%E6%9C%80%E5%A4%A7_%E6%9C%80%E5%B0%8F_%E5%B9%B3%E5%9D%87%E5%80%BC/Program.cs#L47)

## 先萃取再刪除

### #2　AES加密範例　·　Web Forms · 無專案檔

記下舊 Web Forms 頁面、按鈕對應的方法及外部系統是否仍須互通。先確認使用方，摘錄排除金鑰及原始資料，未確認前保留。

- [TestEncrypt.aspx.cs:4](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/AES%E5%8A%A0%E5%AF%86%E7%AF%84%E4%BE%8B/TestEncrypt.aspx.cs#L4)
- [TestEncrypt.aspx.cs:122](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/AES%E5%8A%A0%E5%AF%86%E7%AF%84%E4%BE%8B/TestEncrypt.aspx.cs#L122)

### #3　ASP.NET匯出excel跨行合併　·　無 csproj

五行文字已包含關鍵的 mso-data-placement 設定。併入匯出筆記，留下 HTML 匯出到 Excel 時的同格換行需求、片段和來源網址。

- [ASP.NET匯出excel跨行合併.txt:5](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/ASP.NET%E5%8C%AF%E5%87%BAexcel%E8%B7%A8%E8%A1%8C%E5%90%88%E4%BD%B5/ASP.NET%E5%8C%AF%E5%87%BAexcel%E8%B7%A8%E8%A1%8C%E5%90%88%E4%BD%B5.txt#L5)

### #6　Backtracking 回溯法　·　net10.0

把 Combination Sum 併入 #5。記下遞迴傳 i 允許重用、從 start 消除排列重複、加入答案前複製路徑。與固定選 k 個不同。

- [Backtracking 回溯法/Program.cs:116](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Backtracking%20%E5%9B%9E%E6%BA%AF%E6%B3%95/Backtracking%20%E5%9B%9E%E6%BA%AF%E6%B3%95/Program.cs#L116)
- [Backtracking 回溯法/Program.cs:142](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Backtracking%20%E5%9B%9E%E6%BA%AF%E6%B3%95/Backtracking%20%E5%9B%9E%E6%BA%AF%E6%B3%95/Program.cs#L142)

### #8　C# OOP 多型　·　net10.0

併入 #60。保留同一車種的 override 與 new、以父型別和子型別呼叫時的差別，這是其他車輛範例容易漏掉的重點。

- [C# OOP 多型/Program.cs:56](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L56)
- [C# OOP 多型/Program.cs:85](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L85)
- [C# OOP 多型/Program.cs:128](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L128)
- [C# OOP 多型/Program.cs:137](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L137)

### #12　DG互傳在觸發按鈕　·　.NET Framework 4.5

記錄跨表單傳 Grid、按鈕欄判斷、量測文字及自繪底線。特別保留手調高度 +6、欄索引 6 的假設，與 #33 分列。

- [DG互傳在觸發按鈕/Form1.cs:59](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form1.cs#L59)
- [DG互傳在觸發按鈕/Form3.cs:113](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form3.cs#L113)
- [DG互傳在觸發按鈕/Form3.cs:131](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/DG%E4%BA%92%E5%82%B3%E5%9C%A8%E8%A7%B8%E7%99%BC%E6%8C%89%E9%88%95/Form3.cs#L131)

### #16　Dictionary存陣列資料輸出　·　net10.0

將排序後字串當異位詞分組鍵，並將輸出正規化後比對。保留空字串與重複詞如何歸組，省下獨立主控台。

- [Dictionary存陣列資料輸出/Program.cs:50](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Dictionary%E5%AD%98%E9%99%A3%E5%88%97%E8%B3%87%E6%96%99%E8%BC%B8%E5%87%BA/Dictionary%E5%AD%98%E9%99%A3%E5%88%97%E8%B3%87%E6%96%99%E8%BC%B8%E5%87%BA/Program.cs#L50)
- [Dictionary存陣列資料輸出/Program.cs:87](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Dictionary%E5%AD%98%E9%99%A3%E5%88%97%E8%B3%87%E6%96%99%E8%BC%B8%E5%87%BA/Dictionary%E5%AD%98%E9%99%A3%E5%88%97%E8%B3%87%E6%96%99%E8%BC%B8%E5%87%BA/Program.cs#L87)

### #18　FlowLayoutPanelDemo　·　net6.0-windows

記下 TopDown、WrapContents、自動捲動與每五個 CheckBox 呼叫 SetFlowBreak 的搭配，附動態掛接事件的時機。

- [FlowLayoutPanelDemo/Form1.cs:15](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/FlowLayoutPanelDemo/FlowLayoutPanelDemo/Form1.cs#L15)
- [FlowLayoutPanelDemo/Form1.cs:39](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/FlowLayoutPanelDemo/FlowLayoutPanelDemo/Form1.cs#L39)

### #20　Grid題目類型解法　·　net10.0

摘錄島嶼題的四向 DFS、就地修改格子和測試前複製網格的理由。可與 #55、#98 組成矩陣題索引。

- [Grid題目類型解法/Program.cs:63](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Program.cs#L63)
- [Grid題目類型解法/Program.cs:116](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Program.cs#L116)
- [Grid題目類型解法/Program.cs:147](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Program.cs#L147)

### #22　Json_reader　·　net10.0

以匿名結構記下頂層 status、data 陣列和每筆 keyword、rules、sid 的型別。連續 Replace 會改變欄位內容，保留為踩坑案例，勿照搬原始樣本。

- [Json_reader/Program.cs:16](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Json_reader/Json_reader/Program.cs#L16)
- [Json_reader/Program.cs:30](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Json_reader/Json_reader/Program.cs#L30)
- [Json_reader/Program.cs:43](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Json_reader/Json_reader/Program.cs#L43)

### #25　Maximum even sum　·　net10.0

保留選 K 個數湊最大偶數和的奇偶分組、奇數 K 先取偶數、成對比較規則。註明餘數等於 1 的判斷不涵蓋負奇數。

- [Maximum even sum/Program.cs:14](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Maximum%20even%20sum/Maximum%20even%20sum/Program.cs#L14)
- [Maximum even sum/Program.cs:74](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Maximum%20even%20sum/Maximum%20even%20sum/Program.cs#L74)

### #31　Tuple方法介紹　·　net10.0

保留整數轉羅馬數字的有序 tuple 對照表、減法記號及貪心取值順序，作為表格驅動的短例。

- [Tuple方法介紹/Program.cs:110](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Tuple%E6%96%B9%E6%B3%95%E4%BB%8B%E7%B4%B9/Tuple%E6%96%B9%E6%B3%95%E4%BB%8B%E7%B4%B9/Program.cs#L110)

### #33　WinFormsApp1-測試dg按鈕　·　net8.0-windows

摘錄對話框回填次序，理由優先、其次資料、最後 no-data。記下另建 Form1 寫靜態欄位可能殘留前次結果，以及 30 字提示。

- [WinFormsApp1-測試dg按鈕/Form1.cs:17](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form1.cs#L17)
- [WinFormsApp1-測試dg按鈕/Form1.cs:113](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form1.cs#L113)
- [WinFormsApp1-測試dg按鈕/Form2.cs:84](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/WinFormsApp1-%E6%B8%AC%E8%A9%A6dg%E6%8C%89%E9%88%95/Form2.cs#L84)

### #36　___隨手筆記　·　無 csproj

兩篇多工比較可合併為選用時機短表。把第 39 與 46 題的差別併入 #5，註明避免不同順序重複的關鍵是起始索引。

- [回溯法.md:29](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/___%E9%9A%A8%E6%89%8B%E7%AD%86%E8%A8%98/%E5%9B%9E%E6%BA%AF%E6%B3%95.md#L29)
- [C# 多工處理與平行處理的差異2.md:42](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/___%E9%9A%A8%E6%89%8B%E7%AD%86%E8%A8%98/C%23%20%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86%E8%88%87%E5%B9%B3%E8%A1%8C%E8%99%95%E7%90%86%E7%9A%84%E5%B7%AE%E7%95%B02.md#L42)

### #38　catch使用差異　·　無 csproj

原檔已是 Markdown。若仍維護舊系統，併入相容性筆記，保留 ThreadAbortException 的再拋出情境和舊框架背景。

- [c# catch.MD:10](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/catch%E4%BD%BF%E7%94%A8%E5%B7%AE%E7%95%B0/c%23%20catch.MD#L10)
- [c# catch.MD:16](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/catch%E4%BD%BF%E7%94%A8%E5%B7%AE%E7%95%B0/c%23%20catch.MD#L16)

### #44　list內含二維陣列輸出範例　·　net10.0

摘下第 k 小分數的配對範圍、用交叉乘積比較與 k 減一。註明乘積範圍和列舉全部配對的成本。

- [list內含二維陣列輸出範例/Program.cs:67](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/Program.cs#L67)

### #45　list排序　·　net10.0

併入 #4 的比較器案例。保留出現次數升冪、同頻時數值降冪及重複項不移除的規則。

- [list排序/Program.cs:74](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/list%E6%8E%92%E5%BA%8F/list%E6%8E%92%E5%BA%8F/Program.cs#L74)

### #57　優化遞迴方式　·　net10.0

保留爬樓梯的遞迴式、兩個初始值與滾動更新順序，附 #17 的整數範圍提醒。兩種方法用短片段即可對照。

- [優化遞迴方式/Program.cs:32](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%84%AA%E5%8C%96%E9%81%9E%E8%BF%B4%E6%96%B9%E5%BC%8F/%E5%84%AA%E5%8C%96%E9%81%9E%E8%BF%B4%E6%96%B9%E5%BC%8F/Program.cs#L32)
- [優化遞迴方式/Program.cs:50](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%84%AA%E5%8C%96%E9%81%9E%E8%BF%B4%E6%96%B9%E5%BC%8F/%E5%84%AA%E5%8C%96%E9%81%9E%E8%BF%B4%E6%96%B9%E5%BC%8F/Program.cs#L50)

### #58　前綴和 Prefix Sum　·　net10.0

併入 #47。保留固定長度最大平均的首窗、後續相減與寫回原陣列的副作用，並與 #82 的滑動更新對照。

- [前綴和 Prefix Sum/Program.cs:44](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%89%8D%E7%B6%B4%E5%92%8C%20Prefix%20Sum/%E5%89%8D%E7%B6%B4%E5%92%8C%20Prefix%20Sum/Program.cs#L44)
- [前綴和 Prefix Sum/Program.cs:68](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%89%8D%E7%B6%B4%E5%92%8C%20Prefix%20Sum/%E5%89%8D%E7%B6%B4%E5%92%8C%20Prefix%20Sum/Program.cs#L68)

### #66　多工處理-使用 Parallel 類練習　·　net10.0

併入並行處理筆記。留下 ForEach 由值換算唯一寫入位置的前提，對照 #73 的直接索引。

- [多工處理-使用 Parallel 類練習/Program.cs:15](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Parallel%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Parallel%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L15)

### #67　多工處理-使用 Task 類練習　·　net10.0

留下 Task.Run、WaitAll、按原陣列順序取結果的範例，與 #70 的非同步等待對照。#74 的計算公式可省。

- [多工處理-使用 Task 類練習/Program.cs:15](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Task%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Task%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L15)
- [多工處理-使用 Task 類練習/Program.cs:37](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Task%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Task%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L37)

### #68　多工處理-使用 Thread 類練習　·　net10.0

保留 Start 後才逐一 Join、每條執行緒寫不同結果槽的順序，與 #69 的完成通知比較。

- [多工處理-使用 Thread 類練習/Program.cs:15](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L15)
- [多工處理-使用 Thread 類練習/Program.cs:43](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L43)

### #76　拓扑排序　·　net10.0

把課程先修關係併入 #77。保留邊從先修指向後修、三狀態偵測環、只需布林答案的差別。

- [拓扑排序/Program.cs:142](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/Program.cs#L142)
- [拓扑排序/Program.cs:160](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/Program.cs#L160)
- [拓扑排序/Program.cs:183](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/Program.cs#L183)

### #80　替換空格　·　net10.0

留下逐字組裝與預算長度後逆向填入 %20 的差別、連續空格案例。題目描述已有比較，可直接整理該段。

- [替換空格/Program.cs:87](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9B%BF%E6%8F%9B%E7%A9%BA%E6%A0%BC/%E6%9B%BF%E6%8F%9B%E7%A9%BA%E6%A0%BC/Program.cs#L87)
- [替換空格/Program.cs:134](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9B%BF%E6%8F%9B%E7%A9%BA%E6%A0%BC/%E6%9B%BF%E6%8F%9B%E7%A9%BA%E6%A0%BC/Program.cs#L134)

### #81　最上層陳述式必須在命名空間和型別宣告之前　·　net10.0

保留編譯錯誤、頂層入口與型別宣告的正確位置，以及鏈結串列加法如何分離入口。沿用 Memo 並附進位例。

- [Console/ConsoleApp1/Program.cs:1](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Console/ConsoleApp1/Program.cs#L1)
- [Console/ConsoleApp1/Program.cs:69](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Console/ConsoleApp1/Program.cs#L69)
- [Memo.MD:3](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Memo.MD#L3)

### #83　白箱應對　·　無 csproj

原檔已是 Markdown。併入工作排查筆記，保留報告分類、搜尋關鍵字和 HTML／URL 編碼的使用位置。沒有完整修復紀錄，不作驗收結論。

- [白箱調整.MD:1](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E7%99%BD%E7%AE%B1%E6%87%89%E5%B0%8D/%E7%99%BD%E7%AE%B1%E8%AA%BF%E6%95%B4.MD#L1)
- [白箱調整.MD:16](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E7%99%BD%E7%AE%B1%E6%87%89%E5%B0%8D/%E7%99%BD%E7%AE%B1%E8%AA%BF%E6%95%B4.MD#L16)
- [白箱調整.MD:46](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E7%99%BD%E7%AE%B1%E6%87%89%E5%B0%8D/%E7%99%BD%E7%AE%B1%E8%AA%BF%E6%95%B4.MD#L46)

### #84　西元年轉民國年　·　net10.0

留下西元減 1911、月日補零及分隔字元。第 47 行檢查雙引號卻以單引號切割，應把此例列為待釐清的格式。

- [西元年轉民國年/Program.cs:30](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%A5%BF%E5%85%83%E5%B9%B4%E8%BD%89%E6%B0%91%E5%9C%8B%E5%B9%B4/%E8%A5%BF%E5%85%83%E5%B9%B4%E8%BD%89%E6%B0%91%E5%9C%8B%E5%B9%B4/Program.cs#L30)
- [西元年轉民國年/Program.cs:47](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%A5%BF%E5%85%83%E5%B9%B4%E8%BD%89%E6%B0%91%E5%9C%8B%E5%B9%B4/%E8%A5%BF%E5%85%83%E5%B9%B4%E8%BD%89%E6%B0%91%E5%9C%8B%E5%B9%B4/Program.cs#L47)
- [西元年轉民國年/Program.cs:66](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%A5%BF%E5%85%83%E5%B9%B4%E8%BD%89%E6%B0%91%E5%9C%8B%E5%B9%B4/%E8%A5%BF%E5%85%83%E5%B9%B4%E8%BD%89%E6%B0%91%E5%9C%8B%E5%B9%B4/Program.cs#L66)

### #85　計數排序　·　net10.0

保留累積位置與反向放置以維持穩定的原因。附文有最小值偏移，實作直接拿數值當索引，摘清楚非空與非負限制。

- [計數排序/Program.cs:44](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%A8%88%E6%95%B8%E6%8E%92%E5%BA%8F/%E8%A8%88%E6%95%B8%E6%8E%92%E5%BA%8F/Program.cs#L44)
- [計數排序/Program.cs:84](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%A8%88%E6%95%B8%E6%8E%92%E5%BA%8F/%E8%A8%88%E6%95%B8%E6%8E%92%E5%BA%8F/Program.cs#L84)
- [count sort.txt:12](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%A8%88%E6%95%B8%E6%8E%92%E5%BA%8F/count%20sort.txt#L12)

### #87　資料隱碼中間三位　·　net10.0

將一般長度、11 字元保留前五後三、超過 13 另算及遮蔽長度不足的退路整理成規則表。長字串不一定只遮三位。

- [資料隱碼中間三位/Program.cs:26](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%B3%87%E6%96%99%E9%9A%B1%E7%A2%BC%E4%B8%AD%E9%96%93%E4%B8%89%E4%BD%8D/%E8%B3%87%E6%96%99%E9%9A%B1%E7%A2%BC%E4%B8%AD%E9%96%93%E4%B8%89%E4%BD%8D/Program.cs#L26)
- [資料隱碼中間三位/Program.cs:30](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%B3%87%E6%96%99%E9%9A%B1%E7%A2%BC%E4%B8%AD%E9%96%93%E4%B8%89%E4%BD%8D/%E8%B3%87%E6%96%99%E9%9A%B1%E7%A2%BC%E4%B8%AD%E9%96%93%E4%B8%89%E4%BD%8D/Program.cs#L30)
- [資料隱碼中間三位/Program.cs:78](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%B3%87%E6%96%99%E9%9A%B1%E7%A2%BC%E4%B8%AD%E9%96%93%E4%B8%89%E4%BD%8D/%E8%B3%87%E6%96%99%E9%9A%B1%E7%A2%BC%E4%B8%AD%E9%96%93%E4%B8%89%E4%BD%8D/Program.cs#L78)

### #88　身分證隱碼　·　net10.0

併入 #87 的規則表。保留前四、遮三、取第八至十碼。短於十碼原樣輸出，超長則截斷，兩者都要註記為待確認行為。

- [身分證隱碼/Program.cs:26](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E8%BA%AB%E5%88%86%E8%AD%89%E9%9A%B1%E7%A2%BC/%E8%BA%AB%E5%88%86%E8%AD%89%E9%9A%B1%E7%A2%BC/Program.cs#L26)

### #96　隱碼-保留前六個字　·　net10.0

併入 #87 的規則表。地址超過六字保留前六，其餘等長補星，短地址原樣輸出。只留虛構範例。

- [隱碼-保留前六個字/Program.cs:23](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E9%9A%B1%E7%A2%BC-%E4%BF%9D%E7%95%99%E5%89%8D%E5%85%AD%E5%80%8B%E5%AD%97/%E9%9A%B1%E7%A2%BC-%E4%BF%9D%E7%95%99%E5%89%8D%E5%85%AD%E5%80%8B%E5%AD%97/Program.cs#L23)
- [隱碼-保留前六個字/Program.cs:33](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E9%9A%B1%E7%A2%BC-%E4%BF%9D%E7%95%99%E5%89%8D%E5%85%AD%E5%80%8B%E5%AD%97/%E9%9A%B1%E7%A2%BC-%E4%BF%9D%E7%95%99%E5%89%8D%E5%85%AD%E5%80%8B%E5%AD%97/Program.cs#L33)

## 保留完整專案

### #4　Array_Sort進階用法　·　net10.0

FindScore 將數值與原索引綁定，同值依索引決勝，再標記原位置的鄰居。保留排序與標記互相影響的案例。

- [Array_Sort進階用法/Program.cs:65](/Users/qiuzili/WorkMemo/Work_Memo/Array_Sort%E9%80%B2%E9%9A%8E%E7%94%A8%E6%B3%95/Array_Sort%E9%80%B2%E9%9A%8E%E7%94%A8%E6%B3%95/Program.cs#L65)

### #5　BackTrack　·　net10.0

同一介面可切換六種回溯題，從組合到數獨都有狀態還原示範。適合作為 #6、#36 的整合位置。

- [BackTrack/Problems/Combinations.cs:41](/Users/qiuzili/WorkMemo/Work_Memo/BackTrack/BackTrack/Problems/Combinations.cs#L41)
- [BackTrack/Problems/SudokuSolver.cs:67](/Users/qiuzili/WorkMemo/Work_Memo/BackTrack/BackTrack/Problems/SudokuSolver.cs#L67)

### #7　BitwiseSubsequence　·　net10.0

嚴格遞增子序列、累積 OR、空序列的 0 和結果去重同時存在，另附逐步解說。保留題目定義與測例。

- [BitwiseSubsequence/Program.cs:98](/Users/qiuzili/WorkMemo/Work_Memo/BitwiseSubsequence/BitwiseSubsequence/Program.cs#L98)
- [BitwiseSubsequence/Program.cs:130](/Users/qiuzili/WorkMemo/Work_Memo/BitwiseSubsequence/BitwiseSubsequence/Program.cs#L130)

### #13　Dic.FirstorDefault用法　·　net10.0

同一組輸入比較兩種字典查找與 XOR。保留配對前提和回傳 0 的歧義，作為 #35 的替代。

- [Dic.FirstorDefault用法/Program.cs:77](/Users/qiuzili/WorkMemo/Work_Memo/Dic.FirstorDefault%E7%94%A8%E6%B3%95/Dic.FirstorDefault%E7%94%A8%E6%B3%95/Program.cs#L77)
- [Dic.FirstorDefault用法/Program.cs:116](/Users/qiuzili/WorkMemo/Work_Memo/Dic.FirstorDefault%E7%94%A8%E6%B3%95/Dic.FirstorDefault%E7%94%A8%E6%B3%95/Program.cs#L116)
- [Dic.FirstorDefault用法/Program.cs:161](/Users/qiuzili/WorkMemo/Work_Memo/Dic.FirstorDefault%E7%94%A8%E6%B3%95/Dic.FirstorDefault%E7%94%A8%E6%B3%95/Program.cs#L161)

### #14　Dic.TryAdd方法示範　·　net10.0

用固定長度視窗維護總和與頻率，移除零次數鍵後才能用鍵數判斷全異。補足 #82 未涵蓋的限制。

- [Dic.TryAdd方法示範/Program.cs:73](/Users/qiuzili/WorkMemo/Work_Memo/Dic.TryAdd%E6%96%B9%E6%B3%95%E7%A4%BA%E7%AF%84/Dic.TryAdd%E6%96%B9%E6%B3%95%E7%A4%BA%E7%AF%84/Program.cs#L73)
- [Dic.TryAdd方法示範/Program.cs:129](/Users/qiuzili/WorkMemo/Work_Memo/Dic.TryAdd%E6%96%B9%E6%B3%95%E7%A4%BA%E7%AF%84/Dic.TryAdd%E6%96%B9%E6%B3%95%E7%A4%BA%E7%AF%84/Program.cs#L129)

### #15　DictionaryEquals用法　·　net10.0

Word Pattern 同時檢查字元到詞、詞到字元，能示範單向對應漏判。另有 .github 下的dotnet-xunit 與 code-review 工具可供沿用。

- [DictionaryEquals用法/Program.cs:76](/Users/qiuzili/WorkMemo/Work_Memo/DictionaryEquals%E7%94%A8%E6%B3%95/DictionaryEquals%E7%94%A8%E6%B3%95/Program.cs#L76)

### #19　Floyd-Warshall算法　·　net10.0

有向圖的不可達位置以 INF 呈現，有矩陣複製和結果比對。保留案例，沿用時須注意程式直接相加兩段距離的限制。

- [Floyd-Warshall算法/Program.cs:37](/Users/qiuzili/WorkMemo/Work_Memo/Floyd-Warshall%E7%AE%97%E6%B3%95/Floyd-Warshall%E7%AE%97%E6%B3%95/Program.cs#L37)
- [Floyd-Warshall算法/Program.cs:134](/Users/qiuzili/WorkMemo/Work_Memo/Floyd-Warshall%E7%AE%97%E6%B3%95/Floyd-Warshall%E7%AE%97%E6%B3%95/Program.cs#L134)

### #27　PriorityQueue介紹　·　net10.0

元素與優先權刻意不同，逐步記錄 Count、Peek、Dequeue。較長的 README 與可核對的出隊順序適合一起保存。

- [PriorityQueue介紹/Program.cs:59](/Users/qiuzili/WorkMemo/Work_Memo/PriorityQueue%E4%BB%8B%E7%B4%B9/PriorityQueue%E4%BB%8B%E7%B4%B9/Program.cs#L59)
- [PriorityQueue介紹/Program.cs:76](/Users/qiuzili/WorkMemo/Work_Memo/PriorityQueue%E4%BB%8B%E7%B4%B9/PriorityQueue%E4%BB%8B%E7%B4%B9/Program.cs#L76)

### #28　SQL知識　·　無 csproj

五份 SQL 涵蓋鎖定追查、保存預存程序排版、欄位說明和隱碼。保留實際用過的查詢與註解。含變更資料或終止連線片段，別整批執行。

- [查出誰卡住 SPID.sql:1](/Users/qiuzili/WorkMemo/Work_Memo/SQL%E7%9F%A5%E8%AD%98/%E6%9F%A5%E5%87%BA%E8%AA%B0%E5%8D%A1%E4%BD%8F%20SPID.sql#L1)
- [如何使用 sql 語法 查看  StoredProcedure 內容.sql:68](/Users/qiuzili/WorkMemo/Work_Memo/SQL%E7%9F%A5%E8%AD%98/%E5%A6%82%E4%BD%95%E4%BD%BF%E7%94%A8%20sql%20%E8%AA%9E%E6%B3%95%20%E6%9F%A5%E7%9C%8B%20%20StoredProcedure%20%E5%85%A7%E5%AE%B9.sql#L68)
- [SQL Server-SQL抓出table 欄位、大小、說明.sql:5](/Users/qiuzili/WorkMemo/Work_Memo/SQL%E7%9F%A5%E8%AD%98/SQL%20Server-SQL%E6%8A%93%E5%87%BAtable%20%E6%AC%84%E4%BD%8D%E3%80%81%E5%A4%A7%E5%B0%8F%E3%80%81%E8%AA%AA%E6%98%8E.sql#L5)

### #30　TestOdsReader_P1　·　.NET Framework 4.5.2

表單內的匯入規則與獨立讀寫類別並存。略過範例工作表、重複列欄索引、第三行起的必填檢查彼此相關，僅摘欄位表容易漏掉行為。保留本地 DotNetZip 引用。

- [TestOdsReader_P1/Form2.cs:202](/Users/qiuzili/WorkMemo/Work_Memo/TestOdsReader_P1/TestOdsReader_P1/Form2.cs#L202)
- [TestOdsReader_P1/Form2.cs:415](/Users/qiuzili/WorkMemo/Work_Memo/TestOdsReader_P1/TestOdsReader_P1/Form2.cs#L415)
- [TestOdsReader_P1/OdsReaderWriter.cs:443](/Users/qiuzili/WorkMemo/Work_Memo/TestOdsReader_P1/TestOdsReader_P1/OdsReaderWriter.cs#L443)

### #39　c語言指標　·　無 csproj

七個運算式連續改變同一個指標及字元，前一步狀態決定下一步答案。已是短筆記，保留逐步推演成本低。

- [c語言指標.MD:3](/Users/qiuzili/WorkMemo/Work_Memo/c%E8%AA%9E%E8%A8%80%E6%8C%87%E6%A8%99/c%E8%AA%9E%E8%A8%80%E6%8C%87%E6%A8%99.MD#L3)
- [c語言指標.MD:8](/Users/qiuzili/WorkMemo/Work_Memo/c%E8%AA%9E%E8%A8%80%E6%8C%87%E6%A8%99/c%E8%AA%9E%E8%A8%80%E6%8C%87%E6%A8%99.MD#L8)

### #40　linklist_Palindrome　·　net10.0

雙向串列從兩端比較，另有解說圖。保留作為 #41、#42 對照，特別標記偶數長度回文會交錯越過，單靠兩端不相等的條件可能走到空節點。

- [linklist_Palindrome/Program.cs:54](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome/linklist_Palindrome/Program.cs#L54)
- [linklist_Palindrome/Program.cs:66](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome/linklist_Palindrome/Program.cs#L66)

### #41　linklist_Palindrome_cycle　·　net10.0

循環串列先定位環入口，再控制只走一圈並用堆疊比較。保留附圖與停下來的條件，不能由一般回文範例替代。

- [linklist_Palindrome_cycle/Program.cs:67](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome_cycle/linklist_Palindrome_cycle/Program.cs#L67)
- [linklist_Palindrome_cycle/Program.cs:96](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome_cycle/linklist_Palindrome_cycle/Program.cs#L96)

### #42　linklist_Palindrome_single　·　net10.0

單向串列以快慢指標拆半、跨過奇數中點、反轉後比較並接回。附示意圖，可與 #40、#41 一起研讀。

- [linklist_Palindrome_single/Program.cs:35](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome_single/linklist_Palindrome_single/Program.cs#L35)
- [linklist_Palindrome_single/Program.cs:81](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome_single/linklist_Palindrome_single/Program.cs#L81)
- [linklist_Palindrome_single/Program.cs:92](/Users/qiuzili/WorkMemo/Work_Memo/linklist_Palindrome_single/linklist_Palindrome_single/Program.cs#L92)

### #47　prefixSum　·　net11.0

以 long 建前綴表，逐區間與直接加總比對，含負數和大數。保留這套驗證方法及完整教學。目標為 net11.0。

- [prefixSum/Program.cs:81](/Users/qiuzili/WorkMemo/Work_Memo/prefixSum/prefixSum/Program.cs#L81)
- [prefixSum/Program.cs:114](/Users/qiuzili/WorkMemo/Work_Memo/prefixSum/prefixSum/Program.cs#L114)
- [prefixSum/Program.cs:130](/Users/qiuzili/WorkMemo/Work_Memo/prefixSum/prefixSum/Program.cs#L130)

### #49　webview2_test　·　net7.0-windows

保留預覽與直接列印兩條流程、列印邊界設定、預設印表機還原和條碼虛擬目錄。ShowBarcode 呼叫目前註解掉，實機效果待驗。

- [webview2_test/Form1.cs:46](/Users/qiuzili/WorkMemo/Work_Memo/webview2_test/webview2_test/Form1.cs#L46)
- [webview2_test/Form1.cs:83](/Users/qiuzili/WorkMemo/Work_Memo/webview2_test/webview2_test/Form1.cs#L83)
- [webview2_test/Form1.cs:125](/Users/qiuzili/WorkMemo/Work_Memo/webview2_test/webview2_test/Form1.cs#L125)

### #52　二元樹輸出　·　net10.0

同一棵樹示範三種走訪與反轉，收集結果可做比較。保存共同樹形和預期順序比單獨摘方法有用。

- [二元樹輸出/Program.cs:101](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%85%83%E6%A8%B9%E8%BC%B8%E5%87%BA/%E4%BA%8C%E5%85%83%E6%A8%B9%E8%BC%B8%E5%87%BA/Program.cs#L101)
- [二元樹輸出/Program.cs:159](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%85%83%E6%A8%B9%E8%BC%B8%E5%87%BA/%E4%BA%8C%E5%85%83%E6%A8%B9%E8%BC%B8%E5%87%BA/Program.cs#L159)
- [二元樹輸出/Program.cs:234](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%85%83%E6%A8%B9%E8%BC%B8%E5%87%BA/%E4%BA%8C%E5%85%83%E6%A8%B9%E8%BC%B8%E5%87%BA/Program.cs#L234)

### #54　二分法查找標準題　·　net10.0

標準閉區間搜尋，左右界以 middle 加減一收縮。作為 #53 和 #55 的基準，保留命中及找不到的測例。

- [二分法查找標準題/Program.cs:88](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%88%86%E6%B3%95%E6%9F%A5%E6%89%BE%E6%A8%99%E6%BA%96%E9%A1%8C/%E4%BA%8C%E5%88%86%E6%B3%95%E6%9F%A5%E6%89%BE%E6%A8%99%E6%BA%96%E9%A1%8C/Program.cs#L88)
- [二分法查找標準題/Program.cs:98](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E5%88%86%E6%B3%95%E6%9F%A5%E6%89%BE%E6%A8%99%E6%BA%96%E9%A1%8C/%E4%BA%8C%E5%88%86%E6%B3%95%E6%9F%A5%E6%89%BE%E6%A8%99%E6%BA%96%E9%A1%8C/Program.cs#L98)

### #55　二維陣列中的查找　·　net10.0

暴力、逐列二分、右上角消去法共用矩陣案例。兩份說明與三種方法可相互查證。

- [二維陣列中的查找/Program.cs:119](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E4%B8%AD%E7%9A%84%E6%9F%A5%E6%89%BE/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E4%B8%AD%E7%9A%84%E6%9F%A5%E6%89%BE/Program.cs#L119)
- [二維陣列中的查找/Program.cs:150](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E4%B8%AD%E7%9A%84%E6%9F%A5%E6%89%BE/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E4%B8%AD%E7%9A%84%E6%9F%A5%E6%89%BE/Program.cs#L150)
- [二維陣列中的查找/Program.cs:220](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E4%B8%AD%E7%9A%84%E6%9F%A5%E6%89%BE/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E4%B8%AD%E7%9A%84%E6%9F%A5%E6%89%BE/Program.cs#L220)

### #56　二維陣列輸出　·　net10.0

任意起點向外螺旋，即使走到矩陣外仍須繼續，只記錄界內座標。與 #98 的由外向內讀值不同。

- [二維陣列輸出/Program.cs:85](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA/Program.cs#L85)
- [二維陣列輸出/Program.cs:106](/Users/qiuzili/WorkMemo/Work_Memo/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA/%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA/Program.cs#L106)

### #60　動態規劃測試　·　net10.0

實際是 OOP 綜合示範，包含帳戶、車輛、付款與圖形，另附規格書和結果檢查。可取代多個入門小專案。

- [動態規劃測試/Program.cs:56](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8B%95%E6%85%8B%E8%A6%8F%E5%8A%83%E6%B8%AC%E8%A9%A6/%E5%8B%95%E6%85%8B%E8%A6%8F%E5%8A%83%E6%B8%AC%E8%A9%A6/Program.cs#L56)
- [動態規劃測試/Program.cs:105](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8B%95%E6%85%8B%E8%A6%8F%E5%8A%83%E6%B8%AC%E8%A9%A6/%E5%8B%95%E6%85%8B%E8%A6%8F%E5%8A%83%E6%B8%AC%E8%A9%A6/Program.cs#L105)
- [動態規劃測試/spec.md:1](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8B%95%E6%85%8B%E8%A6%8F%E5%8A%83%E6%B8%AC%E8%A9%A6/%E5%8B%95%E6%85%8B%E8%A6%8F%E5%8A%83%E6%B8%AC%E8%A9%A6/spec.md#L1)

### #61　參考傳回ref用法　·　net10.0

同一範例比較一般傳值、回傳、out、ref 及 ref return，能直接觀察是否改到原始陣列元素。

- [參考傳回ref用法/Program.cs:68](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8F%83%E8%80%83%E5%82%B3%E5%9B%9Eref%E7%94%A8%E6%B3%95/%E5%8F%83%E8%80%83%E5%82%B3%E5%9B%9Eref%E7%94%A8%E6%B3%95/Program.cs#L68)
- [參考傳回ref用法/Program.cs:114](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8F%83%E8%80%83%E5%82%B3%E5%9B%9Eref%E7%94%A8%E6%B3%95/%E5%8F%83%E8%80%83%E5%82%B3%E5%9B%9Eref%E7%94%A8%E6%B3%95/Program.cs#L114)
- [參考傳回ref用法/Program.cs:129](/Users/qiuzili/WorkMemo/Work_Memo/%E5%8F%83%E8%80%83%E5%82%B3%E5%9B%9Eref%E7%94%A8%E6%B3%95/%E5%8F%83%E8%80%83%E5%82%B3%E5%9B%9Eref%E7%94%A8%E6%B3%95/Program.cs#L129)

### #63　呼叫其他class　·　net10.0

實際是 Trie，分開處理完整單字與前綴查詢，共用 SearchPrefix。保留測例以免日後混淆兩個契約。

- [呼叫其他class/Program.cs:59](/Users/qiuzili/WorkMemo/Work_Memo/%E5%91%BC%E5%8F%AB%E5%85%B6%E4%BB%96class/%E5%91%BC%E5%8F%AB%E5%85%B6%E4%BB%96class/Program.cs#L59)
- [呼叫其他class/Program.cs:108](/Users/qiuzili/WorkMemo/Work_Memo/%E5%91%BC%E5%8F%AB%E5%85%B6%E4%BB%96class/%E5%91%BC%E5%8F%AB%E5%85%B6%E4%BB%96class/Program.cs#L108)
- [呼叫其他class/Program.cs:136](/Users/qiuzili/WorkMemo/Work_Memo/%E5%91%BC%E5%8F%AB%E5%85%B6%E4%BB%96class/%E5%91%BC%E5%8F%AB%E5%85%B6%E4%BB%96class/Program.cs#L136)

### #64　單調棧　·　無 csproj

已是 Markdown。以同一組柱高逐步追蹤左右較小元素與相等高度出棧規則，值得保留完整推演。

- [單調棧.MD:9](/Users/qiuzili/WorkMemo/Work_Memo/%E5%96%AE%E8%AA%BF%E6%A3%A7/%E5%96%AE%E8%AA%BF%E6%A3%A7.MD#L9)
- [單調棧.MD:54](/Users/qiuzili/WorkMemo/Work_Memo/%E5%96%AE%E8%AA%BF%E6%A3%A7/%E5%96%AE%E8%AA%BF%E6%A3%A7.MD#L54)
- [單調棧.MD:120](/Users/qiuzili/WorkMemo/Work_Memo/%E5%96%AE%E8%AA%BF%E6%A3%A7/%E5%96%AE%E8%AA%BF%E6%A3%A7.MD#L120)

### #65　回文切割　·　net10.0

目標是取得長度至少 k 的不重疊回文最大數。保留略過末字與接續前綴最佳值的兩種轉移，無法由 #92 替代。

- [回文切割/Program.cs:136](/Users/qiuzili/WorkMemo/Work_Memo/%E5%9B%9E%E6%96%87%E5%88%87%E5%89%B2/%E5%9B%9E%E6%96%87%E5%88%87%E5%89%B2/Program.cs#L136)
- [回文切割/Program.cs:173](/Users/qiuzili/WorkMemo/Work_Memo/%E5%9B%9E%E6%96%87%E5%88%87%E5%89%B2/%E5%9B%9E%E6%96%87%E5%88%87%E5%89%B2/Program.cs#L173)

### #69　多工處理-使用 ThreadPool練習　·　net10.0

將工作代號、結果陣列、CountdownEvent 一起傳入，在 finally 發出 Signal。可展示避免等待端漏收通知的完整流程。

- [多工處理-使用 ThreadPool練習/Program.cs:46](/Users/qiuzili/WorkMemo/Work_Memo/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20ThreadPool%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20ThreadPool%E7%B7%B4%E7%BF%92/Program.cs#L46)
- [多工處理-使用 ThreadPool練習/Program.cs:64](/Users/qiuzili/WorkMemo/Work_Memo/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20ThreadPool%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20ThreadPool%E7%B7%B4%E7%BF%92/Program.cs#L64)
- [多工處理-使用 ThreadPool練習/Program.cs:77](/Users/qiuzili/WorkMemo/Work_Memo/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20ThreadPool%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20ThreadPool%E7%B7%B4%E7%BF%92/Program.cs#L77)

### #70　多工處理-使用 async 和 await練習　·　net10.0

WhenAll 彙總多筆結果，有空工作、負值與固定順序檢查。文件已明示 Yield 的示範限制，適合取代 #75。

- [多工處理-使用 async 和 await練習/Program.cs:49](/Users/qiuzili/WorkMemo/Work_Memo/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/Program.cs#L49)
- [多工處理-使用 async 和 await練習/Program.cs:55](/Users/qiuzili/WorkMemo/Work_Memo/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/Program.cs#L55)
- [多工處理-使用 async 和 await練習/Program.cs:77](/Users/qiuzili/WorkMemo/Work_Memo/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20async%20%E5%92%8C%20await%E7%B7%B4%E7%BF%92/Program.cs#L77)

### #71　差分陣列　·　net10.0

零陣列轉換有三套方法、共用測資、複製輸入與獨立 Memo。保留區間覆蓋次數與需求量的對照。

- [差分陣列/Program.cs:126](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B7%AE%E5%88%86%E9%99%A3%E5%88%97/%E5%B7%AE%E5%88%86%E9%99%A3%E5%88%97/Program.cs#L126)
- [差分陣列/Program.cs:184](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B7%AE%E5%88%86%E9%99%A3%E5%88%97/%E5%B7%AE%E5%88%86%E9%99%A3%E5%88%97/Program.cs#L184)
- [差分陣列/Program.cs:249](/Users/qiuzili/WorkMemo/Work_Memo/%E5%B7%AE%E5%88%86%E9%99%A3%E5%88%97/%E5%B7%AE%E5%88%86%E9%99%A3%E5%88%97/Program.cs#L249)

### #77　拓樸排序_DFS　·　net10.0

遞迴路徑與已造訪狀態分開，還會檢查結果是否滿足每條邊。與 #78 搭配可比較兩種判環方式。

- [拓樸排序_DFS/Program.cs:68](/Users/qiuzili/WorkMemo/Work_Memo/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_DFS/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_DFS/Program.cs#L68)
- [拓樸排序_DFS/Program.cs:135](/Users/qiuzili/WorkMemo/Work_Memo/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_DFS/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_DFS/Program.cs#L135)
- [拓樸排序_DFS/Program.cs:172](/Users/qiuzili/WorkMemo/Work_Memo/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_DFS/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_DFS/Program.cs#L172)

### #78　拓樸排序_Kahn's Algorithm　·　net10.0

從零入度佇列逐步移除邊，以處理數判斷環。保留可接受多個正確順序的驗證器，與 DFS 並讀。

- [拓樸排序_Kahn's Algorithm/Program.cs:81](/Users/qiuzili/WorkMemo/Work_Memo/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_Kahn%27s%20Algorithm/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_Kahn%27s%20Algorithm/Program.cs#L81)
- [拓樸排序_Kahn's Algorithm/Program.cs:149](/Users/qiuzili/WorkMemo/Work_Memo/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_Kahn%27s%20Algorithm/%E6%8B%93%E6%A8%B8%E6%8E%92%E5%BA%8F_Kahn%27s%20Algorithm/Program.cs#L149)

### #82　滑動視窗　·　net10.0 + net9.0

固定窗總和與最長不重複字串另有 xUnit 測試。測試目標 net9.0 引用 net10.0 主程式，需先處理目標差異，勿把兩者拆掉。

- [SlidingWindow/Program.cs:12](/Users/qiuzili/WorkMemo/Work_Memo/%E6%BB%91%E5%8B%95%E8%A6%96%E7%AA%97/SlidingWindow/Program.cs#L12)
- [SlidingWindow/Program.cs:41](/Users/qiuzili/WorkMemo/Work_Memo/%E6%BB%91%E5%8B%95%E8%A6%96%E7%AA%97/SlidingWindow/Program.cs#L41)
- [SlidingWindow.Tests/UnitTest1.cs:22](/Users/qiuzili/WorkMemo/Work_Memo/%E6%BB%91%E5%8B%95%E8%A6%96%E7%AA%97/SlidingWindow.Tests/UnitTest1.cs#L22)
- [SlidingWindow.Tests/SlidingWindow.Tests.csproj:22](/Users/qiuzili/WorkMemo/Work_Memo/%E6%BB%91%E5%8B%95%E8%A6%96%E7%AA%97/SlidingWindow.Tests/SlidingWindow.Tests.csproj#L22)
- [SlidingWindow/SlidingWindow.csproj:5](/Users/qiuzili/WorkMemo/Work_Memo/%E6%BB%91%E5%8B%95%E8%A6%96%E7%AA%97/SlidingWindow/SlidingWindow.csproj#L5)

### #86　計算兩數總和且不使用加減法　·　net10.0

XOR 與進位逐輪更新，再用補數將減法化為加法。保留兩個方法與正負輸入的結果比較。

- [計算兩數總和且不使用加減法/Program.cs:67](/Users/qiuzili/WorkMemo/Work_Memo/%E8%A8%88%E7%AE%97%E5%85%A9%E6%95%B8%E7%B8%BD%E5%92%8C%E4%B8%94%E4%B8%8D%E4%BD%BF%E7%94%A8%E5%8A%A0%E6%B8%9B%E6%B3%95/%E8%A8%88%E7%AE%97%E5%85%A9%E6%95%B8%E7%B8%BD%E5%92%8C%E4%B8%94%E4%B8%8D%E4%BD%BF%E7%94%A8%E5%8A%A0%E6%B8%9B%E6%B3%95/Program.cs#L67)
- [計算兩數總和且不使用加減法/Program.cs:116](/Users/qiuzili/WorkMemo/Work_Memo/%E8%A8%88%E7%AE%97%E5%85%A9%E6%95%B8%E7%B8%BD%E5%92%8C%E4%B8%94%E4%B8%8D%E4%BD%BF%E7%94%A8%E5%8A%A0%E6%B8%9B%E6%B3%95/%E8%A8%88%E7%AE%97%E5%85%A9%E6%95%B8%E7%B8%BD%E5%92%8C%E4%B8%94%E4%B8%8D%E4%BD%BF%E7%94%A8%E5%8A%A0%E6%B8%9B%E6%B3%95/Program.cs#L116)

### #92　迴文範例1　·　net10.0

字串反轉、數字反轉一半、雙指標共用整數回文案例。保留負數、尾零和奇數位的比較。

- [迴文範例1/Program.cs:106](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BF%B4%E6%96%87%E7%AF%84%E4%BE%8B1/%E8%BF%B4%E6%96%87%E7%AF%84%E4%BE%8B1/Program.cs#L106)
- [迴文範例1/Program.cs:162](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BF%B4%E6%96%87%E7%AF%84%E4%BE%8B1/%E8%BF%B4%E6%96%87%E7%AF%84%E4%BE%8B1/Program.cs#L162)
- [迴文範例1/Program.cs:202](/Users/qiuzili/WorkMemo/Work_Memo/%E8%BF%B4%E6%96%87%E7%AF%84%E4%BE%8B1/%E8%BF%B4%E6%96%87%E7%AF%84%E4%BE%8B1/Program.cs#L202)

### #93　進階排序string_CompareOrdinal　·　net10.0

真正主題是帳戶合併。以電郵建立關聯，DFS 串起間接相連帳戶，再去重排序。單看名稱容易漏掉整套圖搜尋。

- [進階排序string_CompareOrdinal/Program.cs:117](/Users/qiuzili/WorkMemo/Work_Memo/%E9%80%B2%E9%9A%8E%E6%8E%92%E5%BA%8Fstring_CompareOrdinal/%E9%80%B2%E9%9A%8E%E6%8E%92%E5%BA%8Fstring_CompareOrdinal/Program.cs#L117)
- [進階排序string_CompareOrdinal/Program.cs:167](/Users/qiuzili/WorkMemo/Work_Memo/%E9%80%B2%E9%9A%8E%E6%8E%92%E5%BA%8Fstring_CompareOrdinal/%E9%80%B2%E9%9A%8E%E6%8E%92%E5%BA%8Fstring_CompareOrdinal/Program.cs#L167)
- [進階排序string_CompareOrdinal/Program.cs:192](/Users/qiuzili/WorkMemo/Work_Memo/%E9%80%B2%E9%9A%8E%E6%8E%92%E5%BA%8Fstring_CompareOrdinal/%E9%80%B2%E9%9A%8E%E6%8E%92%E5%BA%8Fstring_CompareOrdinal/Program.cs#L192)

### #94　陣列中重複的數字　·　net10.0

集合與原地交換兩法並列，後者先檢查索引值域再改動輸入。保留無重複、無效值及副作用的說明。

- [陣列中重複的數字/Program.cs:16](/Users/qiuzili/WorkMemo/Work_Memo/%E9%99%A3%E5%88%97%E4%B8%AD%E9%87%8D%E8%A4%87%E7%9A%84%E6%95%B8%E5%AD%97/%E9%99%A3%E5%88%97%E4%B8%AD%E9%87%8D%E8%A4%87%E7%9A%84%E6%95%B8%E5%AD%97/Program.cs#L16)
- [陣列中重複的數字/Program.cs:57](/Users/qiuzili/WorkMemo/Work_Memo/%E9%99%A3%E5%88%97%E4%B8%AD%E9%87%8D%E8%A4%87%E7%9A%84%E6%95%B8%E5%AD%97/%E9%99%A3%E5%88%97%E4%B8%AD%E9%87%8D%E8%A4%87%E7%9A%84%E6%95%B8%E5%AD%97/Program.cs#L57)
- [陣列中重複的數字/Program.cs:68](/Users/qiuzili/WorkMemo/Work_Memo/%E9%99%A3%E5%88%97%E4%B8%AD%E9%87%8D%E8%A4%87%E7%9A%84%E6%95%B8%E5%AD%97/%E9%99%A3%E5%88%97%E4%B8%AD%E9%87%8D%E8%A4%87%E7%9A%84%E6%95%B8%E5%AD%97/Program.cs#L68)

### #97　雙向廣度優先搜尋　·　net10.0

每輪擴展較小的一端，同步交換佇列和已訪集合。保留連通、斷開與相同端點等案例。

- [雙向廣度優先搜尋/Program.cs:137](/Users/qiuzili/WorkMemo/Work_Memo/%E9%9B%99%E5%90%91%E5%BB%A3%E5%BA%A6%E5%84%AA%E5%85%88%E6%90%9C%E5%B0%8B/%E9%9B%99%E5%90%91%E5%BB%A3%E5%BA%A6%E5%84%AA%E5%85%88%E6%90%9C%E5%B0%8B/Program.cs#L137)
- [雙向廣度優先搜尋/Program.cs:171](/Users/qiuzili/WorkMemo/Work_Memo/%E9%9B%99%E5%90%91%E5%BB%A3%E5%BA%A6%E5%84%AA%E5%85%88%E6%90%9C%E5%B0%8B/%E9%9B%99%E5%90%91%E5%BB%A3%E5%BA%A6%E5%84%AA%E5%85%88%E6%90%9C%E5%B0%8B/Program.cs#L171)
- [雙向廣度優先搜尋/Program.cs:189](/Users/qiuzili/WorkMemo/Work_Memo/%E9%9B%99%E5%90%91%E5%BB%A3%E5%BA%A6%E5%84%AA%E5%85%88%E6%90%9C%E5%B0%8B/%E9%9B%99%E5%90%91%E5%BB%A3%E5%BA%A6%E5%84%AA%E5%85%88%E6%90%9C%E5%B0%8B/Program.cs#L189)

### #98　順時針_螺旋_輸出矩陣內容　·　net10.0

由外往內讀矩陣，用 int.MaxValue 寫回當已訪標記。保留輸入會被改寫與標記不可撞值的前提，和 #56 對照。

- [順時針_螺旋_輸出矩陣內容/Program.cs:86](/Users/qiuzili/WorkMemo/Work_Memo/%E9%A0%86%E6%99%82%E9%87%9D_%E8%9E%BA%E6%97%8B_%E8%BC%B8%E5%87%BA%E7%9F%A9%E9%99%A3%E5%85%A7%E5%AE%B9/%E9%A0%86%E6%99%82%E9%87%9D_%E8%9E%BA%E6%97%8B_%E8%BC%B8%E5%87%BA%E7%9F%A9%E9%99%A3%E5%85%A7%E5%AE%B9/Program.cs#L86)
- [順時針_螺旋_輸出矩陣內容/Program.cs:107](/Users/qiuzili/WorkMemo/Work_Memo/%E9%A0%86%E6%99%82%E9%87%9D_%E8%9E%BA%E6%97%8B_%E8%BC%B8%E5%87%BA%E7%9F%A9%E9%99%A3%E5%85%A7%E5%AE%B9/%E9%A0%86%E6%99%82%E9%87%9D_%E8%9E%BA%E6%97%8B_%E8%BC%B8%E5%87%BA%E7%9F%A9%E9%99%A3%E5%85%A7%E5%AE%B9/Program.cs#L107)
