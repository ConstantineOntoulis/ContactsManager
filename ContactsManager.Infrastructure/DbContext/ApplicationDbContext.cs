using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Entities;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Person> Persons { get; set; }
    public virtual DbSet<Country> Countries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>().ToTable("Countries");

        modelBuilder.Entity<Person>().ToTable("Persons", table =>
        {
            table.HasCheckConstraint("CHK_TIN", "len([TaxIdentificationNumber]) = 8");
        });

        //seed database tables from external json files
        string countriesJson = System.IO.File.ReadAllText("countries.json");
        string personsJson = System.IO.File.ReadAllText("persons.json");

        List<Country> countries = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(countriesJson)
                                  ?? throw new InvalidDataException("Country seed data cannot be null");

        List<Person> persons = System.Text.Json.JsonSerializer.Deserialize<List<Person>>(personsJson)
                               ?? throw new InvalidDataException("Person seed data cannot be null");

        foreach (Country country in countries)
        {
            modelBuilder.Entity<Country>().HasData(country);
        }

        foreach (Person person in persons)
        {
            modelBuilder.Entity<Person>().HasData(person);
        }

        modelBuilder.Entity<Person>().Property(temp => temp.TIN)
            .HasColumnName("TaxIdentificationNumber")
            .HasColumnType("varchar(8)")
            .HasDefaultValue("ABC12345");
    }

    public List<Person> sp_GetAllPersons()
    {
        return Persons.FromSqlRaw("EXECUTE [dbo].[GetAllPersons]").ToList();
    }

    public int sp_AddPerson(Person person)
    {
        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@PersonID", person.PersonID),
            new SqlParameter("@Email", person.Email),
            new SqlParameter("@DateOfBirth", person.DateOfBirth),
            new SqlParameter("@Gender", person.Gender),
            new SqlParameter("@CountryID", person.CountryID),
            new SqlParameter("@Address", person.Address),
            new SqlParameter("@ReceiveNewsLetters", person.ReceiveNewsLetters)
        };

        return Database.ExecuteSqlRaw(
            "EXECUTE [dbo].[AddPerson] @PersonID, @PersonName, @DateOfBirth, @Gender, @CountryID, @Address, @ReceiveNewsLetters", parameters);
    }

    public int sp_UpdatePerson(Person person)
    {
        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@PersonID", person.PersonID),
            new SqlParameter("@PersonName", person.PersonName),
            new SqlParameter("@Email", person.Email),
            new SqlParameter("@DateOfBirth", person.DateOfBirth),
            new SqlParameter("@Gender", person.Gender),
            new SqlParameter("@CountryID", person.CountryID),
            new SqlParameter("@Address", person.Address),
            new SqlParameter("@ReceiveNewsLetters", person.ReceiveNewsLetters)
        };

        return Database.ExecuteSqlRaw("EXECUTE [dbo].[UpdatePerson] @PersonID, @PersonName, @Email, @DateOfBirth, @Gender, @CountryID, @Address, @ReceiveNewsLetters", parameters);
    }

    public void sp_DeletePerson(Guid personID)
    {
        SqlParameter[] parameters = new SqlParameter[]
        {
            new SqlParameter("@PersonID", personID),
        };

        Database.ExecuteSqlRaw("EXECUTE [dbo].[DeletePerson] @PersonID", parameters);
    }
}