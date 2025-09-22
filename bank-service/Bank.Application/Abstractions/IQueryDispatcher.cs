namespace Bank.Application.Abstractions
{
    public interface IQueryDispatcher
    {
        Task<TResponse> Dispatch<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken) where TQuery : IQuery<TResponse>;
    }
}
