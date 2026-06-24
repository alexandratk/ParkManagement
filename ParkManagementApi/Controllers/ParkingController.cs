using MediatR;
using Microsoft.AspNetCore.Mvc;
using ParkMagement.Application.Queries.GetParkingInfo;
using ParkMagementApplication.Commands.ReleaseParkingPlace;
using ParkMagementApplication.Commands.TakeParkingPlace;

namespace ParkManagement.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ParkingController(IMediator _mediator) : ControllerBase
{
    [HttpGet]
    public Task<GetParkingInfoResponse> GetParkingInfoResponse([FromQuery] GetParkingInfoQuery request) => _mediator.Send(request);

    [HttpPost]
    public Task<TakeParkingPlaceResponse> TakeParkingPlace([FromBody] TakeParkingPlaceCommand request) => _mediator.Send(request);

    [HttpPost("exit")]
    public Task<ReleaseParkingPlaceResponse> ReleaseParkingPlace([FromBody] ReleaseParkingPlaceRequest request) => _mediator.Send(request);
}
