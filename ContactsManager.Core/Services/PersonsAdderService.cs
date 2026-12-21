using Entities;
using Microsoft.Extensions.Logging;
using RepositoryContracts;
using Serilog;
using ServiceContracts;
using ServiceContracts.DTO.PersonDTO;
using Services.Helpers;

namespace Services;

public class PersonsAdderService : IPersonsAdderService
{
    private readonly IPersonsRepository _personsRepository;
    private readonly ILogger<PersonsAdderService> _logger;
    private readonly IDiagnosticContext _diagnosticContext;

    public PersonsAdderService(IPersonsRepository personsRepository, ILogger<PersonsAdderService> logger, IDiagnosticContext diagnosticContext)
    {
        _personsRepository = personsRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    public async Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest)
    {
        if (personAddRequest == null)
        {
            throw new ArgumentNullException(nameof(personAddRequest));
        }

        ValidationHelper.ModelValidation(personAddRequest);

        Person person = personAddRequest.ToPerson();

        person.PersonID = Guid.NewGuid();

        await _personsRepository.AddPerson(person);

        return person.ToPersonResponse();
    }
}