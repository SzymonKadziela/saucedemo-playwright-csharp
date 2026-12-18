// Każdy test dostaje własny BrowserContext, więc testy są od siebie izolowane i można je równoleglić.
[assembly: Parallelizable(ParallelScope.All)]
[assembly: LevelOfParallelism(4)]
