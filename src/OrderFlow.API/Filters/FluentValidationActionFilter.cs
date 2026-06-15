using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrderFlow.Application.Common.Models;

namespace OrderFlow.API.Filters;

public sealed class FluentValidationActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var failures = new List<ValidationFailure>();

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
            {
                continue;
            }

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContextType = typeof(ValidationContext<>).MakeGenericType(argument.GetType());
            if (Activator.CreateInstance(validationContextType, argument) is not IValidationContext validationContext)
            {
                continue;
            }

            var result = await validator.ValidateAsync(
                validationContext,
                context.HttpContext.RequestAborted);

            failures.AddRange(result.Errors.Where(error => error is not null));
        }

        if (failures.Count > 0)
        {
            var errors = failures
                .Select(error => new ApiError(NormalizePropertyName(error.PropertyName), error.ErrorMessage))
                .ToArray();

            context.Result = new BadRequestObjectResult(
                ApiResponse<object>.Failure("Validation failed.", errors));
            return;
        }

        await next();
    }

    private static string? NormalizePropertyName(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return null;
        }

        var normalized = propertyName.Trim();
        return char.ToLowerInvariant(normalized[0]) + normalized[1..];
    }
}
