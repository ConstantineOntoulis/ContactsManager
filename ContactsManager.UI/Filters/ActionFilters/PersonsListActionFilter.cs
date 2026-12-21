using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTO.PersonDTO;

namespace contacts.Filters.ActionFilters;

public class PersonsListActionFilter : IActionFilter
{
    private readonly ILogger<PersonsListActionFilter> _logger;

    public PersonsListActionFilter(ILogger<PersonsListActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ActionArguments.TryGetValue("searchBy", out var value))
            return;

        string? searchBy = Convert.ToString(value);

        if (string.IsNullOrEmpty(searchBy))
            return;

        var searchByOptions = new List<string>()
        {
            nameof(PersonResponse.PersonName),
            nameof(PersonResponse.Email),
            nameof(PersonResponse.Address),
            nameof(PersonResponse.DateOfBirth),
            nameof(PersonResponse.Gender),
            nameof(PersonResponse.CountryID)
        };

        if (!searchByOptions.Contains(searchBy))
        {
            _logger.LogInformation(
                "Unsupported search field replaced with the default search field");

            context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}