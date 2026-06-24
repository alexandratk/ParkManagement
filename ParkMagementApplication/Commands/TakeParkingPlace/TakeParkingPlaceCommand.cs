using System.Data;
using MediatR;
using ParkMagementApplication.Core;
using ParkManagement.Domain.Enums;

namespace ParkMagementApplication.Commands.TakeParkingPlace;

public class TakeParkingPlaceCommand : IRequest<TakeParkingPlaceResponse>, ITransactionalRequest
{
    public required Guid ParkId { get; set; }

    public required string VehicleReg { get; set; }

    public required ParkingPlaceType VehicleType { get; set; }

    public IsolationLevel IsolationLevel => IsolationLevel.Serializable;
}
