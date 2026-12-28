# 選 K 個數湊最大偶數和時如何辨認無解

[回到索引](README.md) · 原評估 #25 · `Maximum even sum`

題目要求**剛好**選 K 個。要使總和為偶數，選到的奇數必須成對。先將偶數和奇數分別排序，每次從較大的一端取。

## 從原範例推導

`[4,2,6,7,8]` 選 3 個。偶數組由大到小是 `8,6,4,2`，奇數組只有 `7`。選取總數為奇數時，至少要有一個偶數，先拿最大的 8，再拿偶數對 6 和 4，副本輸出 18。

若兩邊都有一對能拿，比較兩對的和。每組都從大到小配對，後面的配對和不會更大，所以每次可拿目前較大的那對。排序成本 O(n log n)，分組占 O(n) 空間。

## 實測會停不下來的最小案例

`[1,2]` 選 2 個只有 3，沒有偶數解。兩個尾端索引都等於 0，進不了任何「至少有兩個」的分支，`K` 永遠是 2。以相同方法換入這組參數，執行超過一秒後由測試端停止。

## 完整修正版

無解回傳 -1，因為合法的偶數和不會等於 -1。兩邊都無法配對時立即返回，否則每輪選出一對，剩餘名額減二。

```csharp
Console.WriteLine(MaxEvenSum(new[] { 4, 2, 6, 7, 8 }, 3)); // 18
Console.WriteLine(MaxEvenSum(new[] { 1, 2 }, 2));          // -1

static long MaxEvenSum(int[] values, int k)
{
    if (k < 0 || k > values.Length) return -1;
    var even = values.Where(x => x % 2 == 0).OrderBy(x => x).ToArray();
    var odd = values.Where(x => x % 2 != 0).OrderBy(x => x).ToArray();
    int i = even.Length - 1, j = odd.Length - 1;
    long sum = 0;
    if (k % 2 != 0)
    {
        if (i < 0) return -1;
        sum += even[i--];
        k--;
    }
    while (k > 0)
    {
        if (i < 1 && j < 1) return -1;
        long a = i >= 1 ? (long)even[i] + even[i - 1] : long.MinValue;
        long b = j >= 1 ? (long)odd[j] + odd[j - 1] : long.MinValue;
        if (a >= b) { sum += a; i -= 2; }
        else        { sum += b; j -= 2; }
        k -= 2;
    }
    return sum;
}
```

若允許負數，判奇數要用 `value % 2 != 0`，因為 `-3 % 2` 為 -1。配對與累加改用 long，並驗證 `0 <= K <= arr.Length`。補測 `[1,3]` 選 2 得 4、`[1,3]` 選 1 無解，以及 K 為 0 時的空集合。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L38](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Maximum%20even%20sum/Maximum%20even%20sum/Program.cs#L38) · [Program.cs L64](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Maximum%20even%20sum/Maximum%20even%20sum/Program.cs#L64) · [Program.cs L133](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Maximum%20even%20sum/Maximum%20even%20sum/Program.cs#L133)
