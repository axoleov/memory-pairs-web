namespace MemoryPairs.Models;

public sealed record Backup(int Version, string Salt, string Nonce, string Tag, string Data);
