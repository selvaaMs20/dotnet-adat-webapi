using ADAT.Application.Repository.Definitions;
using Microsoft.AspNetCore.Mvc;

namespace ADAT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DateTimeConverterController : ControllerBase
    {
        private readonly IDateTimeConverterRepository _dateTimeConverterRepository;

        public DateTimeConverterController(IDateTimeConverterRepository dateTimeConverterRepository)
        {
            _dateTimeConverterRepository = dateTimeConverterRepository;
        }

        [HttpPost("ConvertLocalTimeToUTC")]
        public IActionResult ConvertLocalTimeToUTC(DateTime? localTime, string timeZone)
        {
            var response =  _dateTimeConverterRepository.ConvertLocalTimeToUTC(localTime, timeZone);
            return Ok(response);
        }
        [HttpPost("ConvertUtcToLocal")]
        public IActionResult ConvertUtcToLocal(DateTime? utcTime, string timeZone)
        {
            var response =  _dateTimeConverterRepository.ConvertUtcToLocal(utcTime, timeZone);
            return Ok(response);
        }
    }
}
