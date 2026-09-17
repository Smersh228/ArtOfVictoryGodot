namespace Core;

public record struct Order<TEvents, TData>(TEvents[] Events);
