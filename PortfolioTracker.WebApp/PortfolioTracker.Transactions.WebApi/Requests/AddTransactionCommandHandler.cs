using MediatR;
using Microsoft.EntityFrameworkCore;
using PortfolioTracker.Data.Models;

namespace PortfolioTracker.Transaction.WebApi.Requests;

/// <summary>
/// Provides endpoint mapping extension for adding transactions
/// </summary>
public static class AddTransactionEndpoint
{
    /// <summary>
    /// Maps the add transaction endpoint to the route builder
    /// </summary>
    /// <param name="group">The endpoint route builder to add the endpoint to</param>
    /// <returns>The endpoint route builder for chaining</returns>
    public static IEndpointRouteBuilder MapAddTransactionEndpoint(this IEndpointRouteBuilder group)
    {
        group.MapPost(@"/", async (AddTransactionCommand command, IMediator mediator) =>
            await mediator.Send(command))
            .WithName(@"AddTransaction")
            .WithTags(@"Transactions");
        return group;
    }
}

/// <summary>
/// Model for creating a new transaction
/// </summary>
public class TransactionCreateModel
{
    /// <summary>
    /// Gets or sets the price of the transaction
    /// </summary>
    public decimal Price { get; init; }

    /// <summary>
    /// Gets or sets the quantity involved in the transaction
    /// </summary>
    public decimal Quantity { get; init; }

    /// <summary>
    /// Gets or sets whether the transaction is incoming or outgoing
    /// </summary>
    public InOut InOut { get; init; }

    /// <summary>
    /// Gets or sets the action type code for the transaction
    /// </summary>
    public string ActionTypeCode { get; init; } = string.Empty;
}

/// <summary>
/// Command to add a transaction to a bank account
/// </summary>
public sealed class AddTransactionCommand : IRequest<bool>
{
    /// <summary>
    /// Gets or sets the bank account ID to add the transaction to
    /// </summary>
    public Guid BankAccountId { get; init; }

    /// <summary>
    /// Gets or sets the operation date of the transaction
    /// </summary>
    public DateTime OperationDate { get; init; }

    /// <summary>
    /// Gets or sets the list of transactions to add
    /// </summary>
    public List<TransactionCreateModel> Transactions { get; init; } = [];
}

/// <summary>
/// Handler for processing the AddTransactionCommand
/// </summary>
public sealed class AddTransactionCommandHandler : IRequestHandler<AddTransactionCommand, bool>
{
    private readonly IPortfolioContext m_context;

    /// <summary>
    /// Initializes a new instance of the <see cref="AddTransactionCommandHandler"/> class
    /// </summary>
    /// <param name="context">The portfolio database context</param>
    public AddTransactionCommandHandler(IPortfolioContext context)
    {
        m_context = context;
    }

    /// <summary>
    /// Handles the AddTransactionCommand by creating a new transaction group and associated transactions
    /// </summary>
    /// <param name="request">The command containing transaction details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the transaction was successfully added, false otherwise</returns>
    public async Task<bool> Handle(AddTransactionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var bankAccount = await m_context
                .BankAccounts
                .FirstOrDefaultAsync(x => x.Id == request.BankAccountId, cancellationToken);

            if (bankAccount is null)
            {
                return false;
            }

            var transactionGroup = new BankAccountTransactionGroup
            {
                Id = Guid.NewGuid(),
                BankAccountId = bankAccount.Id,
            };

            foreach (var item in request.Transactions)
            {
                transactionGroup.Transactions.Add(new BankAccountTransaction
                {
                    Id = Guid.NewGuid(),
                    Price = item.Price,
                    Quantity = item.Quantity,
                    InOut = item.InOut,
                    Description = string.Empty, // TODO : Fill description
                    BankAccountTransactionGroupId = transactionGroup.Id
                });
            }

            m_context.BankAccountTransactionGroups.Add(transactionGroup);

            var result = await m_context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
        catch
        {
            return false;
        }
    }
}

