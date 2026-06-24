using MediatR;
using Microsoft.EntityFrameworkCore;
using ParkMagement.Application.Core;
using ParkMagement.Application.DTOs.GetParkingInfo;
using ParkManagement.Domain.Models;

namespace ParkMagement.Application.Queries.GetParkingInfo;

public class GetParkingInfoQueryHandler(IParkManagementRepository<ParkingSlot> _parkSlotsRepository)
    : IRequestHandler<GetParkingInfoQuery, GetParkingInfoResponse>
{
    public async Task<GetParkingInfoResponse> Handle(GetParkingInfoQuery request, CancellationToken cancellationToken)
    {
        List<bool> occupiedStatusBySlot = await _parkSlotsRepository.AsQueryable()
            .Where(x => x.ParkId == request.ParkId)
            .Select(x => x.ParkingSlotAssignments.Any(a => a.TimeOut == null))
            .ToListAsync(cancellationToken);

        int availableSpaces = occupiedStatusBySlot.Count(x => !x);
        GetParkingInfoResponseDto response = new()
        {
            AvailableSpaces = availableSpaces,
            OccupiedSpaces = occupiedStatusBySlot.Count - availableSpaces
        };

        return new() { Data = response };
    }
}
