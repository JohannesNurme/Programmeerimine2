using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                var random = new Random();

                var firstNames = new[] { "Kati", "Mati", "Jaan", "Mari", "Karl", "Anni", "Peeter", "Eva", "Kristjan", "Laura" };
                var lastNames = new[] { "Tamm", "Kask", "Saar", "Sepp", "Mägi", "Kukk", "Rebane", "Koppel", "Ilves", "Lepik" };

                // Tagame proovimiseks ühe administraatori ja ühe tavakasutaja.
                if (!context.SystemUsers.Any(x => x.Email == "admin@kooliprojekt.ee"))
                    context.SystemUsers.Add(new SystemUser { FirstName = "Admin", LastName = "Kasutaja", Email = "admin@kooliprojekt.ee", IsAdmin = true, PasswordHash = Security.PasswordHelper.HashPassword("Admin123!") });
                if (!context.SystemUsers.Any(x => x.Email == "user@kooliprojekt.ee"))
                    context.SystemUsers.Add(new SystemUser { FirstName = "Tavakasutaja", LastName = "Kasutaja", Email = "user@kooliprojekt.ee", IsAdmin = false, PasswordHash = Security.PasswordHelper.HashPassword("User123!") });
                context.SaveChanges();

                // 1. KLIENDID (Customers)
                if (!context.Customers.Any()) for (int i = 1; i <= 35; i++)
                {
                    var fName = firstNames[random.Next(firstNames.Length)];
                    var lName = lastNames[random.Next(lastNames.Length)];

                    context.Customers.Add(new Customer
                    {
                        FirstName = fName,
                        LastName = lName,
                        Email = $"{fName.ToLower()}.{lName.ToLower()}{i}@example.com",
                        Phone = $"+372 5{random.Next(1000000, 9999999)}"
                    });
                }
                context.SaveChanges();

                // 2. KASUTAJAD (SystemUsers) 
                if (context.SystemUsers.Count() < 35) for (int i = 1; i <= 35; i++)
                {
                    var fName = firstNames[random.Next(firstNames.Length)];
                    var lName = lastNames[random.Next(lastNames.Length)];

                    context.SystemUsers.Add(new SystemUser
                    {
                        FirstName = fName,
                        LastName = lName,
                        Email = $"user{i}@kooliprojekt.ee"
                        ,PasswordHash = Security.PasswordHelper.HashPassword("User123!")
                    });
                }
                context.SaveChanges();

                // Igal sisselogival kasutajal peab olema Public API jaoks kliendiprofiil.
                foreach (var user in context.SystemUsers.ToList())
                {
                    if (!context.Customers.Any(x => x.Email == user.Email))
                    {
                        context.Customers.Add(new Customer
                        {
                            FirstName = user.FirstName,
                            LastName = user.LastName,
                            Email = user.Email
                        });
                    }
                }
                context.SaveChanges();

                // 3. SÜNDMUSED (Events) 
                var eventTitles = new[] { "Koolitus", "Seminar", "Veebinar", "Töötuba", "Konverents" };
                if (!context.Events.Any()) for (int i = 1; i <= 35; i++)
                {
                    context.Events.Add(new Event
                    {
                        Name = $"{eventTitles[random.Next(eventTitles.Length)]} #{i}",
                        Description = $"Kirjeldus üritusele nr {i}",
                        StartTime = DateTime.Now.AddDays(i),
                        Capacity = random.Next(20, 200),
                        Price = random.Next(10, 150)
                    });
                }
                context.SaveChanges();

                // 4. REGISTREERIMISED (Registrations) 
                var customers = context.Customers.ToList();
                var events = context.Events.ToList();

                if (!context.Registrations.Any()) for (int i = 0; i < 35; i++)
                {
                    context.Registrations.Add(new Registration
                    {
                        CustomerId = customers[i % customers.Count].Id,
                        EventId = events[i % events.Count].Id,
                        RegisteredAt = DateTime.Now.AddDays(-i),
                        Status = RegistrationStatus.Confirmed
                    });
                }
                context.SaveChanges();

                // 5. ARVED (Invoices) 
                var registrations = context.Registrations.ToList();
                var systemUsers = context.SystemUsers.ToList();

                if (!context.Invoices.Any()) for (int i = 0; i < 35; i++)
                {
                    context.Invoices.Add(new Invoice
                    {
                        InvoiceNumber = $"INV-2026-{i + 1:D4}",
                        IssueDate = DateTime.Now.AddDays(-i),
                        DueDate = DateTime.Now.AddDays(-i + 14),
                        Amount = random.Next(10, 500),
                        Status = InvoiceStatus.Paid,
                        RegistrationId = registrations[i % registrations.Count].Id,
                        SystemUserId = systemUsers[i % systemUsers.Count].Id
                    });
                }
                context.SaveChanges();

                if (!context.Payments.Any())
                {
                    var invoices = context.Invoices.OrderBy(x => x.Id).ToList();
                    var users = context.SystemUsers.OrderBy(x => x.Id).ToList();
                    for (int i = 0; i < 35; i++) context.Payments.Add(new Payment
                    {
                        Amount = invoices[i % invoices.Count].Amount,
                        PaymentDate = DateTime.UtcNow.AddDays(-i), Status = PaymentStatus.Completed,
                        PaymentMethod = i % 2 == 0 ? "Kaart" : "Pangaülekanne",
                        InvoiceId = invoices[i % invoices.Count].Id, SystemUserId = users[i % users.Count].Id
                    });
                    context.SaveChanges();
                }
                if (!context.EventFiles.Any())
                {
                    var eventIds = context.Events.OrderBy(x => x.Id).Select(x => x.Id).ToList();
                    for (int i = 0; i < 35; i++) context.EventFiles.Add(new EventFile
                    {
                        EventId = eventIds[i % eventIds.Count], FileName = $"event-{i + 1}.txt",
                        FilePath = $"events/{i + 1}/event-{i + 1}.txt", UploadedAt = DateTime.UtcNow.AddDays(-i)
                    });
                    context.SaveChanges();
                }
            }
        }
    }
}
