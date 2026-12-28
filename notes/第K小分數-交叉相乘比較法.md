# 第 k 小分數如何排序而不做整數除法

[回到索引](README.md) · 原評估 #44 · `list內含二維陣列輸出範例`

對嚴格遞增的正整數陣列，只列舉 `i < j` 的配對，便能保證分子比分母小。`[1,2,3,5]` 會得到六個候選。

```text
排名    1    2    3    4    5    6
分數   1/5  1/3  2/5  1/2  3/5  2/3
```

若用 int 相除，六個值都會變成零。因分母皆正，比較 `a/b` 和 `c/d` 可以直接比較 `a×d` 和 `c×b`。例如 `2/5` 對 `1/2`，4 小於 5，所以前者排前面。

## 比較器與排名的兩個細節

```csharp
Console.WriteLine(string.Join("/", KthFraction(new[] { 1, 2, 3, 5 }, 3))); // 2/5
static int[] KthFraction(int[] arr, int k)
{
    var list = new List<int[]>();
    for (int i = 0; i < arr.Length; ++i)
        for (int j = i + 1; j < arr.Length; ++j)
            list.Add(new[] { arr[i], arr[j] });
    if (k < 1 || k > list.Count) throw new ArgumentOutOfRangeException(nameof(k));
    // 建議在相乘前提升為 long，避免先以 int 計算後才轉型
    list.Sort((x, y) =>
        ((long)x[0] * y[1]).CompareTo((long)y[0] * x[1]));
    return list[k - 1];
}
```

原碼用交叉乘積相減，若放大輸入範圍需留意溢位。第 17 行的測試標籤寫「第二小」，實際傳入 `k = 4`，預期 `1/2` 與第四名吻合。三個測試都通過，仍應按參數解讀標籤。

若 n 個數產生 `m = n(n−1)/2` 對，排序要 O(m log m) 時間及 O(m) 配對空間。當 k 很小而 n 很大，可改用優先佇列逐步取最小項，省去建立全部候選。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L15](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/Program.cs#L15) · [Program.cs L67](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/Program.cs#L67) · [Program.cs L82](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/list%E5%85%A7%E5%90%AB%E4%BA%8C%E7%B6%AD%E9%99%A3%E5%88%97%E8%BC%B8%E5%87%BA%E7%AF%84%E4%BE%8B/Program.cs#L82)
