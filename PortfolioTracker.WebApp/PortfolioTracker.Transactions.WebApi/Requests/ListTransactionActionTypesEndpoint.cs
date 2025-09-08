using MediatR;
using Microsoft.EntityFrameworkCore;
using PortfolioTracker.Data.Models;

namespace PortfolioTracker.Transaction.WebApi.Requests;

/// <summary>
/// Provides endpoint mapping for listing transaction action types.
/// </summary>
public static class ListTransactionActionTypesEndpoint
{
    /// <summary>
    /// Maps the endpoint for retrieving all transaction action types.
    /// </summary>
    /// <param name="group">The endpoint route builder to add the endpoint to.</param>
    /// <returns>The endpoint route builder for method chaining.</returns>
    public static IEndpointRouteBuilder MapListTransactionActionTypesEndpoint(
        this IEndpointRouteBuilder group
    )
    {
        group.MapGet(
            @"/actiontypes",
            async (IMediator mediator) =>
                await mediator.Send(new ListTransactionActionTypesRequest())
        )
            .WithName(@"ListActionTypes")
            .WithTags(@"Transactions");
        return group;
    }
}

/// <summary>
/// Request to retrieve all transaction action types.
/// </summary>
public sealed class ListTransactionActionTypesRequest : IRequest<IEnumerable<TransactionActionType>>
{
    // No parameters needed for this request
}

/// <summary>
/// Handler for processing requests to retrieve all transaction action types.
/// </summary>
public sealed class ListTransactionActionTypesRequestHandler
    : IRequestHandler<ListTransactionActionTypesRequest, IEnumerable<TransactionActionType>>
{
    private readonly IPortfolioContext m_context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListTransactionActionTypesRequestHandler"/> class.
    /// </summary>
    /// <param name="context">The portfolio database context.</param>
    public ListTransactionActionTypesRequestHandler(IPortfolioContext context)
    {
        m_context = context;
    }

    /// <summary>
    /// Handles the request to retrieve all transaction action types.
    /// </summary>
    /// <param name="request">The request to retrieve transaction action types.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A collection of all transaction action types.</returns>
    public async Task<IEnumerable<TransactionActionType>> Handle(
        ListTransactionActionTypesRequest request,
        CancellationToken cancellationToken
    )
    {
        return await m_context.TransactionActionTypes.ToListAsync(cancellationToken);
    }
}
