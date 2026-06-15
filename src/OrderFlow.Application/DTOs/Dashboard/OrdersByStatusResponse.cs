namespace OrderFlow.Application.DTOs.Dashboard;

public sealed record OrdersByStatusResponse(
    string Status,
    int Count);
