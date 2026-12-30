using AcadmyCourses.IDentity.Api.Controllers;
using FarahProject.Application.contracts.services;
using FarahProject.Application.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FarahProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RateController : BaseApiController
    {
        private readonly IRateService _rateService;
        public RateController(IRateService _rateService)
        {
            this._rateService = _rateService;
        }

        [HttpPost("AddRateOfProduct")]
        public async Task<IActionResult> AddRateAsync(AddRateDto data)
        {
            var result = await _rateService.AddNewReview(data);
            return HandleResult(result);
        }
    }
}
