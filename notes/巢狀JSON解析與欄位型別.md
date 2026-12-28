# 讀取巢狀 JSON 時如何保住欄位型別

[回到索引](README.md) · 原評估 #22 · `Json_reader`

原始回應有兩層 `status`。外層說明整批是否成功，內層是單筆狀態。只印最外層的值，無法得知哪一筆有問題。範例使用 C# 11 以上的原始字串，需引用 Newtonsoft.Json 套件。以下是按原始欄位型別重建的虛構資料。

```json
{"status":"成功","data":[{"sid":1,"keyword":"A B","rules":[],"status":"示例"}]}
```

## 三個會悄悄漏資料的地方

1. 外層 `status` 是字串，原碼另外用 `as JArray` 讀它會得到 null。尾端的 `!` 只抑制編譯警告。
2. `keyword` 是字串。逐字移除空格會將 `A B` 和 `AB` 合併成同一個值。
3. `rules` 是陣列。移除方括號、引號和空白後，元素界線和內容無法可靠還原。

## 建議保留資料結構到顯示前

```csharp
using Newtonsoft.Json.Linq;

string json = """{"status":"成功","data":[{"sid":1,"keyword":"A B","rules":[],"status":"示例"}]}""";
var root = JObject.Parse(json);
if ((string?)root["status"] != "成功") return;
if (root["data"] is not JArray rows)
    throw new FormatException("成功回應缺少 data 陣列");
foreach (var token in rows)
{
    if (token is not JObject row || row["rules"] is not JArray rules)
        throw new FormatException("資料列或 rules 型別錯誤");
    int? sid = (int?)row["sid"];
    string? keyword = (string?)row["keyword"];
    string? itemStatus = (string?)row["status"];
    Console.WriteLine($"{sid} / {keyword} / {rules.Count} / {itemStatus}");
}
```

這段沿用 Newtonsoft.Json.Linq。`rules: []` 表示收到空集合，缺欄位則代表契約可能改變。測試時還要單獨覆蓋整批失敗和單筆失敗，避免把它們都顯示成「查無資料」。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L19](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Json_reader/Json_reader/Program.cs#L19) · [Program.cs L31](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Json_reader/Json_reader/Program.cs#L31) · [Program.cs L43](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/Json_reader/Json_reader/Program.cs#L43)
