namespace ServiceContracts.DTO.CountryDTO;

/// <summary>
/// DTO class that is used as return type for most of CountriesService methods
/// </summary>
public class CountryResponse
{
    public Guid CountryID { get; set; }
    public required string CountryName { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj == null)
        {
            return false;
        }

        if (obj.GetType() != typeof(CountryResponse))
        {
            return false;
        }
        
        CountryResponse country_to_compare = (CountryResponse)obj;
        return this.CountryID == country_to_compare.CountryID && this.CountryName == country_to_compare.CountryName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CountryID, CountryName);
    }
}