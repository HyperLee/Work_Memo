# Thread.Start 和 Join 應該放在哪裡

[回到索引](README.md) · 原評估 #68 · `多工處理-使用 Thread 類練習`

兩個工作分別計算 `Σ(taskId + i)`，其中 i 從 1 到 3。第一個得到 `2+3+4=9`，第二個得到 `3+4+5=12`。兩條執行緒各自把結果寫到 `results[taskId - 1]`。

```csharp
static void DoWork(int id, int[] results)
{
    results[id - 1] = (id + 1) + (id + 2) + (id + 3);
}

var results = new int[2];
var first = new Thread(() => DoWork(1, results));
var second = new Thread(() => DoWork(2, results));
first.Start();
second.Start();
first.Join();
second.Join();
// 兩者都已結束，現在才讀 results。
Console.WriteLine(string.Join(",", results)); // 9,12
```

| 排法 | 後果 |
|---|---|
| Start 甲、Join 甲、Start 乙、Join 乙 | 乙一定等甲結束才開始 |
| Start 甲、Start 乙、Join 甲、Join 乙 | 兩個工作有機會重疊，讀結果前兩者都已結束 |
| 只 Join 甲 | 讀取乙的格子時可能仍是初值 |

原副本的 `9,12` 檢查通過。`Join` 讓呼叫端等待，並不替同一格的多個寫入者協調更新，也不會自動回傳工作結果。若需要回傳值或集中處理錯誤，可參照 [Task](Task.WaitAll與Task.WhenAll的等待及回傳順序.md)。若想停止工作，先設計 [合作式取消](ThreadAbortException與合作式取消.md)，再決定如何等候結束。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L15](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L15) · [Program.cs L43](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/%E5%A4%9A%E5%B7%A5%E8%99%95%E7%90%86-%E4%BD%BF%E7%94%A8%20Thread%20%E9%A1%9E%E7%B7%B4%E7%BF%92/Program.cs#L43)
