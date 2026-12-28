# 島嶼數量與測試資料為何越跑越少

[回到索引](README.md) · 原評估 #20 · `Grid題目類型解法`

`NumIslands` 碰到尚未拜訪的陸地 `'1'` 時，會先把整塊連通區域改成 `'2'`，再把島嶼數加一。下一次拿同一份矩陣執行，已拜訪的格子就不再是陸地。

```text
原始      第一塊完成    全部完成
110       220          220
010       020          020
001       001          002
```

右下角只和中央斜接，四向搜尋不會走過去，所以答案是 2。必須先標記當前格再走左右上下，否則相鄰兩格可能一直互相呼叫。

## 比較兩個解法時要逐列複製

以下用深度優先搜尋（DFS）走完每座島，並改用當前列的長度檢查邊界。

```csharp
char[][] grid = { "110".ToCharArray(), "010".ToCharArray(), "001".ToCharArray() };
char[][] copy = grid.Select(row => row.ToArray()).ToArray();
int count = NumIslands(copy);
Console.WriteLine(count);            // 2
Console.WriteLine(NumIslands(copy)); // 0，同一份副本已被走訪
Console.WriteLine(NumIslands(grid)); // 2，原網格此前未改動

static int NumIslands(char[][] cells)
{
    void Visit(int r, int c)
    {
        if (r < 0 || r >= cells.Length || c < 0 || c >= cells[r].Length
            || cells[r][c] != '1') return;
        cells[r][c] = '2';
        Visit(r - 1, c);
        Visit(r + 1, c);
        Visit(r, c - 1);
        Visit(r, c + 1);
    }

    int islands = 0;
    for (int r = 0; r < cells.Length; r++)
        for (int c = 0; c < cells[r].Length; c++)
            if (cells[r][c] == '1')
            {
                Visit(r, c);
                islands++;
            }
    return islands;
}
```

只呼叫外層的 `grid.ToArray()` 仍共用每一列，第一個解法改值後第二個會讀到修改過的資料。

原碼外層使用 `grid[i].Length`，DFS 邊界卻用 `grid[0].Length`。矩形測資通過三例，預期依序為 1、2、0。若允許各列長度不一，應先確認列索引有效，再用目前列的長度檢查欄索引。長條狀大島還可能造成過深遞迴，可改用顯式堆疊或佇列。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L63](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Program.cs#L63) · [Program.cs L116](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Program.cs#L116) · [Program.cs L147](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Grid%E9%A1%8C%E7%9B%AE%E9%A1%9E%E5%9E%8B%E8%A7%A3%E6%B3%95/Program.cs#L147)
