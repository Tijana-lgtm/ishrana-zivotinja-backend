using Exam.App.Services;
using Exam.App.Services.Dtos.Groceries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exam.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GroceryController : ControllerBase
    {
        private readonly IGroceryService _groceryService;

        public GroceryController(IGroceryService groceryService)
        {
            _groceryService = groceryService;
        }

        [Authorize(Roles = "Nutricionista, Negovatelj")]
        [HttpGet]
        public async Task<IActionResult> GetAllTypes([FromQuery] string? name)
        {
            return Ok(await _groceryService.GetAllTypesAsync(name));
        }

        [Authorize(Roles = "Nutricionista")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTypeById(int id)
        {
            return Ok(await _groceryService.GetTypeByIdAsync(id));
        }

        [Authorize(Roles = "Nutricionista")]
        [HttpPost]
        public async Task<IActionResult> CreateType([FromBody] CreateGroceryTypeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _groceryService.CreateTypeAsync(dto);
            return Ok(created);
        }

        [Authorize(Roles = "Nutricionista")]
        [HttpGet("{id}/batches")]
        public async Task<IActionResult> GetBatchesByTypeId(int id)
        {
            return Ok(await _groceryService.GetBatchesByTypeAsync(id));
        }

        [Authorize(Roles = "Nutricionista")]
        [HttpPost("batches")]
        public async Task<IActionResult> CreateBatch([FromBody] CreateGroceryBatchDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _groceryService.AddBatchAsync(dto);
            return Ok(created);
        }

        [Authorize(Roles = "Nutricionista")]
        [HttpGet("permissions")]
        public async Task<IActionResult> GetAllPermissions()
        {
            return Ok(await _groceryService.GetAllPermissionsAsync());
        }

        [Authorize(Roles = "Nutricionista")]
        [HttpPost("permissions")]
        public async Task<IActionResult> CreatePermission([FromBody] CreateGroceryPermissionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _groceryService.AddPermissionAsync(dto);
            return Ok(created);
        }

        [Authorize(Roles = "Negovatelj")]
        [HttpGet("{id}/available-batches")]
        public async Task<IActionResult> GetAvailableBatches(int id, [FromQuery] double amount)
        {
            return Ok(await _groceryService.GetAvailableBatchesAsync(id, amount));
        }

        [Authorize(Roles = "Negovatelj")]
        [HttpGet("{id}/cages")]
        public async Task<IActionResult> GetCagesByGroceryType(int id)
        {
            return Ok(await _groceryService.GetCagesByGroceryTypeAsync(id));
        }

        [Authorize(Roles = "Negovatelj")]
        [HttpPost("place")]
        public async Task<IActionResult> PlaceBatches([FromBody] PlaceBatchesDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(await _groceryService.PlaceBatchesAsync(dto));
        }
    }
}