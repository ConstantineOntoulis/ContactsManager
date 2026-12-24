using ContactsManager.Core.Domain.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Entities;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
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
}