using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanIn.Business.Interface;
using PlanIn.DataAccess.EF.Contexts;
using PlanIn.Entities.Entity;

namespace PlanIn.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountriesController : ControllerBase
{
    private readonly ICountriesService _countriesService;

    public CountriesController(ICountriesService countriesService)
    {
        _countriesService = countriesService;
    }

    [HttpGet("getCountry")]
    public async Task<ActionResult<IEnumerable<Country>>> GetCountry()
    {
        var countries = await _countriesService.GetCountryAsync();
        return Ok(countries);
    }

    [HttpGet("getCitiesByCountryId/{countryId:int}")]
    public async Task<ActionResult<IEnumerable<City>>> GetCitiesByCountryId(int countryId)
    {
        var cities = await _countriesService.GetCitiesByCountryIdAsync(countryId);

        if (cities == null || cities.Count == 0)
        {
            return NotFound($"Country not found with id {countryId}.");
        }

        return Ok(cities);
    }
}