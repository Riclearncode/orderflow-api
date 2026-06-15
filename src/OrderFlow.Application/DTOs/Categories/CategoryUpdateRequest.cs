namespace OrderFlow.Application.DTOs.Categories;

public sealed record CategoryUpdateRequest(
    string Name,
    string? Description,
    bool IsActive);
