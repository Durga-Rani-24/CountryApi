
using Domain;

namespace Infrastructure.Repositories.Countries;

//method definition in the interface for the country repository
public interface ICountryRepository
{
    public void AddCountry(Country country);

    public Country GetCountryById(int id);
    public List<Country> GetCountryAll();
    public void UpdateCountry(Country country);
    public void DeleteCountry(int id);
}
