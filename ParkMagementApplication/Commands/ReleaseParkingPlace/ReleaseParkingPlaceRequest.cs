using System.Data;
using MediatR;
using ParkMagementApplication.Core;

namespace ParkMagementApplication.Commands.ReleaseParkingPlace;

public class ReleaseParkingPlaceRequest : IRequest<ReleaseParkingPlaceResponse>, ITransactionalRequest
{
    public required string VehicleReg { get; set; }

    public IsolationLevel IsolationLevel => IsolationLevel.ReadCommitted;
}
