using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TheTrafficWebPortal.Models;

namespace TheTrafficWebPortal.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserType> UserTypes { get; set; } = null!;
    public DbSet<Action> Actions { get; set; } = null!;
    public DbSet<RolesAction> RolesActions { get; set; } = null!;
    public DbSet<Province> Provinces { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<VehicleOwner> VehicleOwners { get; set; } = null!;
    public DbSet<DriverLicense> DriverLicenses { get; set; } = null!;
    public DbSet<DriverLicenses1> DriverLicenses1 { get; set; } = null!;
    public DbSet<Violation> Violations { get; set; } = null!;
    public DbSet<VehicleViolation> VehicleViolations { get; set; } = null!;
    public DbSet<AccidentType> AccidentTypes { get; set; } = null!;
    public DbSet<Accident> Accidents { get; set; } = null!;
    public DbSet<DamagedVehicle> DamagedVehicles { get; set; } = null!;
    public DbSet<DamagedPeople> DamagedPeople { get; set; } = null!;
    public DbSet<ComplaintType> ComplaintTypes { get; set; } = null!;
    public DbSet<Complaint> Complaints { get; set; } = null!;
    public DbSet<Log> Logs { get; set; } = null!;
    public DbSet<LoginData> LoginData { get; set; } = null!;
    public DbSet<PersonalInformation> PersonalInformation { get; set; } = null!;
    public DbSet<Gender> Genders { get; set; } = null!;
    public DbSet<VehiclePainting> VehiclePaintings { get; set; } = null!;
    public DbSet<PassableLicenseType> PassableLicenseTypes { get; set; } = null!;
    public DbSet<LicenseValidityType> LicenseValidityTypes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure table names to match existing database
        builder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.UserID);
            entity.Property(e => e.UserID).HasColumnName("UserID");
            entity.Property(e => e.UserName).HasColumnName("User_Name");
            entity.Property(e => e.Email).HasColumnName("Email");
            entity.Property(e => e.Password).HasColumnName("Password");
            entity.Property(e => e.UserTypeID).HasColumnName("User_Type_ID");
            entity.Property(e => e.AspNetUserId).HasColumnName("Id");
        });

        builder.Entity<UserType>(entity =>
        {
            entity.ToTable("User Type");
            entity.HasKey(e => e.UserTypeID);
            entity.Property(e => e.UserTypeID).HasColumnName("User_Type_ID");
            entity.Property(e => e.UserTypeName).HasColumnName("User_Type");
        });

        builder.Entity<Action>(entity =>
        {
            entity.ToTable("Actions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Controller).HasColumnName("Controller");
            entity.Property(e => e.ActionName).HasColumnName("Action");
        });

        builder.Entity<RolesAction>(entity =>
        {
            entity.ToTable("RolesActions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.RoleId).HasColumnName("RoleId");
            entity.Property(e => e.ActionId).HasColumnName("ActionId");
        });

        builder.Entity<Province>(entity =>
        {
            entity.ToTable("Province");
            entity.HasKey(e => e.ProvinceId);
            entity.Property(e => e.ProvinceId).HasColumnName("Province_Id");
            entity.Property(e => e.ProvinceName).HasColumnName("ProvinceName");
        });

        builder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("Vehicle");
            entity.HasKey(e => e.VehicleId);
            entity.Property(e => e.VehicleId).HasColumnName("Vehicle_Id");
            entity.Property(e => e.VehicleType).HasColumnName("VehicleType");
            entity.Property(e => e.VehicleName).HasColumnName("VehicleName");
            entity.Property(e => e.VehicleOwnerId).HasColumnName("VehicleOwner_Id");
            entity.Property(e => e.LicenseId).HasColumnName("License_Id");
            entity.Property(e => e.UserId).HasColumnName("User_ID");
        });

        builder.Entity<VehicleOwner>(entity =>
        {
            entity.ToTable("VehicleOwner");
            entity.HasKey(e => e.VehicleOwnerId);
            entity.Property(e => e.VehicleOwnerId).HasColumnName("VehicleOwner_Id");
            entity.Property(e => e.VehicleOwnerName).HasColumnName("VehicleOwnerName");
            entity.Property(e => e.DriverLicenseId).HasColumnName("DriverLicense_Id");
            entity.Property(e => e.ProvinceId).HasColumnName("Province_Id");
        });

        builder.Entity<DriverLicenses1>(entity =>
        {
            entity.ToTable("DriverLicenses1");
            entity.HasKey(e => e.DriverLicenseId);
            entity.Property(e => e.DriverLicenseId).HasColumnName("DriverLicense_Id");
        });

        builder.Entity<DriverLicense>(entity =>
        {
            entity.ToTable("DriverLicense");
            entity.HasKey(e => e.DriverLicenseId);
            entity.Property(e => e.DriverLicenseId).HasColumnName("DriverLicense_Id");
        });

        builder.Entity<Violation>(entity =>
        {
            entity.ToTable("Violation");
            entity.HasKey(e => e.ViolationId);
            entity.Property(e => e.ViolationId).HasColumnName("Violation_Id");
        });

        builder.Entity<VehicleViolation>(entity =>
        {
            entity.ToTable("VehicleViolation");
            entity.HasKey(e => e.VehicleViolationId);
            entity.Property(e => e.VehicleViolationId).HasColumnName("VehicleViolation_Id");
            entity.Property(e => e.ViolationId).HasColumnName("Violation_Id");
            entity.Property(e => e.VehicleId).HasColumnName("Vehicle_Id");
        });

        builder.Entity<Accident>(entity =>
        {
            entity.ToTable("Accident");
            entity.HasKey(e => e.AccidentId);
            entity.Property(e => e.AccidentId).HasColumnName("Accident_Id");
            entity.Property(e => e.AccidentTypeId).HasColumnName("AccidentType_Id");
        });

        builder.Entity<Complaint>(entity =>
        {
            entity.ToTable("Complaint");
            entity.HasKey(e => e.ComplaintId);
            entity.Property(e => e.ComplaintId).HasColumnName("Complaint_Id");
            entity.Property(e => e.ComplaintTypeId).HasColumnName("ComplaintType_Id");
        });

        builder.Entity<LoginData>(entity =>
        {
            entity.ToTable("LoginData");
            entity.HasKey(e => e.DeviceId);
            entity.Property(e => e.DeviceId).HasColumnName("Device_Id");
        });

        builder.Entity<PersonalInformation>(entity =>
        {
            entity.ToTable("Personal_Information");
            entity.HasKey(e => e.PId);
            entity.Property(e => e.PId).HasColumnName("P_Id");
        });

        builder.Entity<Gender>(entity =>
        {
            entity.ToTable("Gender");
            entity.HasKey(e => e.GenderId);
            entity.Property(e => e.GenderId).HasColumnName("Gender_Id");
            entity.Property(e => e.GenderName).HasColumnName("Gender");
        });

        builder.Entity<VehiclePainting>(entity =>
        {
            entity.ToTable("VehiclePainting");
            entity.HasKey(e => e.VehiclePaintingId);
            entity.Property(e => e.VehiclePaintingId).HasColumnName("VehiclePainting_Id");
            entity.Property(e => e.VehiclePaintingType).HasColumnName("VehiclePaintingType");
        });

        builder.Entity<PassableLicenseType>(entity =>
        {
            entity.ToTable("PassableLicenseType");
            entity.HasKey(e => e.PassableLicenseTypeId);
            entity.Property(e => e.PassableLicenseTypeId).HasColumnName("PassableLicenseType_Id");
            entity.Property(e => e.PassableLicenseTypeName).HasColumnName("PassableLicenseType");
        });

        builder.Entity<LicenseValidityType>(entity =>
        {
            entity.ToTable("LicenseValidityType");
            entity.HasKey(e => e.LicenseValidityTypeId);
            entity.Property(e => e.LicenseValidityTypeId).HasColumnName("LicenseValidityType_Id");
            entity.Property(e => e.LicenseValidityTypeName).HasColumnName("LicenseValidityType");
        });

        // Disable cascade delete to match existing database
        foreach (var foreignKey in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}