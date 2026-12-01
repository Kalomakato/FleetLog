using FleetLog.Data;
using FleetLog.Data.Enums;
using FleetLog.Data.Models;
using FleetLog.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FleetLog.Tests;

public class FuelEntryServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly FleetLogDbContext _context;
    private readonly FuelEntryService _service;
    private readonly int _vehicleId;

    private const int CurrentMileage = 10000;

    public FuelEntryServiceTests()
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

        _service = new FuelEntryService(_context);
    }

    [Fact]
    public async Task MissingVehicle_DoesNotSaveOrChangeMileage()
    {
        var result = await _service.CreateAsync(
            vehicleId: _vehicleId + 1000,
            date: DateTime.Today,
            litres: 20m,
            totalCost: 50m,
            mileageKm: CurrentMileage + 1);

        Assert.False(result.VehicleFound);

        await AssertNoChangesAsync();
    }

    [Theory]
    [InlineData(0, 9999, false, true)]
    [InlineData(1, 10001, true, false)]
    [InlineData(1, 9999, true, true)]
    public async Task InvalidSubmission_DoesNotSaveOrChangeMileage(
        int daysAhead,
        int mileage,
        bool expectedFutureDate,
        bool expectedMileageTooLow)
    {
        var result = await _service.CreateAsync(
            vehicleId: _vehicleId,
            date: DateTime.Today.AddDays(daysAhead),
            litres: 20m,
            totalCost: 50m,
            mileageKm: mileage);

        Assert.True(result.VehicleFound);
        Assert.Equal(expectedFutureDate, result.FutureDate);
        Assert.Equal(expectedMileageTooLow, result.MileageTooLow);

        await AssertNoChangesAsync();
    }

    [Theory]
    [InlineData(10000)]
    [InlineData(10001)]
    public async Task EqualOrHigherMileage_SavesEntryAndUpdatesVehicle(
        int mileage)
    {
        var date = DateTime.Today.AddHours(12);

        var result = await _service.CreateAsync(
            vehicleId: _vehicleId,
            date: date,
            litres: 20.5m,
            totalCost: 55.25m,
            mileageKm: mileage);

        Assert.True(result.VehicleFound);
        Assert.False(result.FutureDate);
        Assert.False(result.MileageTooLow);

        _context.ChangeTracker.Clear();

        var entry = await _context.FuelEntries.SingleAsync();

        Assert.Equal(_vehicleId, entry.VehicleId);
        Assert.Equal(date.Date, entry.Date);
        Assert.Equal(20.5m, entry.Litres);
        Assert.Equal(55.25m, entry.TotalCost);
        Assert.Equal(mileage, entry.MileageKm);

        var vehicle = await _context.Vehicles.SingleAsync();
        Assert.Equal(mileage, vehicle.CurrentMileageKm);
    }

    private async Task AssertNoChangesAsync()
    {
        _context.ChangeTracker.Clear();

        Assert.Empty(await _context.FuelEntries.ToListAsync());

        var vehicle = await _context.Vehicles.SingleAsync();
        Assert.Equal(CurrentMileage, vehicle.CurrentMileageKm);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}