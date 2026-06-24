using MediatR;
using Microsoft.EntityFrameworkCore;
using ParkMagement.Application.Core;
using ParkMagement.Application.DTOs.TakeParkingPlace;
using ParkMagementApplication.DTOs.TakeParkingPlace;
using ParkMagementApplication.Services;
using ParkManagement.Domain.Enums;
using ParkManagement.Domain.Models;

namespace ParkMagementApplication.Commands.TakeParkingPlace;

public class TakeParkingPlaceCommandHandler(
    IParkManagementRepository<ParkingSlot> _parkingSlotsRepository,
    IParkManagementRepository<Car> _carsRepository,
    IParkManagementRepository<ParkingSlotAssignment> _assignmentRepository,
    IDateTimeProvider _dateTimeProvider) :
    IRequestHandler<TakeParkingPlaceCommand, TakeParkingPlaceResponse>
{
    public async Task<TakeParkingPlaceResponse> Handle(
        TakeParkingPlaceCommand request,
        CancellationToken cancellationToken)
    {
        Guid carId = await GetOrCreateCarAsync(request, cancellationToken);
        ParkingSlot availableSlot = await GetAvailableSlotAsync(request.ParkId, request.VehicleType, cancellationToken);
        await TakeSlotAsync(availableSlot, carId, cancellationToken);

        return new TakeParkingPlaceResponse
        {
            Data = new TakeParkingPlaceResponseDto
            {
                SpaceNumber = availableSlot.SpaceNumber,
                VehicleReg = request.VehicleReg
            }
        };
    }

    private async Task<Guid> GetOrCreateCarAsync(
        TakeParkingPlaceCommand request,
        CancellationToken cancellationToken)
    {
        CarParkInfoDto? carParkInfo = await _carsRepository.AsQueryable()
            .Where(car => car.VehicleRegistrationNumber == request.VehicleReg)
            .Select(car => new CarParkInfoDto
            {
                CarId = car.Id,
                IsParked = car.ParkingSlotAssignments.Any(x => x.TimeOut == null),
                VehicleRegistrationNumber = car.VehicleRegistrationNumber
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (carParkInfo?.IsParked == true)
        {
            throw new ApplicationException($"Current car with registration number {carParkInfo.VehicleRegistrationNumber} is already parked");
        }

        return carParkInfo?.CarId ?? (await _carsRepository.Create(car =>
        {
            car.VehicleRegistrationNumber = request.VehicleReg;
        }, cancellationToken)).Id;
    }

    private async Task<ParkingSlot> GetAvailableSlotAsync(
        Guid parkId,
        ParkingPlaceType requiredSlotType,
        CancellationToken cancellationToken)
    {
        ParkingSlot? slot = await _parkingSlotsRepository.AsQueryable()
            .Where(slot => slot.ParkingPlaceType == requiredSlotType
                && slot.ParkId == parkId
                && !slot.ParkingSlotAssignments.Any(a => a.TimeOut == null))
            .OrderBy(slot => slot.SpaceNumber)
            .FirstOrDefaultAsync(cancellationToken);

        return slot ?? throw new ApplicationException(
            "No free slots currently available. Try again later");
    }

    private async Task TakeSlotAsync(ParkingSlot slot, Guid carId, CancellationToken cancellationToken)
    {
        await _assignmentRepository.Create(a =>
        {
            a.CarId = carId;
            a.ParkingSlotId = slot.Id;
            a.TimeIn = _dateTimeProvider.UtcNow();
        }, cancellationToken);
    }
}
