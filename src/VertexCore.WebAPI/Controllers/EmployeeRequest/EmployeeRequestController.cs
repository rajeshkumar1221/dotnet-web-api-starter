using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VertexCore.Application.Commands.EmployeeRequest;
using VertexCore.WebAPI.Extensions;

namespace VertexCore.WebAPI.Controllers.EmployeeRequest
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class EmployeeRequestController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeeRequestController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("newservicerequest")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> NewServiceRequest([FromBody] CreateNewEmployeeRequestCommand command)
        {
            var result = await _mediator.Send(command);
            return result.ToActionResult();
        }
    }
}
