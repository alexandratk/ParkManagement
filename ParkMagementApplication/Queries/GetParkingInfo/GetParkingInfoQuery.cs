using MediatR;

namespace ParkMagement.Application.Queries.GetParkingInfo;

public class GetParkingInfoQuery : IRequest<GetParkingInfoResponse>
{
    public Guid ParkId { get; set; }
}
