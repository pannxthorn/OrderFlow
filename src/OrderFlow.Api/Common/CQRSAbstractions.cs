namespace OrderFlow.Api.Common;

public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> Handle(TCommand command, CancellationToken ct);
}

public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> Handle(TQuery query, CancellationToken ct);
}

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}