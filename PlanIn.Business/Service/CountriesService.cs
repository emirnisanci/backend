using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.Entity;

namespace PlanIn.Business.Service;

public class CountriesService :ICountriesService
{
    private readonly BaseContext _context;

    public CountriesService(BaseContext context)
    {
        _context = context;
    }

    
    public async Task<List<Country>> GetCountryAsync()
    {
        return await _context.Countries
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<List<City>> GetCitiesByCountryIdAsync(int countryId)
    {
        var exists = await _context.Countries
            .AsNoTracking()
            .AnyAsync(c => c.Id == countryId);

        if (!exists)
        {
            return new List<City>(); // boş döner, controller bunu kontrol edebilir
        }

        return await _context.Cities
            .AsNoTracking()
            .Where(c => c.CountryId == countryId)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}