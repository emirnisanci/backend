using PlanIn.Entities.Entity;

namespace PlanIn.Business.Interface;

public interface ICountriesService
{
    Task<List<Country>> GetCountryAsync();
    Task<List<City>> GetCitiesByCountryIdAsync(int countryId);
}