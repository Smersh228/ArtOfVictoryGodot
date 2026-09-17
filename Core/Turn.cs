namespace Core;

public record struct Turn<TData>(byte[] OrderKeys, TData[] Data);
