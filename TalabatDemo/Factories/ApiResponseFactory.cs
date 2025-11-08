using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace TalabatDemo.Factories;

public static class ApiResponseFactory
{
    public static IActionResult CreateErrorResponse(ActionContext Context)
    {
        var errors = Context.ModelState.Where(e => e.Value.Errors.Any())
            .Select(m => new ValidationError()
            {
                Field = m.Key,
                Errors = m.Value.Errors.Select(e => e.ErrorMessage)
            });
        var response = new ValidationErrorToReturn()
        {
            validationErrors = errors
        };

        return new BadRequestObjectResult(response);
    }
}