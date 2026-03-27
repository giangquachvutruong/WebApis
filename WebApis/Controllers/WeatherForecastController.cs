using Microsoft.AspNetCore.Mvc;
using WebApis.Interfaces.File;
using WebApis.Repositories.Entity;

namespace WebApis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(FileService fileEntityService, IFileService fileService) : ControllerBase
    {
        private readonly FileService _fileEntityService = fileEntityService;
        private readonly IFileService _fileService = fileService;

        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IEnumerable<WeatherForecast>> GetAsync()
        {
            int id = 1;
            //Dapper
            var file = await _fileService.GetByIdAsync(id);

            //Entity
            var fileEntity = await _fileEntityService.GetByIdAsync(id);

            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
