using MediatR;
using Microsoft.EntityFrameworkCore;
using PortfolioTracker.Data.Models;

namespace PortfolioTracker.Transaction.WebApi.Requests;

/// <summary>
/// Contains extension methods for registering bank account transaction endpoints.
/// </summary>
public static class ListBankAccountTransactionsEndpoint
{
    /// <summary>
    /// Maps the endpoint for listing transactions by bank account.
    /// </summary>
    /// <param name="group">The endpoint route builder to add the endpoint to.</param>
    /// <returns>The endpoint route builder for method chaining.</returns>
    public static IEndpointRouteBuilder MapListBankAccountTransactionsEndpoint(this IEndpointRouteBuilder group)
    {
        group.MapGet(@"/listbybankaccount/{bankAccountId}", async (Guid bankAccountId, IMediator mediator) =>
            await mediator.Send(new ListBankAccountTransactionsRequest { BankAccountId = bankAccountId }))
            .WithName(@"ListTransactionsByBankAccount")
            .WithTags(@"Transactions");
        return group;
    }
}

/// <summary>
/// Request for listing bank account transactions.
/// </summary>
public sealed class ListBankAccountTransactionsRequest : IRequest<IEnumerable<BankAccountTransactionGroupModel>>
{
    /// <summary>
    /// Gets or initializes the bank account identifier.
    /// </summary>
    public Guid BankAccountId { get; init; }
}

/// <summary>
/// Handler for processing requests to list bank account transactions.
/// </summary>
public sealed class ListBankAccountTransactionsRequestHandler : IRequestHandler<ListBankAccountTransactionsRequest, IEnumerable<BankAccountTransactionGroupModel>>
{
    private readonly IPortfolioContext m_context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListBankAccountTransactionsRequestHandler"/> class.
    /// </summary>
    /// <param name="context">The portfolio database context.</param>
    public ListBankAccountTransactionsRequestHandler(IPortfolioContext context)
    {
        m_context = context;
    }

    /// <summary>
    /// Handles the request to list bank account transactions.
    /// </summary>
    /// <param name="request">The request containing the bank account ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A collection of bank account transaction group models.</returns>
    public async Task<IEnumerable<BankAccountTransactionGroupModel>> Handle(ListBankAccountTransactionsRequest request, CancellationToken cancellationToken)
    {
        var entities = await m_context
            .BankAccountTransactionGroups
            .Include(x => x.Transactions)
            .Where(x => x.BankAccountId == request.BankAccountId)
            .ToListAsync(cancellationToken);

        var result = entities
            .Select(ToBankTransactionGroupModel)
            .OrderBy(x => x.ExecuteDate)
            .ToList();

        return [.. result.OrderByDescending(x => x.ExecuteDate)];
    }

    /// <summary>
    /// Converts a bank account transaction group entity to its model representation.
    /// </summary>
    /// <param name="item">The bank account transaction group entity to convert.</param>
    /// <returns>A bank account transaction group model.</returns>
    private BankAccountTransactionGroupModel ToBankTransactionGroupModel(BankAccountTransactionGroup item)
    {
        return new BankAccountTransactionGroupModel
        {
            Id = item.Id,
            BankAccountId = item.BankAccountId,
            Transactions = [.. item.Transactions.Select(ToBankTransactionModel)],
            Description = item.Description,
            ExecuteDate = item.ExecuteDate.Date,
            ActionTypeCode = item.ActionTypeCode,
            ActionTypeName = item.ActionType?.Name ?? string.Empty,
            ReferenceNo = item.ReferenceNo,
            Created = item.Created,
            IsDraft = false
        };
    }

    /// <summary>
    /// Converts a bank account transaction entity to its model representation.
    /// </summary>
    /// <param name="transaction">The bank account transaction entity to convert.</param>
    /// <returns>A bank account transaction model.</returns>
    private BankAccountTransactionModel ToBankTransactionModel(BankAccountTransaction transaction)
    {
        return new BankAccountTransactionModel
        {
            Id = transaction.Id,
            Price = transaction.Price,
            Quantity = transaction.Quantity,
            InOut = transaction.InOut,
            BankAccountTransactionGroupId = transaction.BankAccountTransactionGroupId,
            Description = transaction.Description,
            TransactionType = transaction.TransactionType
        };
    }
}
