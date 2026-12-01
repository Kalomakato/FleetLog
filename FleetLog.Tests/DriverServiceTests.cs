using FleetLog.Data;
using FleetLog.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FleetLog.Tests;

public class DriverServiceTests : IDisposable
{
    private const string UserId = "driver-service-test-user";

    private readonly SqliteConnection _connection;
    private readonly FleetLogDbContext _context;
    private readonly DriverService _service;

    public DriverServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<FleetLogDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new FleetLogDbContext(options);
        _context.Database.EnsureCreated();

        _context.Users.Add(new IdentityUser
        {
            Id = UserId,
            UserName = "driver-test@example.com",
            Email = "driver-test@example.com"
        });

        _context.SaveChanges();
        _context.ChangeTracker.Clear();

        _service = new DriverService(_context);
    }

    [Fact]
    public async Task CreateAsync_SavesTrimmedNameAndAccountLink()
    {
        var result = await _service.CreateAsync(
            "  Иван Петров  ", UserId);

        Assert.Equal(DriverCreateResult.Success, result);

        _context.ChangeTracker.Clear();
        var saved = await _context.Drivers.SingleAsync();

        Assert.Equal("Иван Петров", saved.FullName);
        Assert.Equal(UserId, saved.UserId);
        Assert.True(saved.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_RejectsBlankName(string name)
    {
        var result = await _service.CreateAsync(name, UserId);

        Assert.Equal(DriverCreateResult.InvalidName, result);

        _context.ChangeTracker.Clear();
        Assert.Empty(await _context.Drivers.ToListAsync());
    }

    [Fact]
    public async Task CreateAsync_RejectsNameLongerThan100Characters()
    {
        var result = await _service.CreateAsync(
            new string('A', 101), UserId);

        Assert.Equal(DriverCreateResult.InvalidName, result);

        _context.ChangeTracker.Clear();
        Assert.Empty(await _context.Drivers.ToListAsync());
    }

    [Fact]
    public async Task CreateAsync_AcceptsExactly100Characters()
    {
        var name = new string('A', 100);

        var result = await _service.CreateAsync(name, UserId);

        Assert.Equal(DriverCreateResult.Success, result);

        _context.ChangeTracker.Clear();
        var saved = await _context.Drivers.SingleAsync();

        Assert.Equal(name, saved.FullName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("missing-account")]
    public async Task CreateAsync_RejectsMissingAccount(string userId)
    {
        var result = await _service.CreateAsync(
            "Иван Петров", userId);

        Assert.Equal(DriverCreateResult.AccountNotFound, result);

        _context.ChangeTracker.Clear();
        Assert.Empty(await _context.Drivers.ToListAsync());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CreateAsync_RejectsAlreadyLinkedAccount(
        bool existingDriverActive)
    {
        var firstResult = await _service.CreateAsync(
            "Original Driver", UserId);

        Assert.Equal(DriverCreateResult.Success, firstResult);

        var original = await _context.Drivers.SingleAsync();
        original.IsActive = existingDriverActive;
        await _context.SaveChangesAsync();

        var originalId = original.Id;
        _context.ChangeTracker.Clear();

        var result = await _service.CreateAsync(
            "Replacement Driver", UserId);

        Assert.Equal(DriverCreateResult.AccountAlreadyLinked, result);

        _context.ChangeTracker.Clear();
        var saved = await _context.Drivers.SingleAsync();

        Assert.Equal(originalId, saved.Id);
        Assert.Equal("Original Driver", saved.FullName);
        Assert.Equal(UserId, saved.UserId);
        Assert.Equal(existingDriverActive, saved.IsActive);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}