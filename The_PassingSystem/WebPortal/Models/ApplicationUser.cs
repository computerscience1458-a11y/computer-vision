using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TheTrafficWebPortal.Models;

public class ApplicationUser : IdentityUser
{
    [Display(Name = "الاسم الكامل")]
    public string? FullName { get; set; }

    public string? Profile { get; set; }

    public int? CardNo { get; set; }

    public string? CardType { get; set; }
}

[Table("Users")]
public class User
{
    [Key]
    [Column("UserID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long UserID { get; set; }

    [Column("User_Name")]
    public string? UserName { get; set; }

    [Column("Email")]
    public string? Email { get; set; }

    [Column("Password")]
    public string? Password { get; set; }

    [Column("User_Type_ID")]
    public int? UserTypeID { get; set; }

    [Column("Id")]
    public string? AspNetUserId { get; set; }

    [ForeignKey("AspNetUserId")]
    public virtual ApplicationUser? AspNetUser { get; set; }

    [ForeignKey("UserTypeID")]
    public virtual UserType? UserType { get; set; }
}

public class UserType
{
    [Key]
    [Column("User_Type_ID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserTypeID { get; set; }

    [Column("User_Type")]
    public string? UserTypeName { get; set; }
}

public class Action
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("Controller")]
    public string? Controller { get; set; }

    [Column("ControllerAr")]
    public string? ControllerAr { get; set; }

    [Column("Action")]
    public string? ActionName { get; set; }

    [Column("ActionAr")]
    public string? ActionAr { get; set; }

    [Column("Note")]
    public string? Note { get; set; }
}

public class RolesAction
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("RoleId")]
    public string? RoleId { get; set; }

    [Column("ActionId")]
    public int? ActionId { get; set; }

    [ForeignKey("RoleId")]
    public virtual IdentityRole? Role { get; set; }

    [ForeignKey("ActionId")]
    public virtual Action? Action { get; set; }
}

