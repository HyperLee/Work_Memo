# 頂層陳述式擺錯位置與鏈結串列進位

[回到索引](README.md) · 原評估 #81 · `最上層陳述式必須在命名空間和型別宣告之前`

遇到「最上層陳述式必須在命名空間和型別宣告之前」時，先找檔案中直接執行的那一行。若先貼上題目的 `ListNode` 類別、再貼測試呼叫，就會讓頂層程式碼落在型別後面。

## 保持入口短小

```csharp
using System;

Environment.ExitCode = TopLevelEntry.Run();

internal static class TopLevelEntry
{
    internal static int Run() => 0; // 原專案在這裡執行案例並回報結果
}
```

`using` 放最前面，再放頂層呼叫，型別放下方或獨立檔案。編譯器產生隱含入口。若改用明確的 `Main`，就把執行敘述收進方法。原 Memo 的「main 維持在最上方」指的是頂層呼叫的相對位置。

## 把入口問題和演算法問題分開驗證

本例用反向串列表示數字，個位數在頭。`2 → 4 → 3` 代表 342，與 `5 → 6 → 4` 相加會得到 807。

| 位數 | 本輪總和 | 寫入 | 帶到下一輪 |
|---|---:|---:|---:|
| 個 | 2 + 5 | 7 | 0 |
| 十 | 4 + 6 | 0 | 1 |
| 百 | 3 + 4 + 1 | 8 | 0 |

原法從虛擬頭節點開始接結果，以 `left != null || right != null` 處理長度不同的兩列。離開迴圈後再補 carry，否則 `5 + 5` 會只剩 `0`。原專案入口核對四例，包括連續進位，副本均通過。上方的精簡入口只示範宣告順序。

手算或重寫時，可將空節點當成 0。每輪令 `sum = 左側數字 + 右側數字 + carry`，接到尾端的節點值為 `sum % 10`，更新 `carry = sum / 10`（整數除法），再將尚未走完的指標各往前移一格。

## 歷史來源（GitHub · `b025bd8`）

[Memo.MD L3](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Memo.MD#L3) · [Program.cs L1](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Console/ConsoleApp1/Program.cs#L1) · [Program.cs L69](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Console/ConsoleApp1/Program.cs#L69) · [Program.cs L98](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/%E6%9C%80%E4%B8%8A%E5%B1%A4%E9%99%B3%E8%BF%B0%E5%BC%8F%E5%BF%85%E9%A0%88%E5%9C%A8%E5%91%BD%E5%90%8D%E7%A9%BA%E9%96%93%E5%92%8C%E5%9E%8B%E5%88%A5%E5%AE%A3%E5%91%8A%E4%B9%8B%E5%89%8D/Console/ConsoleApp1/Program.cs#L98)
