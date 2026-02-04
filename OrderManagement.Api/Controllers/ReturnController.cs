using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;

namespace OrderManagementSystemApi.Api.Controllers
{ 

    
        [ApiController]
        [Route("api/[controller]")]
        public class ReturnController : ControllerBase
        {
            private readonly IReturnService _returnService;

            public ReturnController(IReturnService returnService)
            {
                _returnService = returnService;
            }

            /// <summary>
            /// Raise a return request (Customer).
            /// </summary>
            [HttpPost]
            [ProducesResponseType(typeof(ReturnRequestDto), 201)]
            [ProducesResponseType(400)]
            public async Task<IActionResult> RaiseReturn([FromBody] ReturnRequestDto dto)
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var result = await _returnService.RaiseReturnRequestAsync(dto);
                return CreatedAtAction(nameof(GetReturnById), new { id = result.Id }, result);
            }

            /// <summary>
            /// Process a return request (Admin).
            /// </summary>
            [HttpPatch("{id}/process")]
            [ProducesResponseType(200)]
            [ProducesResponseType(404)]
            public async Task<IActionResult> ProcessReturn(int id)
            {
                var success = await _returnService.ProcessReturnAsync(id);
                if (!success) return NotFound();

                return Ok(new { Message = "Return processed and refund issued" });
            }

            /// <summary>
            /// Get return request by ID.
            /// </summary>
            [HttpGet("{id}")]
            [ProducesResponseType(typeof(ReturnRequestDto), 200)]
            [ProducesResponseType(404)]
            public async Task<IActionResult> GetReturnById(int id)
            {
                var request = await _returnService.GetReturnByIdAsync(id);
                if (request == null) return NotFound();

                return Ok(request);
            }

            /// <summary>
            /// Get all return requests (Admin).
            /// </summary>
            [HttpGet]
            [ProducesResponseType(typeof(IEnumerable<ReturnRequestDto>), 200)]
            public async Task<IActionResult> GetAllReturns()
            {
                var requests = await _returnService.GetAllReturnsAsync();
                return Ok(requests);
            }

            /// <summary>
            /// Get customer’s return requests.
            /// </summary>
            [HttpGet("customer/{customerId}")]
            [ProducesResponseType(typeof(IEnumerable<ReturnRequestDto>), 200)]
            public async Task<IActionResult> GetCustomerReturns(int customerId)
            {
                var requests = await _returnService.GetReturnsByCustomerAsync(customerId);
                return Ok(requests);
            }
        }
    

}
