using Microsoft.EntityFrameworkCore;

namespace Tarboosh.Data.Services;

/// <summary>One node of the chart-of-accounts tree, ready for display.</summary>
public sealed class AccountNode
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public short Level { get; init; }
    public bool IsClosed { get; init; }
    public List<AccountNode> Children { get; } = new();

    public string Display => $"{Code} — {Name}";
}

public interface IChartOfAccountsService
{
    /// <summary>Loads the full account tree (roots with nested children).</summary>
    Task<IReadOnlyList<AccountNode>> GetTreeAsync(CancellationToken cancellationToken = default);

    /// <summary>Flat search by code or name fragment.</summary>
    Task<IReadOnlyList<AccountNode>> SearchAsync(string term, CancellationToken cancellationToken = default);
}

public sealed class ChartOfAccountsService : IChartOfAccountsService
{
    private readonly IDbContextFactory<EfaDbContext> _contextFactory;

    public ChartOfAccountsService(IDbContextFactory<EfaDbContext> contextFactory)
        => _contextFactory = contextFactory;

    public async Task<IReadOnlyList<AccountNode>> GetTreeAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);
        var accounts = await db.Accounts
            .AsNoTracking()
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Code)
            .ToListAsync(cancellationToken);

        var nodes = accounts.ToDictionary(
            a => a.Code,
            a => new AccountNode
            {
                Code = a.Code,
                Name = a.Name ?? string.Empty,
                Level = a.Level ?? 0,
                IsClosed = a.IsClosed
            },
            StringComparer.OrdinalIgnoreCase);

        var roots = new List<AccountNode>();
        foreach (var account in accounts)
        {
            var node = nodes[account.Code];
            if (!string.IsNullOrWhiteSpace(account.ParentCode)
                && nodes.TryGetValue(account.ParentCode.Trim(), out var parent)
                && !ReferenceEquals(parent, node))
            {
                parent.Children.Add(node);
            }
            else
            {
                roots.Add(node);
            }
        }

        return roots;
    }

    public async Task<IReadOnlyList<AccountNode>> SearchAsync(
        string term, CancellationToken cancellationToken = default)
    {
        term = term.Trim();
        if (term.Length == 0)
            return await GetTreeAsync(cancellationToken);

        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);
        var matches = await db.Accounts
            .AsNoTracking()
            .Where(a => a.Code.Contains(term) || (a.Name != null && a.Name.Contains(term)))
            .OrderBy(a => a.Code)
            .ToListAsync(cancellationToken);

        return matches
            .Select(a => new AccountNode
            {
                Code = a.Code,
                Name = a.Name ?? string.Empty,
                Level = a.Level ?? 0,
                IsClosed = a.IsClosed
            })
            .ToList();
    }
}
