# Backtracking Examples

A collection of small C# console applications demonstrating backtracking through combinations and permutations.

The examples are intentionally focused and use simple console output, making it easy to compare several approaches to the same problem.

## Examples

| Project | Problem demonstrated | Approach |
| --- | --- | --- |
| `Combinations` | Generate 3-element combinations from 1 through 4 | Include/exclude decisions |
| `Combinations2` | Generate 3-element combinations from `a, b, c, d` | Filter the remaining candidates at each recursive step |
| `Combinations3` | Generate 3-element combinations from `a, b, c, d, e` | Maintain a starting index |
| `Permutations` | Generate 2-element permutations from `a, b, c, d` | Track used elements while building a current result |
| `n-choose-k` | Generate all k-element combinations from an integer list | Reusable `NChooseK.GetCombinations` method with index bounds |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A C# development environment such as Visual Studio or Visual Studio Code

No third-party NuGet packages are used.

## Running an Example

From the repository root, run any project with `dotnet run --project`:

```powershell
dotnet run --project .\Combinations\Combinations.csproj
dotnet run --project .\Combinations2\Combinations2.csproj
dotnet run --project .\Combinations3\Combinations3.csproj
dotnet run --project .\Permutations\Permutations.csproj
dotnet run --project .\n-choose-k\n-choose-k.csproj
```

You can also open a project folder in Visual Studio or Visual Studio Code and run it from the editor.

## Backtracking Basics

Each recursive implementation follows the same general pattern:

1. Check whether the current candidate is a complete answer.
2. Determine the choices available at the current step.
3. Add a choice to the candidate.
4. Recurse into the remaining problem.
5. Remove the choice to restore the previous state.

The result lists are snapshots: for example, `NChooseK.GetCombinations` copies each completed combination before backtracking changes the shared working list.

## Complexity

For combinations of size `k` from `n` elements:

- Time: `O(C(n, k) * k)` in the common print-all-combinations case
- Working recursion space: `O(k)`
- Stored result space: `O(C(n, k) * k)`

Permutations of `n` elements at length `k` have up to `P(n, k) = n! / (n-k)!` results.

## Project Structure

```text
Combinations/   # Include/exclude combination example
Combinations2/  # Combination example using filtered candidate lists
Combinations3/  # Combination example using a start index
Permutations/   # Permutation example using used-element tracking
n-choose-k/     # Reusable n-choose-k implementation
```

Build artifacts under `bin/` and `obj/` are excluded by `.gitignore`.
