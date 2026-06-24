using MediatR;
using Microsoft.EntityFrameworkCore;
using ParkMagement.Application.Core;
using ParkMagementApplication.DTOs.ReleaseParkingPlace;
using ParkMagementApplication.Services;
using ParkManagement.Domain.Enums;
using ParkManagement.Domain.Models;

namespace ParkMagementApplication.Commands.ReleaseParkingPlace;

public class ReleaseParkingPlaceRequestHandler(
    IParkManagementRepository<ParkingSlotAssignment> _assignmentRepository,
    IDateTimeProvider _dateTimeProvider) :
    IRequestHandler<ReleaseParkingPlaceRequest, ReleaseParkingPlaceResponse>
{
    public async Task<ReleaseParkingPlaceResponse> Handle(
        ReleaseParkingPlaceRequest request,
        CancellationToken cancellationToken)
    {
        ParkingSlotAssignment activeAssignment = await _assignmentRepository.AsQueryable()
            .Include(a => a.ParkingSlot)
            .FirstOrDefaultAsync(a =>
                a.TimeOut == null &&
                a.Car != null &&
                a.Car.VehicleRegistrationNumber == request.VehicleReg)
            ?? throw new ApplicationException(
                $"Car with registration number {request.VehicleReg} is not currently parked");

        DateTimeOffset timeOut = _dateTimeProvider.UtcNow();

        activeAssignment.TimeOut = timeOut;
        _assignmentRepository.Update(activeAssignment);

        double charge = CalculateCharge(
            activeAssignment.TimeIn,
            timeOut,
            activeAssignment.ParkingSlot?.ParkingPlaceType);

        return new ReleaseParkingPlaceResponse
        {
            Data = new ReleaseParkingPlaceResponseDto
            {
                VehicleReg = request.VehicleReg,
                VehicleCharge = charge,
                TimeIn = activeAssignment.TimeIn,
                TimeOut = timeOut
            }
        };
    }

    private double CalculateCharge(
        DateTimeOffset timeIn,
        DateTimeOffset timeOut,
        ParkingPlaceType? parkingPlaceType)
    {
        double minutes = (timeOut - timeIn).TotalMinutes;
        double rate = GetRate(parkingPlaceType);

        return Math.Round(minutes * rate, 2);
    }

    private double GetRate(ParkingPlaceType? parkingPlaceType)
    {
        return parkingPlaceType switch
        {
            ParkingPlaceType.Small => 0.10,
            ParkingPlaceType.Medium => 0.20,
            ParkingPlaceType.Large => 0.40,
            null => throw new ApplicationException("Parking slot is not assigned"),
            _ => throw new ApplicationException("Unknown parking place type")
        };
    }
}
