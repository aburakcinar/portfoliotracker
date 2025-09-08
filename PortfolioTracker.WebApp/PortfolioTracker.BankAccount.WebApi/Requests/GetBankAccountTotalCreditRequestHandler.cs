using MediatR;
using Microsoft.EntityFrameworkCore;
using PortfolioTracker.Data.Models;

namespace PortfolioTracker.BankAccount.WebApi.Requests;

public static class GetBankAccountTotalCreditEndpointExtension
{
    public static void MapGetBankAccountTotalCredit(this IEndpointRouteBuilder app)
    {
        app.MapGet(@"/total-credit/{bankAccountId:guid}", GetBankAccountTotalCredit)
            .WithName(nameof(GetBankAccountTotalCredit))
            .WithTags("BankAccounts");
    }

    private static async Task<IResult> GetBankAccountTotalCredit(
        Guid bankAccountId,
        IMediator mediator
        )
    {
        var result = await mediator.Send(new GetBankAccountTotalCreditRequest { BankAccountId = bankAccountId });
        return TypedResults.Ok(result);
    }
}

public sealed class GetBankAccountTotalCreditRequest : IRequest<decimal>
{
    public Guid BankAccountId { get; init; }
}

public sealed class GetBankAccountTotalCreditRequestHandler : IRequestHandler<GetBankAccountTotalCreditRequest, decimal>
{
    private readonly IPortfolioContext m_context;

    public GetBankAccountTotalCreditRequestHandler(IPortfolioContext context)
    {
        m_context = context;
    }

    public async Task<decimal> Handle(GetBankAccountTotalCreditRequest request, CancellationToken cancellationToken)
    {
        // First check if the bank account exists
        var bankAccountExists = await m_context.BankAccounts
            .AnyAsync(x => x.Id == request.BankAccountId, cancellationToken);

        if (!bankAccountExists)
        {
            return 0; // Return 0 if bank account doesn't exist
        }

        // Get all transaction groups for the specified bank account
        var transactionGroups = await m_context
            .BankAccountTransactionGroups
            .Include(x => x.Transactions)
            .Where(x => x.BankAccountId == request.BankAccountId)
            .ToListAsync(cancellationToken);

        // Calculate total credit by summing up all incoming transactions
        decimal totalCredit = 0;
        
        foreach (var group in transactionGroups)
        {
            foreach (var transaction in group.Transactions)
            {
                // Only count incoming transactions as credit
                if (transaction.InOut == InOut.Incoming)
                {
                    // For credit, we multiply price by quantity
                    totalCredit += transaction.Price * transaction.Quantity;
                }
            }
        }

        return totalCredit;
    }
}
