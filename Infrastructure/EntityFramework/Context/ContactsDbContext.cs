using AppCore.Models;
using AppCore.Models.Enums;
using Infrastructure.EntityFramework.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Context;

public class ContactsDbContext: IdentityDbContext<CrmUser, CrmRole, string>
{

    public DbSet<Person> People { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Contact> Contacts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=contacts.db");
    }

    public ContactsDbContext()
    {
    }

    public ContactsDbContext(DbContextOptions<ContactsDbContext> options) :
        base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // wymagane przez Identity
        
        builder.Entity<CrmUser>(entity =>
        {
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);
            entity.Property(u => u.Department).HasMaxLength(100);
            entity.HasIndex(u => u.Email).IsUnique();
        });
        
        builder.Entity<CrmRole>(entity =>
        {
            entity.Property(r => r.Name).HasMaxLength(20);
        });
        
        // Konfiguracji mapowania dziedziczenia TPH
        // Jedna tabela do przechowywnia wszystkich typów kontaktów
        builder.Entity<Contact>()
            .HasDiscriminator<string>("ContactType")
            .HasValue<Person>("Person")
            .HasValue<Company>("Company")
            .HasValue<Organization>("Organization");
        
        builder.Entity<Contact>(entity =>
        {
            entity.Property(p => p.Email).HasMaxLength(200);
            entity.Property(p => p.Phone).HasMaxLength(20);
            
            // dodoj ograniczenia dla pozostałych właściwości 
        });
        
        builder.Entity<Person>(entity =>
        {
            entity.Property(p => p.BirthDate).HasColumnType("date");
            entity.Property(p => p.Gender).HasConversion<string>();
            entity.Property(p => p.Status).HasConversion<string>();
            
            // dodaj ograniczenia dla pozostałych właściwości
        });
        
        // definicja związku
        builder.Entity<Person>()
            .HasOne(p => p.Employer)
            .WithMany(e => e.Employees);

        
        // definicja związku
        builder.Entity<Organization>()
            .HasMany(o => o.Members)
            .WithOne(p => p.Organization);
        
        // przykładowa firma
        builder.Entity<Company>(entity =>
        {
            entity.HasData(
                new Company()
                {
                    Id = Guid.Parse("516A34D7-CCFB-4F20-85F3-62BD0F3AF271"),
                    Name = "WSEI",
                    Industry = "edukacja",
                    Phone = "123567123",
                    Email = "biuro@wsei.edu.pl",
                    Website = "https://wsei.edu.pl",
                }
            );
        });
        
        var address = new
        {
            Id = Guid.Parse("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF"),
            City = "Kraków",
            Country = "Poland",
            PostalCode = "25-009",
            Street = "ul. Św. Filipa 17",
            Type = AddressType.Correspondence,
            // id osoby, która dodana jest niżej
            ContactId = Guid.Parse("3d54091d-abc8-49ec-9590-93ad3ed5458f"),
        };
        
        var address2 = new
        {
            Id = Guid.Parse("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFA"),
            City = "Kraków",
            Country = "Poland",
            PostalCode = "25-009",
            Street = "ul. Św. Filipa 17",
            Type = AddressType.Correspondence,
            // id osoby, która dodana jest niżej
            ContactId = Guid.Parse("B4DCB17C-F875-43F8-9D66-36597895A466"),
        };

        var addressCompany = new
        {
            Id = Guid.Parse("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFB"),
            City = "Kraków",
            Country = "Poland",
            PostalCode = "31-150",
            Street = "ul. sw Filipa 17",
            Type = AddressType.Correspondence,
            ContactId = Guid.Parse("516A34D7-CCFB-4F20-85F3-62BD0F3AF271")
        };


        //mapowanie adresu jako typu osadzonej w encji Contact 
        builder.Entity<Contact>()
            .OwnsOne(c => c.Address)
            .HasData(address, address2, addressCompany);
        
        // przykładowe kontakty typu Person
        builder.Entity<Person>(entity =>
        {
            entity.HasData(
                new
                {
                    Id = Guid.Parse("3d54091d-abc8-49ec-9590-93ad3ed5458f"),
                    FirstName = "Adam",
                    LastName = "Nowak",
                    Gender = Gender.Male,
                    Status = ContactStatus.Active,
                    Email = "adam@wsei.edu.pl",
                    Phone = "123456789",
                    BirthDate = DateTime.Parse("2001-01-11"),
                    Position = "Programista",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new 
                {
                    Id = Guid.Parse("B4DCB17C-F875-43F8-9D66-36597895A466"),
                    FirstName = "Ewa",
                    LastName = "Kowalska",
                    Gender = Gender.Female,
                    Status = ContactStatus.Blocked,
                    Email = "ewa@wsei.edu.pl",
                    Phone = "123123123",
                    BirthDate = DateTime.Parse("2001-01-11"),
                    Position = "Tester",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
        });

        string ROLE_ADMINISTRATOR_ID = "11111111-1111-1111-1111-111111111111";
        string ROLE_SALES_MANAGER_ID = "22222222-2222-2222-2222-222222222222";
        string ROLE_SALES_PERSON_ID = "33333333-3333-3333-3333-333333333333";
        string ROLE_SUPPORT_AGENT_ID = "44444444-4444-4444-4444-444444444444";
        string ROLE_READ_ONLY_ID = "55555555-5555-5555-5555-555555555555";

        string USER_ADMINISTRATOR_ID = "AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAAA";
        string USER_SALES_MANAGER_ID = "BBBBBBBB-BBBB-BBBB-BBBB-BBBBBBBBBBBB";
        string USER_SALES_PERSON_ID = "CCCCCCCC-CCCC-CCCC-CCCC-CCCCCCCCCCCC";
        string USER_SUPPORT_AGENT_ID = "DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDDDD";
        string USER_READ_ONLY_ID = "EEEEEEEE-EEEE-EEEE-EEEE-EEEEEEEEEEEE";
        

        // zmiana z IdentityRole, sypało błędami z FK SQLite Error 19: 'FOREIGN KEY constraint failed'.
        builder.Entity<CrmRole>(entity =>
        {
            entity.HasData(
                new CrmRole()
                {
                    Id = ROLE_ADMINISTRATOR_ID,
                    Name = UserRole.Administrator.ToString(),
                    NormalizedName = UserRole.Administrator.ToString().ToUpper(),
                    ConcurrencyStamp = ROLE_ADMINISTRATOR_ID
                },
                new CrmRole()
                {
                    Id = ROLE_SALES_MANAGER_ID,
                    Name = UserRole.SalesManager.ToString(),
                    NormalizedName =  UserRole.SalesManager.ToString().ToUpper(),
                    ConcurrencyStamp = USER_SALES_MANAGER_ID
                });
        });
        
        
        
        builder.Entity<CrmUser>(entity =>
        {
            entity.HasData(
                new CrmUser()
                {
                    Id = USER_ADMINISTRATOR_ID,
                    UserName = "Nowak12",
                    NormalizedUserName = "NOWAK12",
                    Email = "nowak.admin@example.com",
                    NormalizedEmail = "NOWAK.ADMIN@EXAMPLE.COM",
                    EmailConfirmed = false,
                    PasswordHash = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = USER_ADMINISTRATOR_ID,
                    PhoneNumber = null,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnd = null,
                    LockoutEnabled = false,
                    AccessFailedCount = 0,
                    FirstName = "Agata",
                    LastName = "Nowak",
                    FullName = "Agata Nowak",
                    Department = "Zarzad",
                    Status = SystemUserStatus.Active,
                    CreatedAt = DateTime.Now
                },
                new CrmUser
                {
                    Id = USER_SALES_MANAGER_ID,
                    UserName = "Wysocki90",
                    NormalizedUserName = "WYSOCKI90",
                    Email = "wysocki.menager@example.com",
                    NormalizedEmail = "WYSOCKI.MANAGER@EXAMPLE.COM",
                    EmailConfirmed = false,
                    PasswordHash = null,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = USER_SALES_MANAGER_ID,
                    PhoneNumber = null,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnd = null,
                    LockoutEnabled = false,
                    AccessFailedCount = 0,
                    FirstName = "Grzegorz",
                    LastName = "Wysocki",
                    FullName = "Grzegorz Wysocki",
                    Department = "Sprzedaz",
                    Status = SystemUserStatus.Active,
                    CreatedAt = DateTime.Now
                });
        });

        builder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.HasData(
                new IdentityUserRole<string>
                {
                    RoleId = ROLE_ADMINISTRATOR_ID,
                    UserId = USER_ADMINISTRATOR_ID
                },
                new IdentityUserRole<string>
                {
                    RoleId = ROLE_SALES_MANAGER_ID,
                    UserId = USER_SALES_MANAGER_ID
                });
        });
        
        // Status z Enum na String
        builder.Entity<Contact>()
            .Property(c => c.Status)
            .HasConversion<string>();
        
        // Relacja 1-do-wielu: Contact -> Note
        builder.Entity<Contact>()
            .HasMany(c => c.Notes)
            .WithOne()
            .HasForeignKey("ContactId")
            .OnDelete(DeleteBehavior.Cascade);

        // Relacja 1-do-wielu: Contact->Tag
        builder.Entity<Contact>()
            .HasMany(c => c.Tags)
            .WithOne()
            .HasForeignKey("ContactId")
            .OnDelete(DeleteBehavior.Cascade);
        
        // Person - definicje Enumów
        builder.Entity<Person>()
            .Property(p => p.Gender)
            .HasConversion<string>();
        builder.Entity<Organization>()
            .Property(o => o.Type)
            .HasConversion<string>();
        
        // Company -> Person (Jako Pracownicy)
        builder.Entity<Company>()
            .HasMany(c => c.Employees)
            .WithOne(p => p.Employer)
            .HasForeignKey(
                "EmployerId")
            .OnDelete(DeleteBehavior.Restrict); // Zapobiega usuwaniu firmy, jeśli ma przypisanych pracowników
        
        // Company -> Person (Jako Główny Kontakt)
        builder.Entity<Company>()
            .HasOne(c => c.PrimaryContact)
            .WithMany()
            .HasForeignKey("CompanyPrimaryContactId")
            .OnDelete(DeleteBehavior.SetNull); // Jeśli usuniemy osobę, to pole PrimaryContact w firmie staje się nullem
        
        // Organization -> Person (Jako Członkowie)
        builder.Entity<Organization>()
            .HasMany(o => o.Members)
            .WithOne(p => p.Organization)
            .HasForeignKey("OrganizationId")
            .OnDelete(DeleteBehavior.Restrict);
        
        // Organization -> Person (Jako Główny Kontakt)
        builder.Entity<Organization>()
            .HasOne(o => o.PrimaryContact)
            .WithMany()
            .HasForeignKey("OrganizationPrimaryContactId")
            .OnDelete(DeleteBehavior.SetNull);
    }
}