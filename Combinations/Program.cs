using System;
using System.Collections.Generic;

List<int> current = new();
List<List<int>> results = new();
Backtrack(4, 3, current, results);
results.ForEach(list => Console.WriteLine($"[{string.Join(',', list)}]"));

static void Backtrack(int n, int k, List<int> current, List<List<int>> results)
{
    if (current.Count == k)
    {   
        //Console.WriteLine($"n={n},k={k},adding current={string.Join(',', current)}, results.Count={results.Count}");
        results.Add(new(current));
        return;
    }

    var left = n;
    var still_need = k - current.Count;

    if (left > still_need)
    { // this is the leave n out condition
        Backtrack(n - 1, k, current, results);
    }

    current.Add(n); // this is include n condition
    Backtrack(n - 1, k, current, results);
    current.Remove(n);
}