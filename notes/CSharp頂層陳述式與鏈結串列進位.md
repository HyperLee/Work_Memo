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

原法從虛擬頭節點開始接結果，以 `left != null || right != null` 處理長度不同的兩列。離開迴圈後再補 carry，否則 `5 + 5` 會只剩 `0`。入口核對四例，包括連續進位，副本均通過。

## 原始紀錄

[Memo.MD L3](../最上層陳述式必須在命名空間和型別宣告之前/Memo.MD#L3) · [Program.cs L1](../最上層陳述式必須在命名空間和型別宣告之前/Console/ConsoleApp1/Program.cs#L1) · [Program.cs L69](../最上層陳述式必須在命名空間和型別宣告之前/Console/ConsoleApp1/Program.cs#L69) · [Program.cs L98](../最上層陳述式必須在命名空間和型別宣告之前/Console/ConsoleApp1/Program.cs#L98)
