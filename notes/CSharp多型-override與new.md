# 用同一輛 Honda 看懂 override 與 new

[回到索引](README.md) · 原評估 #8 · `C# OOP 多型`

當 `Car c = new Honda()` 時，`c.GetType()` 雖然是 Honda，呼叫哪一個方法仍要看基底成員是否允許覆寫。

| 呼叫 | 會用到的實作 | 速度結果 |
|---|---|---:|
| 從 100 開始，`c.Accelerate(250)` | Honda 覆寫的加速，上限 230 | 230 |
| 接著 `c.Turbo()` | Car 的非虛擬空方法 | 230 |
| 若再呼叫 `((Honda)c).Turbo()` | Honda 隱藏基底名稱的版本，加 30 | 260 |

前兩步是執行原入口得到的結果。第三步按程式推演，轉型後仍指向同一物件。原檔上半段的雙車互動在區塊註解內。

## 判斷方法

```csharp
Car c = new Honda();
c.Speed = 100;
c.Accelerate(250);      // virtual + override，依物件型別選實作
c.Turbo();              // 依變數宣告型別選到 Car.Turbo
((Honda)c).Turbo();     // 改用 Honda 型別存取
Console.WriteLine(c.Speed); // 260

class Car
{
    public int Speed { get; set; }
    public virtual void Accelerate(int delta) => Speed = Math.Min(200, Speed + delta);
    public void Turbo() { }
}

class Honda : Car
{
    public override void Accelerate(int delta) => Speed = Math.Min(230, Speed + delta);
    public new void Turbo() => Speed += 30;
}
```

若規格要求所有車都能透過 `Car` 介面啟用各自的加速功能，基底方法須允許覆寫，衍生類別再 `override`。若 230 是整台車不可超過的上限，只在 Accelerate 裡限制速度還不夠，Turbo 與公開 setter 同樣能改變速度。

## 歷史來源（GitHub · `b025bd8`）

[Program.cs L56](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L56) · [Program.cs L85](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L85) · [Program.cs L108](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L108) · [Program.cs L128](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L128) · [Program.cs L137](https://github.com/HyperLee/Work_Memo/blob/b025bd872d641ab29baaa2b56899671f02c0260e/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/C%23%20OOP%20%E5%A4%9A%E5%9E%8B/Program.cs#L137)
