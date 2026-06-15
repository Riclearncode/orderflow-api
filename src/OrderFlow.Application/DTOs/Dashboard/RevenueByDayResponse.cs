namespace OrderFlow.Application.DTOs.Dashboard;

public sealed record RevenueByDayResponse(
    DateOnly Date,
    decimal Revenue);
