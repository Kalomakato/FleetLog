using FleetLog.Data;
using FleetLog.Data.Enums;
using FleetLog.Data.Models;
using FleetLog.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FleetLog.Tests;

public class DriverVehicleServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly FleetLogDbContext _context;
    private readonly DriverVehicleService _service;

    private static readonly DateTime Day = new(2026, 12, 1);

    private int _vehicleNumber;

    public DriverVehicleServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<FleetLogDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new FleetLogDbContext(options);
        _context.Database.EnsureCreated();

        _service = new DriverVehicleService(_context);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unknown-account")]
    public async Task MissingAccount_ReturnsEmptyList(string userId)
    {
        var driver = await AddDriverAsync("assigned-user");
        await AddAssignmentAsync(driver, Day.AddDays(-1), null);

        var result = await _service.GetCurrentVehiclesAsync(userId, Day);

        Assert.Empty(result);
    }

    [Fact]
    public async Task DriverWithoutAssignments_ReturnsEmptyList()
    {
        await AddDriverAsync("unassigned-user");

        var result = await _service.GetCurrentVehiclesAsync(
            "unassigned-user", Day);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ReturnsOnlySignedInDriversVehicles_WithCorrectDetails()
    {
        var owner = await AddDriverAsync("owner");
        var other = await AddDriverAsync("other");

        var ownAssignment = await AddAssignmentAsync(
            owner, Day.AddDays(-5), null);

        await AddAssignmentAsync(other, Day.AddDays(-5), null);

        var result = await _service.GetCurrentVehiclesAsync("owner", Day);

        var vehicle = Assert.Single(result);

        Assert.Equal(ownAssignment.VehicleId, vehicle.VehicleId);
        Assert.Equal(
            ownAssignment.Vehicle.RegistrationNumber,
            vehicle.RegistrationNumber);
        Assert.Equal("Toyota", vehicle.Make);
        Assert.Equal("Corolla", vehicle.Model);
        Assert.Equal(10000, vehicle.CurrentMileageKm);
        Assert.Equal(Day.AddDays(-5), vehicle.StartDate);
        Assert.Null(vehicle.EndDate);
    }

    [Theory]
    [InlineData(-5, null, true)]
    [InlineData(0, null, true)]
    [InlineData(1, null, false)]
    [InlineData(-5, -1, false)]
    [InlineData(-5, 0, true)]
    [InlineData(0, 0, true)]
    [InlineData(-5, 1, true)]
    public async Task FiltersByAssignmentDates_WithInclusiveEndDate(
        int startOffset,
        int? endOffset,
        bool expectedVisible)
    {
        var driver = await AddDriverAsync("date-user");

        await AddAssignmentAsync(
            driver,
            Day.AddDays(startOffset),
            endOffset.HasValue
                ? Day.AddDays(endOffset.Value)
                : null);

        // A time component must not hide an assignment ending today.
        var result = await _service.GetCurrentVehiclesAsync(
            "date-user", Day.AddHours(18));

        if (expectedVisible)
        {
            Assert.Single(result);
        }
        else
        {
            Assert.Empty(result);
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public async Task InactiveDriverOrVehicle_IsHidden(
        bool driverActive,
        bool vehicleActive)
    {
        var driver = await AddDriverAsync("inactive-user", driverActive);

        await AddAssignmentAsync(
            driver, Day.AddDays(-1), null, vehicleActive);

        var result = await _service.GetCurrentVehiclesAsync(
            "inactive-user", Day);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ResultsAreSortedByRegistrationNumber()
    {
        var driver = await AddDriverAsync("sorted-user");

        await AddAssignmentAsync(
            driver, Day.AddDays(-1), null,
            registration: "CB9002AA");

        await AddAssignmentAsync(
            driver, Day.AddDays(-1), null,
            registration: "CB9001AA");

        var result = await _service.GetCurrentVehiclesAsync(
            "sorted-user", Day);

        Assert.Equal(
            new[] { "CB9001AA", "CB9002AA" },
            result.Select(v => v.RegistrationNumber).ToArray());
    }

    private async Task<Driver> AddDriverAsync(
        string userId,
        bool isActive = true)
    {
        _context.Users.Add(new IdentityUser
        {
            Id = userId,
            UserName = $"{userId}@example.com",
            Email = $"{userId}@example.com"
        });

        var driver = new Driver
        {
            FullName = $"Driver {userId}",
            UserId = userId,
            IsActive = isActive
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return driver;
    }

    private async Task<VehicleAssignment> AddAssignmentAsync(
        Driver driver,
        DateTime startDate,
        DateTime? endDate,
        bool vehicleActive = true,
        string? registration = null)
    {
        _vehicleNumber++;

        var vehicle = new Vehicle
        {
            RegistrationNumber =
                registration ?? $"CB{_vehicleNumber:D4}AA",
            VIN = $"TEST{_vehicleNumber:D13}",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            FuelType = FuelType.Petrol,
            CurrentMileageKm = 10000,
            IsActive = vehicleActive
        };

        var assignment = new VehicleAssignment
        {
            Driver = driver,
            Vehicle = vehicle,
            StartDate = startDate,
            EndDate = endDate
        };

        _context.VehicleAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return assignment;
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}