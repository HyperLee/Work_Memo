# 舊程式捕捉 ThreadAbortException 後為何仍停止

[回到索引](README.md) · 原評估 #38 · `catch使用差異`

原筆記一處寫「捕獲後仍會再拋出」，另一處又說一般 catch 會妨礙中止。要釐清這兩句，先分辨執行環境，再看是否真的取消了中止要求。

## .NET Framework 的歷史行為

`ThreadAbortException` 繼承 `Exception`，兩種 catch 都可能接到。特定 catch 若與一般 catch 並列，放在一般 catch 前面。舊範例中執行緒呼叫自己的 `Abort()`，進入 catch 記錄訊息，在處理區塊結束後仍會自動重拋，清理用的 finally 仍會執行。舊版 `ResetAbort()` 會改變這個流程。

因此，**僅看見 catch 的紀錄無法證明執行緒恢復執行**。排查舊紀錄時，對照 catch、finally 與整段 try 後面的訊息是否出現。

## 在現代 .NET 改成由工作自己停下

.NET Core 與 .NET 5 以後，呼叫 `Thread.Abort()` 會擲出 `PlatformNotSupportedException`。若只是要取消處理，讓呼叫端發出訊號，工作在一筆資料的邊界檢查它。

```csharp
using var source = new CancellationTokenSource();
var cancellationToken = source.Token;
int[] rows = { 1, 2, 3 };
void Process(int row)
{
    Console.WriteLine(row);
    if (row == 1) source.Cancel(); // 模擬第一筆結束後收到取消要求
}

try
{
    foreach (var row in rows)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Process(row);
    }
}
catch (OperationCanceledException ex) when (ex.CancellationToken == cancellationToken)
{
    Console.WriteLine("已取消");
}
```

這個檢查無法中斷已進入的 `Process`。若單筆操作會等待很久，還需將權杖傳給支援取消的下層方法。測試時分別觀察開始前取消、兩筆之間取消、正常結束，並確認資源都有釋放。

參考 [Microsoft 對 Thread.Abort 的相容性說明](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/5.0/thread-abort-obsolete)。

## 歷史來源（GitHub · `b025bd8`）

[c# catch.MD L10](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/catch%E4%BD%BF%E7%94%A8%E5%B7%AE%E7%95%B0/c%23%20catch.MD#L10) · [c# catch.MD L27](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/catch%E4%BD%BF%E7%94%A8%E5%B7%AE%E7%95%B0/c%23%20catch.MD#L27) · [c# catch.MD L56](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/catch%E4%BD%BF%E7%94%A8%E5%B7%AE%E7%95%B0/c%23%20catch.MD#L56)
