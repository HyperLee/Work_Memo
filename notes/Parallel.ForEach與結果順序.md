# Parallel.ForEach 的結果為何總是依序排列

[回到索引](README.md) · 原評估 #66 · `多工處理-使用 Parallel 類練習`

這段範例的結果每次都是 `2,4,6,8,10`。穩定的是輸出位置，工作排程仍可不同。

```csharp
int[] output = new int[5];
Parallel.ForEach(Enumerable.Range(1, output.Length),
    value => output[value - 1] = value * 2);
```

假設 4 最先完成，當時陣列可能是 `[0,0,0,8,0]`。其他工作各填自己的格子，平行迴圈回來後才讀取整個陣列。原始副本的結果檢查通過。

## 真正的前提是每個位置只有一個寫入者

`Range(1, 5)` 產生互異且連續的值，剛好可以拿 `value - 1` 當索引。若改成 `[2,2,9]`，兩個 2 會撞到同一格，9 還會超出界線。要保留重複值與輸入順序，可改按位置分工。

```csharp
int[] input = { 2, 2, 9 };
int[] result = new int[input.Length];
Parallel.For(0, input.Length, i => result[i] = input[i] * 2);
// 結果為 4,4,18
```

避免多個工作直接對同一個一般 List 呼叫 Add。若每項只乘二，平行排程本身就有成本，是否值得須用實際資料量比較。另見 [如何選擇工作模型](多工與平行處理的選擇及回溯法比較.md)。

## 原始紀錄

[Program.cs L15](../多工處理-使用%20Parallel%20類練習/多工處理-使用%20Parallel%20類練習/Program.cs#L15) · [Program.cs L18](../多工處理-使用%20Parallel%20類練習/多工處理-使用%20Parallel%20類練習/Program.cs#L18)
