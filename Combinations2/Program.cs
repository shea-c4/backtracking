
List<char> list = new() {'a', 'b', 'c', 'd'};
List<List<char>> combos = new();
Backtrack(list, 3, current: new List<char>(), combos);
combos.ForEach(l => Console.WriteLine($"[{string.Join(',', l)}]"));

void Backtrack(List<char> list, int k, List<char> current, List<List<char>> combos)
{
    // q1 complete answer?
    if (current.Count == k)
    {
        combos.Add(new(current));
        return;
    }

    // q2 what choices do i have?
    for (int i = 0; i < list.Count; i++)
    {
        current.Add(list[i]);
        // how to call backtrack here?
        Backtrack(list.Where((char cc, int index) => index > i).ToList(), k, current, combos);
        current.Remove(list[i]);
    }
}