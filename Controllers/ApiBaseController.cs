using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicManagementSystem.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ApiBaseController : ControllerBase
{
    [NonAction]
    public ModelStateDictionary ToModelStatus(ValidationResult result)
    {
        var modelState = new ModelStateDictionary();

        foreach (var err in result.Errors)
        {
            modelState.AddModelError(err.PropertyName, err.ErrorMessage);
        }

        return modelState;
    }
}
