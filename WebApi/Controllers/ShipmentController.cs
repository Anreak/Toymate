using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminOrStaff")]
    public class ShipmentController(IShipmentService service) : ODataController
    {
        private readonly IShipmentService _service = service;

        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _service.GetById(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }
    }
}
