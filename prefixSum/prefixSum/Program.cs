namespace prefixSum;

class Program
{
    private static void Main(string[] args)
    {
        int[] numbers = [3, -2, 0, 5, -1, 4];

        Console.WriteLine("前綴和入門：先累加建表，再用兩個前綴值相減。");
        Console.WriteLine("一、建立前綴和（README 第 2 節）");
        Console.WriteLine($"索引：[{string.Join(", ", Enumerable.Range(0, numbers.Length))}]");
        Console.WriteLine($"A   ：[{string.Join(", ", numbers)}]");
        Console.WriteLine("P[i] 表示前 i 個元素的總和，不包含 A[i]。");

        long[] prefixSums = BuildPrefixSum(numbers);
        Console.WriteLine("P[0] = 0，代表尚未取任何元素，因此 P 比 A 多一格。");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"P[{i + 1}] = P[{i}] + A[{i}] = {prefixSums[i]} + ({numbers[i]}) = {prefixSums[i + 1]}");
        }

        Console.WriteLine($"P   ：[{string.Join(", ", prefixSums)}]");
        Console.WriteLine("負數會讓累積值下降，零會讓累積值不變，所以前綴和不一定遞增。");
        Console.WriteLine();

        Console.WriteLine("二、查詢閉區間 [L, R]（README 第 3 節）");
        Console.WriteLine("兩個端點都包含；有效範圍是 0 <= L <= R < n。");
        Console.WriteLine("區間和 = P[R + 1] - P[L]：取到 R，再扣掉 L 之前的元素。");
        Console.WriteLine("R + 1 是因為包含索引 R，需要取前 R + 1 個元素。");
        (int Left, int Right)[] queries = [(1, 3), (2, 5), (0, 3), (0, 0), (1, 1), (2, 2), (5, 5), (0, 5)];
        foreach (var query in queries)
        {
            long sum = RangeSum(prefixSums, query.Left, query.Right);
            long directSum = DirectSum(numbers, query.Left, query.Right);
            Console.WriteLine($"[{query.Left}, {query.Right}]：P[{query.Right + 1}] - P[{query.Left}] = {prefixSums[query.Right + 1]} - ({prefixSums[query.Left]}) = {sum}；直接加總 = {directSum}");
        }

        Console.WriteLine("P[0] = 0，讓第一個元素與完整區間也能使用同一個公式。");
        Console.WriteLine();

        Console.WriteLine("三、固定長度區間和（README 第 6.2 節）");
        int windowLength = 3;
        Console.WriteLine($"長度 k = {windowLength}，從 L 開始的右端 R = L + k - 1。");
        Console.WriteLine("因此 P[R + 1] - P[L] 也就是 P[L + k] - P[L]。");
        // 最後一個合法起點是 n - k，避免右端超出陣列。
        for (int left = 0; left <= numbers.Length - windowLength; left++)
        {
            int right = left + windowLength - 1;
            long sum = RangeSum(prefixSums, left, right);
            Console.WriteLine($"[{left}, {right}]：P[{left + windowLength}] - P[{left}] = {sum}");
        }

        Console.WriteLine();
        Console.WriteLine("四、區間內有幾個正數？（README 第 6.4 節）");
        Console.WriteLine("先轉換資料：正數記為 1，其餘記為 0；這樣總和就是數量。");
        int[] positiveFlags = new int[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            positiveFlags[i] = numbers[i] > 0 ? 1 : 0;
        }

        long[] positivePrefixSums = BuildPrefixSum(positiveFlags);
        Console.WriteLine($"是否為正數：[{string.Join(", ", positiveFlags)}]");
        Console.WriteLine($"前綴計數  ：[{string.Join(", ", positivePrefixSums)}]");
        Console.WriteLine($"[1, 5] 的正數數量 = P[6] - P[1] = {positivePrefixSums[6]} - {positivePrefixSums[1]} = {RangeSum(positivePrefixSums, 1, 5)}（5 與 4）。");
        Console.WriteLine();

        Console.WriteLine("必要觀念：");
        Console.WriteLine("建表時間 O(n)、額外空間 O(n)；每次查詢 O(1)，q 次查詢連同建表為 O(n + q)。");
        Console.WriteLine("掃過所有固定長度區間共 O(n)；0/1 轉換與建表共 O(n)，之後每次計數 O(1)。");
        Console.WriteLine("適合資料固定且反覆查詢的情境；若原始資料改變，需重建前綴和表。");
        Console.WriteLine("使用 long 儲存累積值：三個 1,000,000,000 相加為 3,000,000,000，已超過 int 上限。");
        Console.WriteLine();
        RunChecks();
    }

    /// <summary>
    /// P[i] 是前 i 個元素的總和；P[0] = 0，長度為 n + 1。
    /// 建表時間 O(n)、額外空間 O(n)，不修改原始陣列。
    /// </summary>
    private static long[] BuildPrefixSum(int[] numbers)
    {
        long[] prefixSums = new long[numbers.Length + 1];
        for (int i = 0; i < numbers.Length; i++)
        {
            // 左邊已是 long，累加會以 long 運算，而非先用 int 相加再轉型。
            prefixSums[i + 1] = prefixSums[i] + numbers[i];
        }

        return prefixSums;
    }

    /// <summary>
    /// 查詢包含兩端的 [left, right]，時間 O(1)。
    /// 呼叫端須保證 0 &lt;= left &lt;= right &lt; 原始陣列長度。
    /// </summary>
    private static long RangeSum(long[] prefixSums, int left, int right)
    {
        return prefixSums[right + 1] - prefixSums[left];
    }

    // 直接逐項加總，作為比對前綴和答案的基準。
    private static long DirectSum(int[] numbers, int left, int right)
    {
        long sum = 0;
        for (int i = left; i <= right; i++)
        {
            sum += numbers[i];
        }

        return sum;
    }

    private static void RunChecks()
    {
        int[] numbers = [3, -2, 0, 5, -1, 4];
        long[] prefixSums = BuildPrefixSum(numbers);
        long[] expectedPrefixSums = [0, 3, 1, 1, 6, 5, 9];
        if (!prefixSums.SequenceEqual(expectedPrefixSums))
        {
            throw new InvalidOperationException("建表驗證失敗。");
        }

        // 包含單一元素、完整區間、負數、零、重複前綴值與超過 int 的總和。
        int[][] cases = [numbers, [7], [0, 0, 0], [1_000_000_000, 1_000_000_000, 1_000_000_000]];
        int queryCount = 0;
        foreach (int[] values in cases)
        {
            long[] prefixes = BuildPrefixSum(values);
            for (int left = 0; left < values.Length; left++)
            {
                for (int right = left; right < values.Length; right++)
                {
                    long expected = DirectSum(values, left, right);
                    long actual = RangeSum(prefixes, left, right);
                    if (actual != expected)
                    {
                        throw new InvalidOperationException($"區間 [{left}, {right}] 驗證失敗：預期 {expected}，實際 {actual}。");
                    }

                    queryCount++;
                }
            }
        }

        long[] expectedWindowSums = [1, 3, 4, 8];
        for (int left = 0; left < expectedWindowSums.Length; left++)
        {
            if (RangeSum(prefixSums, left, left + 2) != expectedWindowSums[left])
            {
                throw new InvalidOperationException("固定長度區間和驗證失敗。");
            }
        }

        int[] positiveFlags = new int[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            positiveFlags[i] = numbers[i] > 0 ? 1 : 0;
        }

        if (RangeSum(BuildPrefixSum(positiveFlags), 1, 5) != 2)
        {
            throw new InvalidOperationException("區間正數數量驗證失敗。");
        }

        Console.WriteLine($"驗證通過：建表、{queryCount} 個區間與直接加總一致、4 個固定長度區間、正數數量及 long 累加。");
    }
}