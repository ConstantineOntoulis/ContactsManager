using contacts.Filters;
using contacts.Filters.ActionFilters;
using contacts.Filters.AuthorizationFilters;
using contacts.Filters.ExceptionFilters;
using contacts.Filters.ResourceFilters;
using contacts.Filters.ResultFilters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;
using ServiceContracts;
using ServiceContracts.DTO.CountryDTO;
using ServiceContracts.DTO.PersonDTO;
using ServiceContracts.Enums;

namespace contacts;

[Route("persons")]
[TypeFilter(typeof(ResponseHeaderActionFilter),
    Arguments = new object[] { "My-Key-From-Controller", "My-Value-From-Controller" }, Order = 2)]
[TypeFilter(typeof(AsyncResponseHeaderActionFilter),
    Arguments = new object[] { "My-Key-From-AsyncActionMethod", "My-Value-From-AsyncActionMethod" }, Order = 1)]
[TypeFilter(typeof(HandleExceptionFilter))]
public class HomeController : Controller
{
    private readonly IPersonsGetterService _personsGetterService;
    private readonly IPersonsAdderService _personsAdderService;
    private readonly IPersonsSorterService _personsSorterService;
    private readonly IPersonsUpdaterService _personsUpdaterService;
    private readonly IPersonsDeleterService _personsDeleterService;
    private readonly ICountriesService _countriesService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IPersonsGetterService personsGetterService, IPersonsAdderService personsAdderService,
        IPersonsSorterService personsSorterService, IPersonsUpdaterService personsUpdaterService,
        IPersonsDeleterService personsDeleterService, ICountriesService countriesService,
        ILogger<HomeController> logger)
    {
        _personsGetterService = personsGetterService;
        _personsAdderService = personsAdderService;
        _personsSorterService = personsSorterService;
        _personsUpdaterService = personsUpdaterService;
        _personsDeleterService = personsDeleterService;
        _countriesService = countriesService;
        _logger = logger;
    }

    [Route("/")]
    [Route("index")]
    [TypeFilter(typeof(PersonsListActionFilter))]
    [ResponseHeaderActionFilter("My-Key-From-ActionMethod", "My-Value-From-ActionMethod")]
    [FactoryResponseHeaderActionFilter("X-App", "ContactsManager", 1)]
    [SkipFilter]
    public async Task<IActionResult> Index(string searchBy, string? searchString,
        string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
    {
        _logger.LogInformation("Index action method of HomeController");
        _logger.LogDebug(
            $"searchBy: {searchBy}, searchString: {searchString}, sortBy: {sortBy}, sortOrder: {sortOrder}");

        ViewBag.SearchFields = new Dictionary<string, string>()
        {
            { nameof(PersonResponse.PersonName), "Person Name" },
            { nameof(PersonResponse.Email), "Email" },
            { nameof(PersonResponse.DateOfBirth), "Date of Birth" },
            { nameof(PersonResponse.Gender), "Gender" },
            { nameof(PersonResponse.CountryID), "Country" },
            { nameof(PersonResponse.Address), "Address" }
        };

        List<PersonResponse> persons = await _personsGetterService.GetFilteredPersons(searchBy, searchString);
        ViewBag.CurrentSearchBy = searchBy;
        ViewBag.CurrentSearchString = searchString;

        List<PersonResponse> sortedPeople = await _personsSorterService.GetSortedPeople(persons, sortBy, sortOrder);
        ViewBag.CurrentSortBy = sortBy;
        ViewBag.CurrentSortOrder = sortOrder.ToString();

        return View(sortedPeople);
    }

    [Route("add")]
    [HttpGet]
    public async Task<IActionResult> CreatePerson()
    {
        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        ViewBag.Countries = countries.Select(temp => new SelectListItem()
        {
            Text = temp.CountryName,
            Value = temp.CountryID.ToString()
        });

        return View();
    }

    [Route("add")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]
    [TypeFilter(typeof(FeatureDisabledResourceFilter), Arguments = new object[] { false })]
    public async Task<IActionResult> Create(PersonAddRequest personRequest)
    {
        //model validation is handled by PersonCreateAndEditPostActionFilter
        await _personsAdderService.AddPerson(personRequest);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Route("edit/{personID}")]
    [TypeFilter(typeof(TokenResultFilter))]
    public async Task<IActionResult> EditPerson(Guid personID)
    {
        PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();

        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        ViewBag.Countries = countries.Select(temp => new SelectListItem()
        {
            Text = temp.CountryName,
            Value = temp.CountryID.ToString()
        }).ToList();

        ViewBag.Errors = ModelState.Values.SelectMany(x => x.Errors).Select(e => e.ErrorMessage).ToList();

        return View("EditPerson", personUpdateRequest);
    }

    [HttpPost]
    [Route("edit/{personID}")]
    [ValidateAntiForgeryToken]
    [TypeFilter(typeof(PersonCreateAndEditPostActionFilter))]
    [TypeFilter(typeof(TokenAuthorizationFilter))]
    public async Task<IActionResult> Edit(
        [FromRoute] Guid personID,
        PersonUpdateRequest personRequest)
    {
        if (personID != personRequest.PersonID)
        {
            return BadRequest("Person ID mismatch.");
        }

        PersonResponse? personResponse =
            await _personsGetterService.GetPersonByPersonID(personRequest.PersonID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        await _personsUpdaterService.UpdatePerson(personRequest);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("delete/{personID}")]
    public async Task<IActionResult> Delete(Guid? personID)
    {
        PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        return View("DeletePerson", personResponse);
    }

    [HttpPost]
    [Route("delete/{personID}")]
    public async Task<IActionResult> Delete(PersonUpdateRequest personUpdateRequest)
    {
        PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personUpdateRequest.PersonID);

        if (personResponse == null)
        {
            return RedirectToAction("Index");
        }

        await _personsDeleterService.DeletePerson(personUpdateRequest.PersonID);

        return RedirectToAction("Index");
    }

    [Route("/PersonsPDF")]
    public async Task<IActionResult> PersonsPDF()
    {
        List<PersonResponse> persons = await _personsGetterService.GetAllPersons();

        return new ViewAsPdf("PersonsPDF", persons, ViewData)
        {
            PageMargins = new Rotativa.AspNetCore.Options.Margins()
            {
                Top = 20,
                Right = 20,
                Bottom = 20,
                Left = 20
            },
            PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape
        };
    }

    [Route("/PersonsCSV")]
    public async Task<IActionResult> PersonsCSV()
    {
        MemoryStream memoryStream = await _personsGetterService.GetPersonsCSV();

        return File(memoryStream, "application/octet-stream", "persons.csv");
    }

    [Route("/PersonsExcel")]
    public async Task<IActionResult> PersonsExcel()
    {
        MemoryStream memoryStream = await _personsGetterService.GetPersonsExcel();

        return File(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "persons.xlsx");
    }
}