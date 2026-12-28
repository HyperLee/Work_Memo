# 先修課程如何用三種狀態判斷循環

[回到索引](README.md) · 原評估 #76 · `拓扑排序`

題目的 `[1,0]` 指「要修 1，先修 0」，程式把邊放成 `0 → 1`。單純判環時即使全部邊反向，是否有環的答案也相同，所以只測布林回傳不能證明建圖方向正確。

## 重遇同一門課有兩種可能

以下用深度優先搜尋（DFS）判斷能否修完所有課。課程編號為 0 到 n−1，範例把狀態放在每次呼叫內。

| 狀態 | 代表意義 | DFS 要做的事 |
|---|---|---|
| 0 | 從未處理 | 設為 1，逐一走後續課程 |
| 1 | 仍在目前遞迴路徑 | 回到祖先，判定有環 |
| 2 | 所有後續課程都已檢查 | 直接沿用成功結果 |

`0 → 1 → 3` 和 `0 → 2 → 3` 共用課程 3。第一條走完時 3 已是狀態 2，第二條可以安全通過。若再加 `3 → 0`，從第一條回到 0 時它還是狀態 1，便能確認循環。

```csharp
Console.WriteLine(CanFinish(2, new[] { (1, 0) }));         // True
Console.WriteLine(CanFinish(2, new[] { (1, 0), (0, 1) })); // False

static bool CanFinish(int n, (int course, int prerequisite)[] pairs)
{
    var graph = Enumerable.Range(0, n).Select(_ => new List<int>()).ToArray();
    foreach (var (course, prerequisite) in pairs) graph[prerequisite].Add(course);
    var states = new int[n];
    for (int i = 0; i < n; ++i)
        if (!DFS(i)) return false;
    return true;

    bool DFS(int curr)
    {
        if (states[curr] == 1) return false;
        if (states[curr] == 2) return true;
        states[curr] = 1;
        foreach (int next in graph[curr])
            if (!DFS(next)) return false;
        states[curr] = 2;
        return true;
    }
}
```

每個連通部分都要掃到，否則可能漏掉與第 0 門課無關的循環。時間為 O(V+E)。原案例的單向先修、雙向互依、無先修皆通過。原方法使用靜態陣列，若改為並行處理多份課表，應讓每次呼叫各自持有狀態。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L40](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/Program.cs#L40) · [Program.cs L142](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/Program.cs#L142) · [Program.cs L183](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/%E6%8B%93%E6%89%91%E6%8E%92%E5%BA%8F/Program.cs#L183)
