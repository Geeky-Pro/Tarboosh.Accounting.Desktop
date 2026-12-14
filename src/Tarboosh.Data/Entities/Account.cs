namespace Tarboosh.Data.Entities;

/// <summary>
/// Maps dbo.Account — the chart-of-accounts tree (244 live rows).
/// Only the columns the trial app reads are mapped; the table has 40 columns
/// in total (see chart-of-accounts-tables.md in the accounting docs).
/// Balances are NOT read from here: the original system computes them live
/// via Get_Account_Balance, and the stored A_Tc* columns appear unused.
/// </summary>
public sealed class Account
{
    /// <summary>a_code — account code, primary key.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>a_name — Arabic account name.</summary>
    public string? Name { get; set; }

    /// <summary>a_name_eng — English account name.</summary>
    public string? NameEng { get; set; }

    /// <summary>A_Parent — parent account code in the tree.</summary>
    public string? ParentCode { get; set; }

    /// <summary>A_Level — depth in the tree.</summary>
    public short? Level { get; set; }

    /// <summary>ac_type — account nature code, links to account_types.</summary>
    public string? TypeCode { get; set; }

    /// <summary>ClassType — financial-statement class, links to AccountClasses.TypeNo.</summary>
    public short? ClassType { get; set; }

    /// <summary>Dr — true when the account's natural balance is debit.</summary>
    public bool IsDebit { get; set; }

    /// <summary>ac_close — account stopped/closed flag.</summary>
    public bool IsClosed { get; set; }

    /// <summary>Acc_Sort — display order inside the tree.</summary>
    public int? SortOrder { get; set; }
}
