namespace OrderFlow.Application.DTOs.Categories;

public sealed record CategoryCreateRequest(
    string Name,
    string? Description,
    bool IsActive = true);
