using MediatR;
using Microsoft.EntityFrameworkCore;
using PortfolioTracker.Data.Models;

namespace PortfolioTracker.Imports.WebApi.Requests;

public static class ImportTransactionGroupsEndpoint
{
    public static IEndpointRouteBuilder MapImportTransactionGroupsEndpoint(this IEndpointRouteBuilder group)
    {
        group.MapPost(@"/import-transactions", async (ImportTransactionGroupsCommand command, IMediator mediator) =>
            await mediator.Send(command))
            .WithName(@"ImportTransactionGroups")
            .WithTags(@"Transactions");
        return group;
    }
}

public sealed class ImportTransactionGroupsCommand : IRequest<ImportTransactionGroupsResult>
{
    public Guid BankAccountId { get; init; }

    public List<BankAccountTransactionGroupModel> TransactionGroups { get; init; } = [];
}

public sealed class ImportTransactionGroupsResult
{
    public int Imported { get; init; }
    public int Rejected { get; init; }
    public List<string> RejectedReferences { get; init; } = [];
}

public sealed class ImportTransactionGroupsCommandHandler : IRequestHandler<ImportTransactionGroupsCommand, ImportTransactionGroupsResult>
{
    private readonly IPortfolioContext m_context;

    public ImportTransactionGroupsCommandHandler(IPortfolioContext context)
    {
        m_context = context;
    }

    public async Task<ImportTransactionGroupsResult> Handle(ImportTransactionGroupsCommand request, CancellationToken cancellationToken)
    {
        var result = new ImportTransactionGroupsResult();
        var importedCount = 0;
        var rejectedCount = 0;
        var rejectedReferences = new List<string>();

        foreach (var group in request.TransactionGroups)
        {
            // Skip if no reference number provided
            if (string.IsNullOrEmpty(group.ReferenceNo))
            {
                rejectedCount++;
                rejectedReferences.Add("Missing reference number");
                continue;
            }

            // Check if transaction group with same reference exists
            var existingGroup = await m_context.BankAccountTransactionGroups
                .FirstOrDefaultAsync(x => x.ReferenceNo == group.ReferenceNo, cancellationToken);

            if (existingGroup != null)
            {
                // Transaction with this reference already exists, reject it
                rejectedCount++;
                rejectedReferences.Add(group.ReferenceNo);
                continue;
            }

            // Create new transaction group
            var newTransactionGroup = new BankAccountTransactionGroup
            {
                Id = Guid.NewGuid(),
                BankAccountId = request.BankAccountId,
                Description = group.Description,
                ReferenceNo = group.ReferenceNo,
                ActionTypeCode = group.ActionTypeCode,
                Created = DateTime.UtcNow,
                ExecuteDate = group.ExecuteDate.Kind != DateTimeKind.Utc ? 
                    DateTime.SpecifyKind(group.ExecuteDate, DateTimeKind.Utc) : 
                    group.ExecuteDate,
            };

            // Add transactions
            foreach (var transaction in group.Transactions)
            {
                newTransactionGroup.Transactions.Add(new BankAccountTransaction
                {
                    Id = Guid.NewGuid(),
                    Price = transaction.Price,
                    Quantity = transaction.Quantity,
                    InOut = transaction.InOut,
                    Description = transaction.Description ?? string.Empty,
                    BankAccountTransactionGroupId = newTransactionGroup.Id
                });
            }

            m_context.BankAccountTransactionGroups.Add(newTransactionGroup);
            importedCount++;
        }

        await m_context.SaveChangesAsync(cancellationToken);

        return new ImportTransactionGroupsResult
        {
            Imported = importedCount,
            Rejected = rejectedCount,
            RejectedReferences = rejectedReferences
        };
    }
}
