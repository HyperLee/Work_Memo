# Task.WaitAll 和依輸入順序收集結果

[回到索引](README.md) · 原評估 #67 · `多工處理-使用 Task 類練習`

原程式先建立兩個 `Task<int>`，再等兩個都結束。第 i 個工作算 `i×1 + i×2 + i×3`，因此結果為 6、12。先完成哪一個不會改變結果陣列中兩個工作的順序。

## 同一批工作，兩種等待方法

```csharp
Task<int>[] tasks = { Task.Run(() => DoWork(1)), Task.Run(() => DoWork(2)) };
Task.WaitAll(tasks);
int[] values = tasks.Select(t => t.Result).ToArray();
```

原入口同步等待，成功通過後才讀 `Result`。若有工作失敗，`WaitAll` 會擲出 `AggregateException`，後面的結果輸出不會照常執行。

在可使用 `await` 的方法裡，可將最後兩行改成下式，讓等待期間不占住呼叫端執行緒。

```csharp
int[] values = await Task.WhenAll(tasks);
```

## 排查為何看起來依序執行

先確認是否每建立一個工作就立刻等待，導致第二個根本還沒啟動。再檢查記錄的是完成時間，還是像本例按 tasks 陣列依序讀出的結果。副本輸出的 `6,12` 只能證明計算與排列正確。

若工作原本就提供非同步 I/O API，可直接取得那些 Task。與 [直接管理 Thread](Thread.Start與Join的執行順序.md) 相比，Task 已提供回傳值、完成及失敗狀態。

## 原始紀錄

[Program.cs L15](../多工處理-使用%20Task%20類練習/多工處理-使用%20Task%20類練習/Program.cs#L15) · [Program.cs L37](../多工處理-使用%20Task%20類練習/多工處理-使用%20Task%20類練習/Program.cs#L37)
