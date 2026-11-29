using System.Data;
using FleetLog.Data;
using FleetLog.Data.Enums;
using FleetLog.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FleetLog.Services;

public static class DevelopmentDemoSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        if (!environment.IsDevelopment() ||
            !configuration.GetValue<bool>("DevelopmentDemo:Enabled"))
        {
            return;
        }

        var password = configuration["DevelopmentDemo:Password"];

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Configure DevelopmentDemo:Password using user secrets.");
        }

        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<FleetLogDbContext>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        await using var transaction = await context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var firstDriver = await GetOrCreateDriverAsync(
            context, userManager,
            "fleetlog-demo-driver-1",
            "demo.driver1@example.com",
            "Иван Петров",
            password);

        var secondDriver = await GetOrCreateDriverAsync(
            context, userManager,
            "fleetlog-demo-driver-2",
            "demo.driver2@example.com",
            "Мария Иванова",
            password);

        await GetOrCreateDriverAsync(
            context, userManager,
            "fleetlog-demo-driver-3",
            "demo.driver3@example.com",
            "Георги Димитров",
            password);

        var today = DateTime.Today;

        for (var number = 1; number <= 12; number++)
        {
            var vin = $"DEMOFLEET{number:D8}";
            var registration = $"CB80{number:D2}TT";

            // An existing demo vehicle keeps its dates, history,
            // assignments and any later user edits.
            if (await context.Vehicles.AnyAsync(v => v.VIN == vin))
            {
                continue;
            }

            if (await context.Vehicles.AnyAsync(
                    v => v.RegistrationNumber == registration))
            {
                throw new InvalidOperationException(
                    $"Demo registration {registration} is already in use.");
            }

            var mileage = 30000 + number * 1000;

            var vehicle = new Vehicle
            {
                RegistrationNumber = registration,
                VIN = vin,
                Make = number % 2 == 0 ? "Skoda" : "Toyota",
                Model = number % 2 == 0 ? "Octavia" : "Corolla",
                Year = 2020 + number % 4,
                FuelType = number % 2 == 0
                    ? FuelType.Diesel
                    : FuelType.Petrol,
                CurrentMileageKm = mileage,
                IsActive = number != 12
            };

            vehicle.FuelEntries.Add(new FuelEntry
            {
                Date = today.AddDays(-3),
                Litres = 35m,
                TotalCost = 95m,
                MileageKm = mileage
            });

            vehicle.Repairs.Add(new Repair
            {
                Date = today.AddDays(-10),
                Description = "Демонстрационна смяна на масло и филтри",
                TotalCost = 180m,
                MileageKm = mileage - 500,
                ServiceCentre = "Демо сервиз"
            });

            if (number == 1 || number == 2)
            {
                vehicle.VehicleAssignments.Add(new VehicleAssignment
                {
                    DriverId = number == 1
                        ? firstDriver.Id
                        : secondDriver.Id,
                    StartDate = today.AddDays(-14)
                });
            }
            else if (number == 3)
            {
                vehicle.VehicleAssignments.Add(new VehicleAssignment
                {
                    DriverId = firstDriver.Id,
                    StartDate = today.AddDays(-30),
                    EndDate = today.AddDays(-15)
                });
            }

            context.Vehicles.Add(vehicle);
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task<Driver> GetOrCreateDriverAsync(
        FleetLogDbContext context,
        UserManager<IdentityUser> userManager,
        string userId,
        string email,
        string fullName,
        string password)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user is null)
        {
            // Do not attach demo profiles to unrelated existing accounts.
            if (await userManager.FindByEmailAsync(email) is not null ||
                await userManager.FindByNameAsync(email) is not null)
            {
                throw new InvalidOperationException(
                    $"The demo account address {email} is already in use.");
            }

            user = new IdentityUser
            {
                Id = userId,
                UserName = email,
                Email = email
            };

            EnsureSucceeded(
                await userManager.CreateAsync(user, password),
                "Could not create a demo account");
        }
        else if (!await userManager.CheckPasswordAsync(user, password))
        {
            throw new InvalidOperationException(
                "The configured demo password does not match an existing " +
                "demo account. Seeding does not reset passwords.");
        }

        var roles = await userManager.GetRolesAsync(user);

        if (roles.Any(role => role != RoleNames.User))
        {
            throw new InvalidOperationException(
                "Demo driver accounts must have only the User role.");
        }

        if (!roles.Contains(RoleNames.User))
        {
            EnsureSucceeded(
                await userManager.AddToRoleAsync(user, RoleNames.User),
                "Could not assign the demo User role");
        }

        var driver = await context.Drivers
            .SingleOrDefaultAsync(d => d.UserId == user.Id);

        if (driver is not null)
        {
            return driver;
        }

        driver = new Driver
        {
            FullName = fullName,
            UserId = user.Id,
            IsActive = true
        };

        context.Drivers.Add(driver);
        await context.SaveChangesAsync();

        return driver;
    }

    private static void EnsureSucceeded(
        IdentityResult result,
        string message)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                message + ": " +
                string.Join("; ", result.Errors.Select(e => e.Code)));
        }
    }
}