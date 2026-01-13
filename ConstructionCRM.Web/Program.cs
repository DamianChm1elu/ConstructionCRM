using Microsoft.EntityFrameworkCore;
using ConstructionCRM.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers(); // Enable API Controllers

// Konfiguracja bazy danych (współdzielona z Desktop App)
// Konfiguracja bazy danych (współdzielona z Desktop App)
// Ścieżka do pliku bazy w AppData (tak jak w ConstructionContext.cs)
string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
string dbPath = Path.Combine(appDataPath, "ConstructionCRM", "construction_crm_new.db");

builder.Services.AddDbContext<ConstructionContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.Cookie.Name = "ConstructionCRM.CustomerAuth";
        options.LoginPath = "/Account/Login";
    });

var app = builder.Build();

// Seedowanie danych testowych (Klient)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ConstructionContext>();
    // Upewnij się, że baza istnieje (w desktop app jest tworzona, ale tutaj też warto sprawdzić)
    // context.Database.EnsureCreated(); // Współdzielona baza, nie ruszamy schematu
    
    var testEmail = "jan@klient.pl";
    if (!context.Customers.Any(c => c.Email == testEmail))
    {
        var testCustomer = new ConstructionCRM.Models.Customer
        {
            FirstName = "Jan",
            LastName = "Kowalski",
            CompanyName = "Kowalski Bud-System",
            Email = testEmail,
            Phone = "500-123-456",
            Address = "ul. Testowa 1",
            City = "Warszawa",
            PostalCode = "00-123",
            CustomerType = "Business",
            PortalAccessEnabled = true,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("start123"),
            CreatedDate = DateTime.Now
        };
        context.Customers.Add(testCustomer);
        
        var testOrder = new ConstructionCRM.Models.Order
        {
            OrderNumber = "ZAM/2025/001",
            Customer = testCustomer,
            Status = ConstructionCRM.Models.OrderStatus.InProduction,
            OrderDate = DateTime.Now.AddDays(-5),
            TotalAmount = 15000m,
            WindowType = "PCV Premium",
            Measurements = "150x150, 200x200",
            InstallationDate = DateTime.Now.AddDays(10),
            Notes = "Montaż na piętrze"
        };
        context.Orders.Add(testOrder);
        context.SaveChanges();
    }

    // Dodatkowy użytkownik testowy (damchm)
    var testEmail2 = "damchm@gmail.com";
    if (!context.Customers.Any(c => c.Email == testEmail2))
    {
        var testCustomer2 = new ConstructionCRM.Models.Customer
        {
            FirstName = "Damian",
            LastName = "Chmielewski",
            CompanyName = "DamianBud",
            Email = testEmail2,
            Phone = "600-999-888",
            Address = "ul. Słoneczna 5",
            City = "Gdańsk",
            PostalCode = "80-001",
            CustomerType = "Individual",
            PortalAccessEnabled = true,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("damchm001"),
            CreatedDate = DateTime.Now
        };
        context.Customers.Add(testCustomer2);

        var testOrder2 = new ConstructionCRM.Models.Order
        {
            OrderNumber = "ZAM/2025/005",
            Customer = testCustomer2,
            Status = ConstructionCRM.Models.OrderStatus.InstallationScheduled,
            OrderDate = DateTime.Now.AddDays(-2),
            TotalAmount = 4500m,
            WindowType = "Drzwi Zewnętrzne",
            Measurements = "90x200",
            InstallationDate = DateTime.Now.AddDays(5),
            Notes = "Montaż w piątek"
        };
        context.Orders.Add(testOrder2);
        context.SaveChanges();
    }

    // Dodatkowy pojazd testowy (GPS)
    if (!context.Vehicles.Any(v => v.RegistrationNumber == "FORD-001"))
    {
        context.Vehicles.Add(new ConstructionCRM.Models.Vehicle
        {
            RegistrationNumber = "FORD-001",
            Make = "Ford",
            Model = "Transit",
            Year = 2022,
            VehicleType = "Van",
            FuelType = "Diesel",
            FuelConsumption = 10.5m,
            RegistrationDate = DateTime.Now.AddYears(-2),
            Status = "Active",
            Notes = "Test GPS Unit"
        });
        context.SaveChanges();
    }

    // Seed Initial GPS Data
    var gpsVehicle = context.Vehicles.FirstOrDefault(v => v.RegistrationNumber == "FORD-001");
    if (gpsVehicle != null && !context.VehicleGPSData.Any(g => g.VehicleId == gpsVehicle.Id))
    {
         context.VehicleGPSData.Add(new ConstructionCRM.Models.VehicleGPSData
         {
             VehicleId = gpsVehicle.Id,
             Latitude = 52.235m,
             Longitude = 21.015m,
             Speed = 45,
             Timestamp = DateTime.Now,
             FuelLevel = 75,
             Odometer = 12050
         });
         context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Enable WAL Mode for SQLite Concurrency
ConstructionCRM.Data.ConstructionContext.EnableWalMode();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers(); // Map API Controllers

app.Run();
