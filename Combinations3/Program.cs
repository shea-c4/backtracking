using System.Diagnostics;

List<char> list = new() {'a', 'b', 'c', 'd', 'e'};
List<List<char>> results = new();
Backtrack(list, k: 3, start: 0, current: new List<char>(), results);
results.ForEach(r => Console.WriteLine($"[{string.Join(',', r)}]"));
Console.WriteLine("done");

void Backtrack(List<char> list, int k, int start, List<char> current, List<List<char>> results)
{
    // q1 answer complete?
    if (current.Count == k)
    {
        results.Add(new(current));
        return;
    }

    // q2 what are my choices?
    for (int i = start; i < list.Count; i++)
    {
        current.Add(list[i]);
        Backtrack(list, k, i + 1, current, results);
        current.RemoveAt(current.Count - 1);
    }
}