# AdventOfCode — C# performance-focused template

A compact, opinionated C# template for solving Advent of Code puzzles with an emphasis on performance, simplicity and reproducibility. Target framework: .NET 10.

## Why this repo exists

- Minimal ceremony so you spend time solving puzzles, not configuring projects.
- Performance-first primitives (Span/Memory, ValueTask) make it straightforward to write low-allocation solutions and run micro-benchmarks.
- Per-day folders keep code and inputs self-contained for easier iteration and sharing.

## Developer quickstart

1. Open the `AdventOfCode` project in your IDE (Solution Explorer will show the project and its folders).
2. Put the puzzle input into the day's input file: `Solutions/DayNN/Input.txt`.
3. Open the day's class: `Solutions/DayNN/DayNN.cs` and implement the solution by overriding the method(s) for the two parts. Prefer the memory/span-based overloads when you want to avoid extra allocations, but any overload is fine to get started.
4. Run the project from your IDE. The runner is interactive and will prompt you for the day and whether to run a benchmark. Follow the prompts to execute a solution or a benchmark.

That's it — the project wiring (input discovery, buffering and benchmarking hooks) is handled by the template so you can focus on puzzle logic.

## Notes

- Keep per-day classes small and focused on the puzzle.
- Benchmarking is available via the interactive runner; results are produced by BenchmarkDotNet and written to its artifacts folder.

License: use and adapt freely.
