using Domain;

namespace Infrastructure.Repositories.Countries;

public class CountryRepository : ICountryRepository
{
    private readonly DataContext _context;
    public CountryRepository(DataContext context)
    {
        _context = context;
    }

    public void AddCountry(Country country)
    {
        _context.Countries.Add(country);
        _context.SaveChanges();
    }

    public void DeleteCountry(int id)
    {
        var country = _context.Countries.Find(id);
        if (country != null)
        {
            _context.Countries.Remove(country);
            _context.SaveChanges();
        }
    }

    public List<Country> GetCountryAll()
    {
        return _context.Countries.ToList();
    }

    public Country GetCountryById(int id)
    {
        return _context.Countries.Find(id);
    }

    public void UpdateCountry(Country country)
    {

        _context.Countries.Update(country);
        _context.SaveChanges();

    }
}
