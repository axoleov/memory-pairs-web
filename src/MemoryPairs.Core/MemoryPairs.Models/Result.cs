using System;

namespace MemoryPairs.Models;

public sealed record Result(DateTimeOffset Date, int Stage, int Points, int Stars, int Moves, long Milliseconds);