public class Province
{
    [Key]
    [Column("Province_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ProvinceId { get; set; }

    [Column("ProvinceName")]
    public string? ProvinceName { get; set; }

    [Column("OfficeNo")]
    public string? OfficeNo { get; set; }
}

public class VehicleType
{
    [Key]
    [Column("VehicleType")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long VehicleTypeId { get; set; }

    [Column("VehicleType")]
    public string? VehicleTypeName { get; set; }
}

public class VehiclePainting
{
    [Key]
    [Column("VehiclePainting_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long VehiclePaintingId { get; set; }

    [Column("VehiclePaintingType")]
    public string? VehiclePaintingType { get; set; }
}

public class PassableLicenseType
{
    [Key]
    [Column("PassableLicenseType_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long PassableLicenseTypeId { get; set; }

    [Column("PassableLicenseType")]
    public string? PassableLicenseTypeName { get; set; }
}

public class LicenseValidityType
{
    [Key]
    [Column("LicenseValidityType_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long LicenseValidityTypeId { get; set; }

    [Column("LicenseValidityType")]
    public string? LicenseValidityTypeName { get; set; }
}

public class Gender
{
    [Key]
    [Column("Gender_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long GenderId { get; set; }

    [Column("Gender")]
    public string? GenderName { get; set; }
}

public class Vehicle
{
    [Key]
    [Column("Vehicle_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long VehicleId { get; set; }

    [Column("VehicleType")]
    public string? VehicleType { get; set; }

    [Column("VehicleManufactureType")]
    public string? VehicleManufactureType { get; set; }

    [Column("VehicleName")]
    public string? VehicleName { get; set; }

    [Column("VehiclePainting_Id")]
    public long? VehiclePaintingId { get; set; }

    [Column("VehicleColor")]
    public string? VehicleColor { get; set; }

    [Column("PassableLicenseReleasingDate")]
    public DateTime? PassableLicenseReleasingDate { get; set; }

    [Column("PassableLicenseType_Id")]
    public long? PassableLicenseTypeId { get; set; }

    [Column("PassableLicenseRefrshDate")]
    public DateTime? PassableLicenseRefrshDate { get; set; }

    [Column("VehicleImage")]
    public byte[]? VehicleImage { get; set; }

    [Column("VehicleOwner_Id")]
    public long? VehicleOwnerId { get; set; }

    [Column("License_Id")]
    public long? LicenseId { get; set; }

    [Column("Vehicle_Stop")]
    public int? VehicleStop { get; set; }

    [Column("User_ID")]
    public string? UserId { get; set; }

    [ForeignKey("VehicleOwnerId")]
    public virtual VehicleOwner? VehicleOwner { get; set; }

    [ForeignKey("LicenseId")]
    public virtual DriverLicenses1? DriverLicense { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }
}

public class VehicleOwner
{
    [Key]
    [Column("VehicleOwner_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long VehicleOwnerId { get; set; }

    [Column("VehicleOwnerName")]
    public string? VehicleOwnerName { get; set; }

    [Column("DriverLicense_Id")]
    public long? DriverLicenseId { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }

    [Column("Gender_Id")]
    public long? GenderId { get; set; }

    [Column("Phone")]
    public string? Phone { get; set; }

    [Column("Address")]
    public string? Address { get; set; }

    [Column("VehicleOwnerImage")]
    public byte[]? VehicleOwnerImage { get; set; }

    [ForeignKey("DriverLicenseId")]
    public virtual DriverLicenses1? DriverLicense { get; set; }

    [ForeignKey("ProvinceId")]
    public virtual Province? Province { get; set; }

    [ForeignKey("GenderId")]
    public virtual Gender? Gender { get; set; }
}

public class DriverLicense
{
    [Key]
    [Column("DriverLicense_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long DriverLicenseId { get; set; }

    [Column("DriverLicenseType")]
    public string? DriverLicenseType { get; set; }

    [Column("LicenseValidityType_Id")]
    public long? LicenseValidityTypeId { get; set; }

    [Column("RefrshDrawings")]
    public int? RefrshDrawings { get; set; }

    [Column("License_Stop")]
    public int? LicenseStop { get; set; }
}

public class DriverLicenses1
{
    [Key]
    [Column("DriverLicense_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long DriverLicenseId { get; set; }

    [Column("LicenseOwnerName")]
    public string? LicenseOwnerName { get; set; }

    [Column("Gender_Id")]
    public long? GenderId { get; set; }

    [Column("Address")]
    public string? Address { get; set; }

    [Column("License_Id")]
    public long? LicenseId { get; set; }

    [Column("LicenseOwnerBirthDate")]
    public DateTime? LicenseOwnerBirthDate { get; set; }

    [Column("LicenseReleasingDate")]
    public DateTime? LicenseReleasingDate { get; set; }

    [Column("LicenseRefreshDate")]
    public DateTime? LicenseRefreshDate { get; set; }

    [Column("Phone")]
    public string? Phone { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }
}

public class Violation
{
    [Key]
    [Column("Violation_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ViolationId { get; set; }

    [Column("Violation")]
    public string? ViolationName { get; set; }

    [Column("ViolationPoints")]
    public int? ViolationPoints { get; set; }

    [Column("ViolationMulct")]
    public decimal? ViolationMulct { get; set; }
}

public class VehicleViolation
{
    [Key]
    [Column("VehicleViolation_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long VehicleViolationId { get; set; }

    [Column("Violation_Id")]
    public long? ViolationId { get; set; }

    [Column("Vehicle_Id")]
    public long? VehicleId { get; set; }

    [Column("ViolationPlace")]
    public string? ViolationPlace { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }

    [Column("PaymentProvince_Id")]
    public long? PaymentProvinceId { get; set; }

    [Column("PaymentMoney")]
    public decimal? PaymentMoney { get; set; }

    [Column("Remaining")]
    public decimal? Remaining { get; set; }

    [Column("Device_Id")]
    public long? DeviceId { get; set; }

    [Column("Violation_Stop")]
    public int? ViolationStop { get; set; }

    [Column("ViolationDateTime")]
    public DateTime? ViolationDateTime { get; set; }

    [Column("PaymentDateTime")]
    public DateTime? PaymentDateTime { get; set; }
}

public class AccidentType
{
    [Key]
    [Column("AccidentType_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long AccidentTypeId { get; set; }

    [Column("AccidentType")]
    public string? AccidentTypeName { get; set; }
}

public class Accident
{
    [Key]
    [Column("Accident_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long AccidentId { get; set; }

    [Column("AccidentPlace")]
    public string? AccidentPlace { get; set; }

    [Column("AccidentType_Id")]
    public long? AccidentTypeId { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }

    [Column("Device_Id")]
    public long? DeviceId { get; set; }

    [Column("Notices")]
    public string? Notices { get; set; }

    [Column("AccidentDateTime")]
    public DateTime? AccidentDateTime { get; set; }
}

public class DamagedVehicle
{
    [Key]
    [Column("DamagedVehicle_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long DamagedVehicleId { get; set; }

    [Column("Accident_Id")]
    public long? AccidentId { get; set; }

    [Column("Vehicle_Id")]
    public long? VehicleId { get; set; }

    [Column("DamagedSize")]
    public string? DamagedSize { get; set; }

    [Column("Notice")]
    public string? Notice { get; set; }
}

public class DamagedPeople
{
    [Key]
    [Column("Damaged_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long DamagedId { get; set; }

    [Column("Accident_Id")]
    public long? AccidentId { get; set; }

    [Column("DamagedName")]
    public string? DamagedName { get; set; }

    [Column("HealthyState")]
    public string? HealthyState { get; set; }

    [Column("Notice")]
    public string? Notice { get; set; }

    [Column("Address")]
    public string? Address { get; set; }

    [Column("Phone")]
    public string? Phone { get; set; }
}

public class ComplaintType
{
    [Key]
    [Column("ComplaintType_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ComplaintTypeId { get; set; }

    [Column("ComplaintType")]
    public string? ComplaintTypeName { get; set; }
}

public class Complaint
{
    [Key]
    [Column("Complaint_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ComplaintId { get; set; }

    [Column("ComplaintType_Id")]
    public long? ComplaintTypeId { get; set; }

    [Column("ComplainantName")]
    public string? ComplainantName { get; set; }

    [Column("ComplaintAboutSomeone")]
    public string? ComplaintAboutSomeone { get; set; }

    [Column("Vehicle_Id")]
    public long? VehicleId { get; set; }

    [Column("Notice")]
    public string? Notice { get; set; }

    [Column("Address")]
    public string? Address { get; set; }

    [Column("Phone")]
    public string? Phone { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }
}

public class Log
{
    [Key]
    [Column("Log_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long LogId { get; set; }

    [Column("Device_Id")]
    public long? DeviceId { get; set; }

    [Column("CreatedRecord")]
    public long? CreatedRecord { get; set; }

    [Column("DeletedRecord")]
    public long? DeletedRecord { get; set; }

    [Column("UpdatedRecord")]
    public long? UpdatedRecord { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }

    [Column("TableName")]
    public string? TableName { get; set; }

    [Column("LogDateTime")]
    public DateTime? LogDateTime { get; set; }
}

public class LoginData
{
    [Key]
    [Column("Device_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long DeviceId { get; set; }

    [Column("UserName")]
    public string? UserName { get; set; }

    [Column("Password")]
    public string? Password { get; set; }

    [Column("DeviceType")]
    public string? DeviceType { get; set; }

    [Column("LoginDateTime")]
    public DateTime? LoginDateTime { get; set; }

    [Column("Device_Stop")]
    public int? DeviceStop { get; set; }

    [Column("IsDeleted")]
    public int? IsDeleted { get; set; }
}

public class PersonalInformation
{
    [Key]
    [Column("P_Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long PId { get; set; }

    [Column("Name")]
    public string? Name { get; set; }

    [Column("Birthdate")]
    public DateTime? Birthdate { get; set; }

    [Column("Qualifications")]
    public string? Qualifications { get; set; }

    [Column("WorkDate")]
    public DateTime? WorkDate { get; set; }

    [Column("Province_Id")]
    public long? ProvinceId { get; set; }

    [Column("Imag")]
    public byte[]? Imag { get; set; }

    [Column("Device_Id")]
    public string? DeviceId { get; set; }

    [Column("Gender_Id")]
    public long? GenderId { get; set; }

    [Column("CardNoo")]
    public int? CardNoo { get; set; }
}