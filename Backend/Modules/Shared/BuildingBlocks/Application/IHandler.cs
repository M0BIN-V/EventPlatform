namespace BuildingBlocks.Application;

public interface IHandler<in TRequest>
{
    public Task Handle(TRequest request, CancellationToken ct);
}

public interface IHandler<in TRequest, TResponse>
{
    public Task<TResponse> HandleAsync(TRequest request, CancellationToken ct = default);
}