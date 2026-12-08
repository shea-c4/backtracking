
List<char> list = new(){'a', 'b', 'c', 'd'};
int k = 2;
bool[] used = new bool[list.Count];
List<List<char>> results = new();
Backtrack(list, k, used, current: new List<char>(), results);
results.ForEach(lst => Console.WriteLine($"{string.Join(',', lst)}"));
Console.WriteLine($"list.Count={list.Count},k={k},results.Count={results.Count}");
Console.WriteLine("done");


void Backtrack(List<char> list, int k, bool[] used, List<char> current, List<List<char>> results)
{
    // q1 answers complete?
    if (current.Count == k)
    {
        results.Add(new(current));
        return;
    }

    // q2 choices?
    for (int i = 0; i < list.Count; i++)
    {
        if (used[i]) continue;

        used[i] = true;
        current.Add(list[i]);        
        Backtrack(list, k, used, current, results);
        current.RemoveAt(current.Count - 1);
        used[i] = false;
    }
}


