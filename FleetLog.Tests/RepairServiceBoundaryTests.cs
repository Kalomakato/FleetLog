using FleetLog.Data;
using FleetLog.Data.Enums;
using FleetLog.Data.Models;
using FleetLog.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FleetLog.Tests;

public class RepairServiceBoundaryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly FleetLogDbContext _context;
    private readonly RepairService _service;
    private readonly int _vehicleId;

    private const int CurrentMileage = 10000;

    public RepairServiceBoundaryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<FleetLogDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new FleetLogDbContext(options);
        _context.Database.EnsureCreated();

        var vehicle = new Vehicle
        {
            RegistrationNumber = "CB1111AA",
            VIN = "TEST0000000000001",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            FuelType = FuelType.Petrol,
            CurrentMileageKm = CurrentMileage,
            IsActive = true
        };

        _context.Vehicles.Add(vehicle);
        _context.SaveChanges();

        _vehicleId = vehicle.Id;
        _context.ChangeTracker.Clear();

        _service = new RepairService(_context);
    }

    [Fact]
    public async Task MissingVehicle_DoesNotSaveOrChangeMileage()
    {
        var result = await _service.CreateAsync(
            vehicleId: _vehicleId + 1000,
            date: DateTime.Today,
            description: "Смяна на масло",
            totalCost: 150m,
            mileageKm: CurrentMileage + 1,
            serviceCentre: null);

        Assert.False(result.VehicleFound);

        await AssertNoChangesAsync();
    }

    [Fact]
    public async Task MileageOneBelowCurrent_DoesNotSaveOrChangeMileage()
    {
        var result = await _service.CreateAsync(
            vehicleId: _vehicleId,
            date: DateTime.Today,
            description: "Смяна на масло",
            totalCost: 150m,
            mileageKm: CurrentMileage - 1,
            serviceCentre: null);

        Assert.True(result.VehicleFound);
        Assert.False(result.FutureDate);
        Assert.True(result.MileageTooLow);

        await AssertNoChangesAsync();
    }

    [Theory]
    [InlineData(10000)]
    [InlineData(10001)]
    public async Task EqualOrHigherMileage_SavesTrimmedRepair(
        int mileage)
    {
        var date = DateTime.Today.AddHours(12);

        var result = await _service.CreateAsync(
            vehicleId: _vehicleId,
            date: date,
            description: "  Смяна на масло  ",
            totalCost: 150.25m,
            mileageKm: mileage,
            serviceCentre: "  Тестов сервиз  ");

        Assert.True(result.VehicleFound);
        Assert.False(result.FutureDate);
        Assert.False(result.MileageTooLow);

        _context.ChangeTracker.Clear();

        var repair = await _context.Repairs.SingleAsync();

        Assert.Equal(_vehicleId, repair.VehicleId);
        Assert.Equal(date.Date, repair.Date);
        Assert.Equal("Смяна на масло", repair.Description);
        Assert.Equal("Тестов сервиз", repair.ServiceCentre);
        Assert.Equal(150.25m, repair.TotalCost);
        Assert.Equal(mileage, repair.MileageKm);

        var vehicle = await _context.Vehicles.SingleAsync();
        Assert.Equal(mileage, vehicle.CurrentMileageKm);
    }

    private async Task AssertNoChangesAsync()
    {
        _context.ChangeTracker.Clear();

        Assert.Empty(await _context.Repairs.ToListAsync());

        var vehicle = await _context.Vehicles.SingleAsync();
        Assert.Equal(CurrentMileage, vehicle.CurrentMileageKm);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}