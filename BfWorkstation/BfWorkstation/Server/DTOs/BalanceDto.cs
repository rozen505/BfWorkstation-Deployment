namespace Server.DTOs;

public class BalanceItemDto
{
    public string MaterialName { get; set; } = string.Empty;
    public double Value { get; set; }
}

public class BalanceDto
{
    public List<BalanceItemDto> Income { get; set; } = new();
    public double IncomeTotal { get; set; }
    public List<BalanceItemDto> Expense { get; set; } = new(); 
    public double ExpenseTotal { get; set; } 
    public double Difference => IncomeTotal - ExpenseTotal;
    public double DifferencePercent => ExpenseTotal == 0 ? 0 : Difference / ExpenseTotal * 100.0;
}