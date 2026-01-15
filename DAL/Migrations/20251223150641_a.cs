using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class a : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContractTemplates",
                columns: table => new
                {
                    ContractTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractTemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplates", x => x.ContractTemplateId);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryRecordTemplates",
                columns: table => new
                {
                    DeliveryRecordTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryRecordTemplates", x => x.DeliveryRecordTemplateId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "ShippingRoutes",
                columns: table => new
                {
                    ShippingRouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartLocation_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartLocation_Latitude = table.Column<double>(type: "float", nullable: true),
                    StartLocation_Longitude = table.Column<double>(type: "float", nullable: true),
                    EndLocation_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndLocation_Latitude = table.Column<double>(type: "float", nullable: true),
                    EndLocation_Longitude = table.Column<double>(type: "float", nullable: true),
                    ExpectedPickupDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PickupTimeWindow_StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    PickupTimeWindow_EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    DeliveryTimeWindow_StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    DeliveryTimeWindow_EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EstimatedDistanceKm = table.Column<double>(type: "float", nullable: false),
                    EstimatedDurationHours = table.Column<double>(type: "float", nullable: false),
                    TravelTimeHours = table.Column<double>(type: "float", nullable: true),
                    WaitTimeHours = table.Column<double>(type: "float", nullable: true),
                    RestrictionNote = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingRoutes", x => x.ShippingRouteId);
                });

            migrationBuilder.CreateTable(
                name: "TripRoutes",
                columns: table => new
                {
                    TripRouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistanceKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Duration = table.Column<long>(type: "bigint", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripRoutes", x => x.TripRouteId);
                });

            migrationBuilder.CreateTable(
                name: "TruckRestrictions",
                columns: table => new
                {
                    TruckRestrictionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TruckType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BanStartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    BanEndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatchKeywords = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruckRestrictions", x => x.TruckRestrictionId);
                });

            migrationBuilder.CreateTable(
                name: "VehicleTypes",
                columns: table => new
                {
                    VehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleTypes", x => x.VehicleTypeId);
                });

            migrationBuilder.CreateTable(
                name: "ContractTerms",
                columns: table => new
                {
                    ContractTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    ContractTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTerms", x => x.ContractTermId);
                    table.ForeignKey(
                        name: "FK_ContractTerms_ContractTemplates_ContractTemplateId",
                        column: x => x.ContractTemplateId,
                        principalTable: "ContractTemplates",
                        principalColumn: "ContractTemplateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryRecords",
                columns: table => new
                {
                    DeliveryRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeliveryRecordTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryRecords", x => x.DeliveryRecordId);
                    table.ForeignKey(
                        name: "FK_DeliveryRecords_DeliveryRecordTemplates_DeliveryRecordTemplateId",
                        column: x => x.DeliveryRecordTemplateId,
                        principalTable: "DeliveryRecordTemplates",
                        principalColumn: "DeliveryRecordTemplateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryRecordTerms",
                columns: table => new
                {
                    DeliveryRecordTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeliveryRecordTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryRecordTerms", x => x.DeliveryRecordTermId);
                    table.ForeignKey(
                        name: "FK_DeliveryRecordTerms_DeliveryRecordTemplates_DeliveryRecordTemplateId",
                        column: x => x.DeliveryRecordTemplateId,
                        principalTable: "DeliveryRecordTemplates",
                        principalColumn: "DeliveryRecordTemplateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaseUsers",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: true),
                    IsPhoneVerified = table.Column<bool>(type: "bit", nullable: true),
                    Address_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Address_Latitude = table.Column<double>(type: "float", nullable: true),
                    Address_Longitude = table.Column<double>(type: "float", nullable: true),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseUsers", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_BaseUsers_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LicenseClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LicenseExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsLicenseVerified = table.Column<bool>(type: "bit", nullable: false),
                    DriverStatus = table.Column<int>(type: "int", nullable: false),
                    HasDeclaredInitialHistory = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Drivers_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessAddress_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BusinessAddress_Latitude = table.Column<double>(type: "float", nullable: true),
                    BusinessAddress_Longitude = table.Column<double>(type: "float", nullable: true),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Owners_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Providers",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessAddress_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BusinessAddress_Latitude = table.Column<double>(type: "float", nullable: true),
                    BusinessAddress_Longitude = table.Column<double>(type: "float", nullable: true),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Providers", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Providers_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserDeviceTokens",
                columns: table => new
                {
                    UserDeviceTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviceToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDeviceTokens", x => x.UserDeviceTokenId);
                    table.ForeignKey(
                        name: "FK_UserDeviceTokens_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserDocuments",
                columns: table => new
                {
                    UserDocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentType = table.Column<int>(type: "int", nullable: false),
                    FrontImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrontImageHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BackImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BackImageHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PortraitImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PortraitImageHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentityNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlaceOfOrigin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlaceOfResidence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IssuePlace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LicenseClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FaceMatchScore = table.Column<double>(type: "float", nullable: true),
                    IsDocumentReal = table.Column<bool>(type: "bit", nullable: false),
                    EkycLog = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDocuments", x => x.UserDocumentId);
                    table.ForeignKey(
                        name: "FK_UserDocuments_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                columns: table => new
                {
                    UserTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenType = table.Column<int>(type: "int", nullable: false),
                    TokenValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    ExpiredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => x.UserTokenId);
                    table.ForeignKey(
                        name: "FK_UserTokens_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Wallets",
                columns: table => new
                {
                    WalletId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FrozenBalance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallets", x => x.WalletId);
                    table.ForeignKey(
                        name: "FK_Wallets_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DriverActivityLogs",
                columns: table => new
                {
                    DriverActivityLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverActivityLogs", x => x.DriverActivityLogId);
                    table.ForeignKey(
                        name: "FK_DriverActivityLogs_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaseContracts",
                columns: table => new
                {
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ContractTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContractValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TerminationReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerSigned = table.Column<bool>(type: "bit", nullable: false),
                    OwnerSignAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CounterpartySigned = table.Column<bool>(type: "bit", nullable: false),
                    CounterpartySignAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileURL = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseContracts", x => x.ContractId);
                    table.ForeignKey(
                        name: "FK_BaseContracts_ContractTemplates_ContractTemplateId",
                        column: x => x.ContractTemplateId,
                        principalTable: "ContractTemplates",
                        principalColumn: "ContractTemplateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BaseContracts_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OwnerDriverLinks",
                columns: table => new
                {
                    OwnerDriverLinkId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnerDriverLinks", x => x.OwnerDriverLinkId);
                    table.ForeignKey(
                        name: "FK_OwnerDriverLinks_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OwnerDriverLinks_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YearOfManufacture = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayloadInKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    VolumeInM3 = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Features = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentAddress_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CurrentAddress_Latitude = table.Column<double>(type: "float", nullable: true),
                    CurrentAddress_Longitude = table.Column<double>(type: "float", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.VehicleId);
                    table.ForeignKey(
                        name: "FK_Vehicles_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleTypes_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalTable: "VehicleTypes",
                        principalColumn: "VehicleTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeclaredValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_Items_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Items_Providers_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Providers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PostPackages",
                columns: table => new
                {
                    PostPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OfferedPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AIAnalysisJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShippingRouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostPackages", x => x.PostPackageId);
                    table.ForeignKey(
                        name: "FK_PostPackages_Providers_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Providers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PostPackages_ShippingRoutes_ShippingRouteId",
                        column: x => x.ShippingRouteId,
                        principalTable: "ShippingRoutes",
                        principalColumn: "ShippingRouteId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ActualDistanceKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ActualDuration = table.Column<long>(type: "bigint", nullable: false),
                    TotalFare = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ActualPickupTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualCompletedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripRouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShippingRouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LiquidationReportJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.TripId);
                    table.ForeignKey(
                        name: "FK_Trips_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trips_ShippingRoutes_ShippingRouteId",
                        column: x => x.ShippingRouteId,
                        principalTable: "ShippingRoutes",
                        principalColumn: "ShippingRouteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trips_TripRoutes_TripRouteId",
                        column: x => x.TripRouteId,
                        principalTable: "TripRoutes",
                        principalColumn: "TripRouteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trips_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleDocuments",
                columns: table => new
                {
                    VehicleDocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DocumentType = table.Column<int>(type: "int", nullable: false),
                    FrontDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BackDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrontFileHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BackFileHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AdminNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RawResultJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleDocuments", x => x.VehicleDocumentId);
                    table.ForeignKey(
                        name: "FK_VehicleDocuments_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleImages",
                columns: table => new
                {
                    VehicleImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageType = table.Column<int>(type: "int", nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleImages", x => x.VehicleImageId);
                    table.ForeignKey(
                        name: "FK_VehicleImages_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemImages",
                columns: table => new
                {
                    ItemImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemImageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemImages", x => x.ItemImageId);
                    table.ForeignKey(
                        name: "FK_ItemImages_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PostContacts",
                columns: table => new
                {
                    PostContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostContacts", x => x.PostContactId);
                    table.ForeignKey(
                        name: "FK_PostContacts_PostPackages_PostPackageId",
                        column: x => x.PostPackageId,
                        principalTable: "PostPackages",
                        principalColumn: "PostPackageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DriverWorkSessions",
                columns: table => new
                {
                    DriverWorkSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationInHours = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverWorkSessions", x => x.DriverWorkSessionId);
                    table.ForeignKey(
                        name: "FK_DriverWorkSessions_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DriverWorkSessions_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PackageCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    VolumeM3 = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packages", x => x.PackageId);
                    table.ForeignKey(
                        name: "FK_Packages_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Packages_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Packages_PostPackages_PostPackageId",
                        column: x => x.PostPackageId,
                        principalTable: "PostPackages",
                        principalColumn: "PostPackageId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Packages_Providers_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Providers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Packages_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PostTrips",
                columns: table => new
                {
                    PostTripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredPayloadInKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AIAnalysisJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostTrips", x => x.PostTripId);
                    table.ForeignKey(
                        name: "FK_PostTrips_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PostTrips_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WalletId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BalanceBefore = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalTransactionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BaseUserUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_Transactions_BaseUsers_BaseUserUserId",
                        column: x => x.BaseUserUserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_Transactions_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Wallets_WalletId",
                        column: x => x.WalletId,
                        principalTable: "Wallets",
                        principalColumn: "WalletId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripContacts",
                columns: table => new
                {
                    TripContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripContacts", x => x.TripContactId);
                    table.ForeignKey(
                        name: "FK_TripContacts_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripDriverAssignments",
                columns: table => new
                {
                    TripDriverAssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BaseAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BonusAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    StartLocation_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StartLocation_Latitude = table.Column<double>(type: "float", nullable: true),
                    StartLocation_Longitude = table.Column<double>(type: "float", nullable: true),
                    EndLocation_Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EndLocation_Latitude = table.Column<double>(type: "float", nullable: true),
                    EndLocation_Longitude = table.Column<double>(type: "float", nullable: true),
                    DepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DepositStatus = table.Column<int>(type: "int", nullable: false),
                    DepositAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsOnBoard = table.Column<bool>(type: "bit", nullable: false),
                    OnBoardTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OnBoardLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OnBoardImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckInNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    OffBoardTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OffBoardLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OffBoardImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckOutNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssignmentStatus = table.Column<int>(type: "int", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripDriverAssignments", x => x.TripDriverAssignmentId);
                    table.ForeignKey(
                        name: "FK_TripDriverAssignments_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripDriverAssignments_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripDriverContracts",
                columns: table => new
                {
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CounterpartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripDriverContracts", x => x.ContractId);
                    table.ForeignKey(
                        name: "FK_TripDriverContracts_BaseContracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "BaseContracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripDriverContracts_Drivers_CounterpartyId",
                        column: x => x.CounterpartyId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripDriverContracts_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripProviderContracts",
                columns: table => new
                {
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CounterpartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripProviderContracts", x => x.ContractId);
                    table.ForeignKey(
                        name: "FK_TripProviderContracts_BaseContracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "BaseContracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripProviderContracts_Owners_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalTable: "Owners",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TripProviderContracts_Providers_CounterpartyId",
                        column: x => x.CounterpartyId,
                        principalTable: "Providers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripProviderContracts_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripRouteSuggestions",
                columns: table => new
                {
                    TripRouteSuggestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SuggestionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistanceKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripRouteSuggestions", x => x.TripRouteSuggestionId);
                    table.ForeignKey(
                        name: "FK_TripRouteSuggestions_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripVehicleHandoverRecords",
                columns: table => new
                {
                    DeliveryRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentOdometer = table.Column<double>(type: "float", nullable: false),
                    FuelLevel = table.Column<double>(type: "float", nullable: false),
                    IsEngineLightOn = table.Column<bool>(type: "bit", nullable: false),
                    OwnerSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DriverSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OwnerSigned = table.Column<bool>(type: "bit", nullable: false),
                    DriverSigned = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripVehicleHandoverRecords", x => x.DeliveryRecordId);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverRecords_DeliveryRecords_DeliveryRecordId",
                        column: x => x.DeliveryRecordId,
                        principalTable: "DeliveryRecords",
                        principalColumn: "DeliveryRecordId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverRecords_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverRecords_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverRecords_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverRecords_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserViolations",
                columns: table => new
                {
                    UserViolationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Severity = table.Column<int>(type: "int", nullable: false),
                    ProcessorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserViolations", x => x.UserViolationId);
                    table.ForeignKey(
                        name: "FK_UserViolations_BaseUsers_ProcessorId",
                        column: x => x.ProcessorId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserViolations_BaseUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserViolations_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId");
                });

            migrationBuilder.CreateTable(
                name: "InspectionHistories",
                columns: table => new
                {
                    InspectionHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionStation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehicleDocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionHistories", x => x.InspectionHistoryId);
                    table.ForeignKey(
                        name: "FK_InspectionHistories_VehicleDocuments_VehicleDocumentId",
                        column: x => x.VehicleDocumentId,
                        principalTable: "VehicleDocuments",
                        principalColumn: "VehicleDocumentId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_InspectionHistories_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackageHandlingDetails",
                columns: table => new
                {
                    PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsFragile = table.Column<bool>(type: "bit", nullable: false),
                    IsLiquid = table.Column<bool>(type: "bit", nullable: false),
                    IsRefrigerated = table.Column<bool>(type: "bit", nullable: false),
                    IsFlammable = table.Column<bool>(type: "bit", nullable: false),
                    IsHazardous = table.Column<bool>(type: "bit", nullable: false),
                    IsBulky = table.Column<bool>(type: "bit", nullable: false),
                    IsPerishable = table.Column<bool>(type: "bit", nullable: false),
                    OtherRequirements = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageHandlingDetails", x => x.PackageId);
                    table.ForeignKey(
                        name: "FK_PackageHandlingDetails_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackageImages",
                columns: table => new
                {
                    PackageImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PackageImageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageImages", x => x.PackageImageId);
                    table.ForeignKey(
                        name: "FK_PackageImages_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PostTripDetails",
                columns: table => new
                {
                    PostTripDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostTripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    RequiredCount = table.Column<int>(type: "int", nullable: false),
                    PricePerPerson = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PickupLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DropoffLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BonusAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MustPickAtGarage = table.Column<bool>(type: "bit", nullable: false),
                    MustDropAtGarage = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostTripDetails", x => x.PostTripDetailId);
                    table.ForeignKey(
                        name: "FK_PostTripDetails_PostTrips_PostTripId",
                        column: x => x.PostTripId,
                        principalTable: "PostTrips",
                        principalColumn: "PostTripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContactTokens",
                columns: table => new
                {
                    ContactTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TokenType = table.Column<int>(type: "int", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactTokens", x => x.ContactTokenId);
                    table.ForeignKey(
                        name: "FK_ContactTokens_TripContacts_TripContactId",
                        column: x => x.TripContactId,
                        principalTable: "TripContacts",
                        principalColumn: "TripContactId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripDeliveryRecords",
                columns: table => new
                {
                    DeliveryRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverSignatureUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DriverSigned = table.Column<bool>(type: "bit", nullable: true),
                    ContactSignatureUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactSigned = table.Column<bool>(type: "bit", nullable: true),
                    ContactSignedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripDeliveryRecords", x => x.DeliveryRecordId);
                    table.ForeignKey(
                        name: "FK_TripDeliveryRecords_DeliveryRecords_DeliveryRecordId",
                        column: x => x.DeliveryRecordId,
                        principalTable: "DeliveryRecords",
                        principalColumn: "DeliveryRecordId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripDeliveryRecords_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripDeliveryRecords_TripContacts_TripContactId",
                        column: x => x.TripContactId,
                        principalTable: "TripContacts",
                        principalColumn: "TripContactId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TripDeliveryRecords_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripVehicleHandoverIssues",
                columns: table => new
                {
                    TripVehicleHandoverIssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripVehicleHandoverRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IssueType = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EstimatedCompensationAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripVehicleHandoverIssues", x => x.TripVehicleHandoverIssueId);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverIssues_TripVehicleHandoverRecords_TripVehicleHandoverRecordId",
                        column: x => x.TripVehicleHandoverRecordId,
                        principalTable: "TripVehicleHandoverRecords",
                        principalColumn: "DeliveryRecordId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripVehicleHandoverTermResults",
                columns: table => new
                {
                    TripVehicleHandoverTermResultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripVehicleHandoverRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeliveryRecordTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EvidenceImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripVehicleHandoverTermResults", x => x.TripVehicleHandoverTermResultId);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverTermResults_DeliveryRecordTerms_DeliveryRecordTermId",
                        column: x => x.DeliveryRecordTermId,
                        principalTable: "DeliveryRecordTerms",
                        principalColumn: "DeliveryRecordTermId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverTermResults_TripVehicleHandoverRecords_TripVehicleHandoverRecordId",
                        column: x => x.TripVehicleHandoverRecordId,
                        principalTable: "TripVehicleHandoverRecords",
                        principalColumn: "DeliveryRecordId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripDeliveryIssues",
                columns: table => new
                {
                    TripDeliveryIssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeliveryRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReportedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IssueType = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReportedByContactId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripDeliveryIssues", x => x.TripDeliveryIssueId);
                    table.ForeignKey(
                        name: "FK_TripDeliveryIssues_BaseUsers_ReportedByUserId",
                        column: x => x.ReportedByUserId,
                        principalTable: "BaseUsers",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TripDeliveryIssues_TripContacts_ReportedByContactId",
                        column: x => x.ReportedByContactId,
                        principalTable: "TripContacts",
                        principalColumn: "TripContactId");
                    table.ForeignKey(
                        name: "FK_TripDeliveryIssues_TripDeliveryRecords_DeliveryRecordId",
                        column: x => x.DeliveryRecordId,
                        principalTable: "TripDeliveryRecords",
                        principalColumn: "DeliveryRecordId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripDeliveryIssues_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripVehicleHandoverIssueImages",
                columns: table => new
                {
                    TripVehicleHandoverIssueImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripVehicleHandoverIssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripVehicleHandoverIssueImages", x => x.TripVehicleHandoverIssueImageId);
                    table.ForeignKey(
                        name: "FK_TripVehicleHandoverIssueImages_TripVehicleHandoverIssues_TripVehicleHandoverIssueId",
                        column: x => x.TripVehicleHandoverIssueId,
                        principalTable: "TripVehicleHandoverIssues",
                        principalColumn: "TripVehicleHandoverIssueId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryIssueImages",
                columns: table => new
                {
                    TripDeliveryIssueImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TripDeliveryIssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryIssueImages", x => x.TripDeliveryIssueImageId);
                    table.ForeignKey(
                        name: "FK_DeliveryIssueImages_TripDeliveryIssues_TripDeliveryIssueId",
                        column: x => x.TripDeliveryIssueId,
                        principalTable: "TripDeliveryIssues",
                        principalColumn: "TripDeliveryIssueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripSurcharge",
                columns: table => new
                {
                    TripSurchargeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TripVehicleHandoverIssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TripDeliveryIssueId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripSurcharge", x => x.TripSurchargeId);
                    table.ForeignKey(
                        name: "FK_TripSurcharge_TripDeliveryIssues_TripDeliveryIssueId",
                        column: x => x.TripDeliveryIssueId,
                        principalTable: "TripDeliveryIssues",
                        principalColumn: "TripDeliveryIssueId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TripSurcharge_TripVehicleHandoverIssues_TripVehicleHandoverIssueId",
                        column: x => x.TripVehicleHandoverIssueId,
                        principalTable: "TripVehicleHandoverIssues",
                        principalColumn: "TripVehicleHandoverIssueId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TripSurcharge_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "TripId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ContractTemplates",
                columns: new[] { "ContractTemplateId", "ContractTemplateName", "CreatedAt", "Type", "Version" },
                values: new object[,]
                {
                    { new Guid("c0100001-0001-0000-0000-000000000001"), "Hợp đồng Vận chuyển Hàng hóa (Owner - Provider)", new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9941), 0, "3.0 VN - Full" },
                    { new Guid("c0200001-0002-0000-0000-000000000001"), "Hợp đồng Hợp tác/Thuê Tài xế (Owner - Driver)", new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9941), 1, "3.0 VN - Full" }
                });

            migrationBuilder.InsertData(
                table: "DeliveryRecordTemplates",
                columns: new[] { "DeliveryRecordTemplateId", "CreatedAt", "Status", "TemplateName", "Type", "Version" },
                values: new object[,]
                {
                    { new Guid("d0100001-0003-0000-0000-000000000001"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(187), 0, "Biên bản Giao Nhận Hàng (Pickup Checklist)", 0, "3.0 VN - Full" },
                    { new Guid("d0200001-0004-0000-0000-000000000001"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(187), 0, "Biên bản Bàn Giao Hàng (Dropoff Checklist)", 1, "3.0 VN - Full" },
                    { new Guid("d0300001-0005-0000-0000-000000000001"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(187), 0, "Biên bản Bàn Giao Xe (Giao cho Tài xế)", 2, "3.0 VN - Full" },
                    { new Guid("d0400001-0006-0000-0000-000000000001"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(187), 0, "Biên bản Thu Hồi Xe (Nhận lại từ Tài xế)", 3, "3.0 VN - Full" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { new Guid("a1dab1c3-6d48-4b23-8369-2d1c9c828f22"), "Driver" },
                    { new Guid("b2dab1c3-6d48-4b23-8369-2d1c9c828f22"), "Owner" },
                    { new Guid("d4dab1c3-6d48-4b23-8369-2d1c9c828f22"), "Admin" },
                    { new Guid("e3dab1c3-6d48-4b23-8369-2d1c9c828f22"), "Staff" },
                    { new Guid("f5dab1c3-6d48-4b23-8369-2d1c9c828f22"), "Provider" }
                });

            migrationBuilder.InsertData(
                table: "TruckRestrictions",
                columns: new[] { "TruckRestrictionId", "BanEndTime", "BanStartTime", "Description", "MatchKeywords", "TruckType", "ZoneName" },
                values: new object[,]
                {
                    { new Guid("05cffce6-2fa8-4ed0-a7f9-9af1c5fee195"), new TimeSpan(0, 23, 59, 0, 0), new TimeSpan(0, 0, 0, 0, 0), "Cấm tuyệt đối xe Container vào các tuyến đường du lịch biển", "võ nguyên giáp,hoàng sa,trường sa,ngũ hành sơn,sơn trà,biển mỹ khê", "Container", "Đà Nẵng - Đường Biển" },
                    { new Guid("08a26f4c-f526-455b-aeb5-179db60c381f"), new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 5, 0, 0, 0), "Cấm xe Container vào các tuyến phố trung tâm ban ngày", "hồng bàng,ngô quyền,lê chân,hải phòng", "Container", "Hải Phòng - Nội Thành" },
                    { new Guid("35575b94-aba1-4696-b2eb-d9ee31a7dd3f"), new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 16, 0, 0, 0), "Cấm xe tải nhẹ vào nội đô giờ cao điểm Chiều", "quận 1,quận 3,quận 5,quận 10,phú nhuận,bình thạnh,tân bình,gò vấp,hồ chí minh", "LightTruck", "TP.HCM - Nội Đô" },
                    { new Guid("357ed11d-6370-4973-b7b1-7057bdddc64a"), new TimeSpan(0, 8, 30, 0, 0), new TimeSpan(0, 6, 30, 0, 0), "Cấm các loại xe tải giờ cao điểm Sáng", "hải châu,thanh khê,sơn trà,cẩm lệ,đà nẵng", "Truck", "Đà Nẵng - Trung Tâm" },
                    { new Guid("3f9199b1-9968-4a33-b62a-89b948a559cc"), new TimeSpan(0, 22, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe Container lưu thông ban ngày vào nội đô", "quận 1,quận 3,quận 5,quận 10,phú nhuận,bình thạnh,tân bình,hồ chí minh", "Container", "TP.HCM - Nội Đô" },
                    { new Guid("54ebf549-7fd4-479d-9a99-e4bb4be028ff"), new TimeSpan(0, 23, 59, 0, 0), new TimeSpan(0, 0, 0, 0, 0), "Cấm xe tải lưu thông đường Trần Phú (đường biển) 24/24", "trần phú,nha trang,vĩnh nguyên", "Truck", "Nha Trang - Đường Trần Phú" },
                    { new Guid("59e897c3-0da4-4b8e-85bf-d18416e23cec"), new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 16, 0, 0, 0), "Cấm Container/Xe tải nặng giờ cao điểm Chiều", "thuận an,dĩ an,thủ dầu một,mỹ phước,bến cát,bình dương", "Container", "Bình Dương - KCN (QL13/ĐT743)" },
                    { new Guid("67c7741d-31e8-483a-94d2-a1ed296b9cae"), new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe tải nhẹ giờ cao điểm Sáng", "thanh xuân,cầu giấy,hoàng mai,nam từ liêm,khuất duy tiến,phạm hùng,hà nội", "LightTruck", "Hà Nội - Vành Đai 3" },
                    { new Guid("769cbed9-f31b-4cb1-a0a6-adc9418a7084"), new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe tải nhẹ vào nội đô giờ cao điểm Sáng", "quận 1,quận 3,quận 5,quận 10,phú nhuận,bình thạnh,tân bình,gò vấp,hồ chí minh", "LightTruck", "TP.HCM - Nội Đô" },
                    { new Guid("93c77fa1-24dd-4dc4-b483-cc5d7d7baf7e"), new TimeSpan(0, 21, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe tải nặng vào nội thành ban ngày", "hoàn kiếm,đống đa,ba đình,hai bà trưng,tây hồ,cầu giấy,hà nội", "HeavyTruck", "Hà Nội - Nội Thành" },
                    { new Guid("abb3f993-2285-4ee7-99a7-f0edd69689bc"), new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 16, 0, 0, 0), "Cấm tải nặng lưu thông giờ cao điểm Chiều", "biên hòa,long bình,amata,tam hiệp,đồng nai", "HeavyTruck", "Đồng Nai - Biên Hòa" },
                    { new Guid("ad669a84-a4d7-4781-9e3b-e5c1a108271e"), new TimeSpan(0, 8, 30, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm tải nặng lưu thông giờ cao điểm Sáng", "biên hòa,long bình,amata,tam hiệp,đồng nai", "HeavyTruck", "Đồng Nai - Biên Hòa" },
                    { new Guid("b0c0fec4-40d8-47d9-bc34-5961cff0861e"), new TimeSpan(0, 22, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe tải nặng lưu thông ban ngày vào nội đô", "quận 1,quận 3,quận 5,quận 10,phú nhuận,bình thạnh,tân bình,hồ chí minh", "HeavyTruck", "TP.HCM - Nội Đô" },
                    { new Guid("c7dc9e2a-3e95-4879-9abd-cdb5825d2dd1"), new TimeSpan(0, 8, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm Container/Xe tải nặng giờ cao điểm Sáng", "thuận an,dĩ an,thủ dầu một,mỹ phước,bến cát,bình dương", "Container", "Bình Dương - KCN (QL13/ĐT743)" },
                    { new Guid("ce4a1181-4bf8-4e8b-bdc6-56d82581d930"), new TimeSpan(0, 20, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe tải nặng vào trung tâm TP.Vũng Tàu ban ngày", "vũng tàu,bà rịa,long sơn", "HeavyTruck", "Vũng Tàu - Nội Đô" },
                    { new Guid("d6758692-662b-4334-b622-985f780088ef"), new TimeSpan(0, 19, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), "Cấm tải trung tâm Ninh Kiều giờ Chiều", "ninh kiều,cái răng,bình thủy,cần thơ", "Truck", "Cần Thơ - Ninh Kiều" },
                    { new Guid("dc4f635b-4d63-4966-84e8-f46ee91ef008"), new TimeSpan(0, 8, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm tải trung tâm Ninh Kiều giờ Sáng", "ninh kiều,cái răng,bình thủy,cần thơ", "Truck", "Cần Thơ - Ninh Kiều" },
                    { new Guid("e9a79e64-4b3f-44f5-b739-f862f35b944a"), new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 16, 30, 0, 0), "Cấm các loại xe tải giờ cao điểm Chiều", "hải châu,thanh khê,sơn trà,cẩm lệ,đà nẵng", "Truck", "Đà Nẵng - Trung Tâm" },
                    { new Guid("ef0fd657-ab79-4432-8248-583c9e3bc258"), new TimeSpan(0, 22, 0, 0, 0), new TimeSpan(0, 6, 0, 0, 0), "Cấm xe tải trên 5 tấn vào trung tâm ban ngày", "nha trang,lộc thọ,phước tiến,khánh hòa", "HeavyTruck", "Nha Trang - Trung Tâm" },
                    { new Guid("f439e9b8-658f-4d51-b1d1-c1847eb296e5"), new TimeSpan(0, 19, 30, 0, 0), new TimeSpan(0, 16, 30, 0, 0), "Cấm xe tải nhẹ giờ cao điểm Chiều", "thanh xuân,cầu giấy,hoàng mai,nam từ liêm,khuất duy tiến,phạm hùng,hà nội", "LightTruck", "Hà Nội - Vành Đai 3" }
                });

            migrationBuilder.InsertData(
                table: "VehicleTypes",
                columns: new[] { "VehicleTypeId", "Description", "VehicleTypeName" },
                values: new object[,]
                {
                    { new Guid("a0000000-0000-0000-0000-000000000001"), "Xe tải van cỡ nhỏ, được phép lưu thông trong nội đô 24/24, không bị cấm giờ.", "Xe Tải Van (500kg - 990kg)" },
                    { new Guid("a0000001-0000-0000-0000-000000000001"), "Xe tải nhỏ, phù hợp chuyển nhà, chở hàng tiêu dùng nhẹ.", "Xe Tải 1 Tấn" },
                    { new Guid("a0000001-0000-0000-0000-000000000002"), "Xe tải nhẹ phổ biến, kích thước nhỏ gọn dễ luồn lách.", "Xe Tải 1.25 Tấn" },
                    { new Guid("a0000001-0000-0000-0000-000000000003"), "Tải trọng tối ưu để vào phố ban ngày (tổng trọng tải dưới 5 tấn).", "Xe Tải 1.9 Tấn" },
                    { new Guid("a0000001-0001-0000-0000-000000000001"), "Xe tải hạng nhẹ, phù hợp phân phối hàng hóa từ kho tổng vào đại lý.", "Xe Tải 1.5 Tấn" },
                    { new Guid("a0000002-0000-0000-0000-000000000001"), "Dòng xe tải cao nhất được phép vào nội đô (có giấy phép) ở một số thành phố.", "Xe Tải 2.4 Tấn" },
                    { new Guid("a0000002-0002-0000-0000-000000000001"), "Xe tải nhẹ thùng rộng, thường bị cấm giờ cao điểm tại các thành phố lớn.", "Xe Tải 2.5 Tấn" },
                    { new Guid("a0000003-0000-0000-0000-000000000001"), "Xe tải tầm trung, phù hợp chở hàng nguyên vật liệu, nông sản liên tỉnh cự ly ngắn.", "Xe Tải 3.5 Tấn" },
                    { new Guid("a0000003-0000-0000-0000-000000000002"), "Xe tải thùng lớn, tải trọng cao, chuyên chạy tuyến Bắc - Nam hoặc liên tỉnh.", "Xe Tải 6-7 Tấn" },
                    { new Guid("a0000003-0003-0000-0000-000000000001"), "Xe tải trung thùng dài 6m2, chuyên chở sắt thép, ống nhựa, hàng cồng kềnh.", "Xe Tải 5 Tấn" },
                    { new Guid("a0000004-0000-0000-0000-000000000002"), "Xe 3 trục, tải trọng thực chở ~15 tấn, thùng dài, ổn định cao.", "Xe Tải 3 Chân (15 Tấn)" },
                    { new Guid("a0000004-0000-0000-0000-000000000003"), "Xe 4 trục, tải trọng thực chở ~18 tấn, phù hợp chở nông sản, máy móc hạng nặng.", "Xe Tải 4 Chân (18 Tấn)" },
                    { new Guid("a0000004-0000-0000-0000-000000000004"), "Xe 5 trục, tải trọng tối đa ~22 tấn, thay thế container đi các tỉnh vùng cao.", "Xe Tải 5 Chân (22 Tấn)" },
                    { new Guid("a0000004-0004-0000-0000-000000000001"), "Xe hạng nặng 2 trục, thùng dài 8m-9m, chuyên chở hàng logistics đường dài.", "Xe Tải 8 Tấn (2 Chân)" },
                    { new Guid("a0000005-0000-0000-0000-000000000001"), "Xe tải thùng bảo ôn có máy lạnh, chuyên chở thực phẩm tươi sống, vắc xin, hàng đông lạnh.", "Xe Tải Đông Lạnh (Refrigerated)" },
                    { new Guid("a0000006-0000-0000-0000-000000000001"), "Xe tải tự đổ, chuyên chở vật liệu xây dựng (cát, đá, sỏi) rời.", "Xe Ben (Dump Truck)" },
                    { new Guid("a0000006-0000-0000-0000-000000000002"), "Xe tải thùng có gắn cẩu tự hành, phù hợp chở cây cảnh, sắt thép, máy móc cần nâng hạ.", "Xe Tải Gắn Cẩu" }
                });

            migrationBuilder.InsertData(
                table: "BaseUsers",
                columns: new[] { "UserId", "AvatarUrl", "CreatedAt", "DateOfBirth", "Email", "FullName", "IsEmailVerified", "IsPhoneVerified", "LastUpdatedAt", "PasswordHash", "PhoneNumber", "RoleId", "Status", "Address_Address", "Address_Latitude", "Address_Longitude" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9098), null, "admin@system.com", "System Admin", true, true, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9098), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0909000999", new Guid("d4dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0, "Lô E2a-7, Đường D1, Khu Công Nghệ Cao, P.Long Thạnh Mỹ, TP.Thủ Đức, TP.HCM", 10.855323, 106.78524299999999 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9098), null, "staff@system.com", "Support Staff", true, true, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9098), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0909000888", new Guid("e3dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0, "Tòa nhà Bitexco, số 2 Hải Triều, Bến Nghé, Quận 1, TP.HCM", 10.771587, 106.704257 }
                });

            migrationBuilder.InsertData(
                table: "BaseUsers",
                columns: new[] { "UserId", "Address_Address", "Address_Latitude", "Address_Longitude", "AvatarUrl", "CreatedAt", "DateOfBirth", "Email", "FullName", "IsEmailVerified", "IsPhoneVerified", "LastUpdatedAt", "PasswordHash", "PhoneNumber", "RoleId", "Status" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333301"), "395 Kinh Dương Vương, An Lạc, Bình Tân, TP.HCM", 10.742353, 106.61565400000001, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), new DateTime(1995, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "danglaikp@gmail.com", "Đặng Lai KP", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0988111222", new Guid("a1dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("33333333-3333-3333-3333-333333333302"), "102 Lê Văn Việt, Hiệp Phú, TP.Thủ Đức, TP.HCM", 10.846512000000001, 106.77492100000001, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), new DateTime(1996, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "danglvhse151369@fpt.edu.vn", "Đặng LVH", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0988111333", new Guid("a1dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("33333333-3333-3333-3333-333333333311"), "QL22, Bà Điểm, Hóc Môn, TP.HCM", 10.84394, 106.612883, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "driver1@gmail.com", "Tài xế Mẫu 1", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0988000001", new Guid("a1dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("33333333-3333-3333-3333-333333333312"), "Lô II, Đường số 2, KCN Tân Bình, Tây Thạnh, Tân Phú, TP.HCM", 10.806623, 106.62635400000001, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), new DateTime(1992, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "driver2@gmail.com", "Tài xế Mẫu 2", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0988000002", new Guid("a1dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("44444444-4444-4444-4444-444444444401"), "1295 Nguyễn Thị Định, Cát Lái, TP.Thủ Đức, TP.HCM", 10.767894999999999, 106.775874, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9224), new DateTime(1985, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "voluongnhuttien@gmail.com", "Võ Lương Nhựt Tiến", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0911222333", new Guid("b2dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("44444444-4444-4444-4444-444444444411"), "456 Nguyễn Văn Linh, Tân Phú, Quận 7, TP.HCM", 10.729355, 106.721833, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9224), new DateTime(1980, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "owner1@gmail.com", "Chủ xe Mẫu 1", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0911000001", new Guid("b2dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("44444444-4444-4444-4444-444444444412"), "Đại lộ Bình Dương, Phú Thọ, Thủ Dầu Một, Bình Dương", 10.980645000000001, 106.674391, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9224), new DateTime(1982, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "owner2@gmail.com", "Chủ xe Mẫu 2", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0911000002", new Guid("b2dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("55555555-5555-5555-5555-555555555501"), "QL1A, Tam Bình, TP.Thủ Đức, TP.HCM", 10.868743, 106.74542099999999, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9279), new DateTime(1990, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoangpmse171847@fpt.edu.vn", "Hoàng PM", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0933444555", new Guid("f5dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("55555555-5555-5555-5555-555555555511"), "Đại lộ Độc Lập, An Bình, Dĩ An, Bình Dương", 10.902621, 106.747388, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9279), new DateTime(1990, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "provider1@gmail.com", "Nhà cung cấp Mẫu 1", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0933000001", new Guid("f5dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 },
                    { new Guid("55555555-5555-5555-5555-555555555512"), "Đại lộ Nguyễn Văn Linh, Khu Phố 6, Quận 8, TP.HCM", 10.716321000000001, 106.626743, null, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9279), new DateTime(1990, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "provider2@gmail.com", "Nhà cung cấp Mẫu 2", true, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$rTz6DZiEeBqhVrzF25CgTOBPf41jpn2Tg/nnIqnX8KS6uIerB/1dm", "0933000002", new Guid("f5dab1c3-6d48-4b23-8369-2d1c9c828f22"), 0 }
                });

            migrationBuilder.InsertData(
                table: "ContractTerms",
                columns: new[] { "ContractTermId", "Content", "ContractTemplateId", "Order" },
                values: new object[,]
                {
                    { new Guid("30731e42-ef97-44e2-8114-8982b8c093f2"), "Điều 8: Bất khả kháng: Các bên được miễn trừ trách nhiệm trong trường hợp thiên tai, dịch bệnh, hỏa hoạn hoặc quyết định cấm đường đột xuất của cơ quan chức năng.", new Guid("c0100001-0001-0000-0000-000000000001"), 8 },
                    { new Guid("349c2580-cca9-40a3-826e-b864bf2a1a4f"), "Điều 10: Chấm dứt hợp đồng: Bên A có quyền đơn phương chấm dứt hợp đồng và thu hồi xe nếu Bên B vi phạm nghiêm trọng các quy định an toàn hoặc gian lận.", new Guid("c0200001-0002-0000-0000-000000000001"), 10 },
                    { new Guid("42a7a699-8c64-44be-88ee-35961994a1d1"), "Điều 6: Thu nhập và Thanh toán: Thu nhập của Bên B được hệ thống tính toán tự động dựa trên doanh thu chuyến đi và được chuyển vào ví cá nhân.", new Guid("c0200001-0002-0000-0000-000000000001"), 6 },
                    { new Guid("48139239-82f3-4043-aff2-3cb1533940ce"), "Điều 1: Trách nhiệm Bên A (Chủ xe): Cam kết cung cấp phương tiện đúng chủng loại, tải trọng, sạch sẽ và đảm bảo kỹ thuật để vận hành an toàn.", new Guid("c0100001-0001-0000-0000-000000000001"), 1 },
                    { new Guid("4d6ccba1-9105-448e-b3d8-e23779d2f7a1"), "Điều 8: Trung thực: Nghiêm cấm hành vi gian lận cước phí, tự ý nhận hàng ngoài hệ thống hoặc thông đồng với khách hàng để trục lợi.", new Guid("c0200001-0002-0000-0000-000000000001"), 8 },
                    { new Guid("55003207-4a22-4d3f-8c65-564e113bc3bf"), "Điều 4: Thời gian và Địa điểm: Bên A cam kết có mặt tại điểm lấy hàng và giao hàng đúng khung giờ đã thỏa thuận trên hệ thống.", new Guid("c0100001-0001-0000-0000-000000000001"), 4 },
                    { new Guid("56252831-5c95-40e3-b595-97f7b1a11091"), "Điều 9: Phạt vi phạm: Bên nào đơn phương hủy chuyến muộn hơn thời gian quy định sẽ chịu phạt theo chính sách hủy chuyến của nền tảng.", new Guid("c0100001-0001-0000-0000-000000000001"), 9 },
                    { new Guid("56c93e1b-6dfe-4a6a-9169-24947ae62e28"), "Điều 7: Ứng xử và Thái độ: Bên B cam kết mặc đúng đồng phục (nếu có), giao tiếp lịch sự với khách hàng và hỗ trợ bốc xếp nhẹ khi cần thiết.", new Guid("c0200001-0002-0000-0000-000000000001"), 7 },
                    { new Guid("5f1a03ed-21df-406a-a4a0-622f88331c8a"), "Điều 2: Trách nhiệm Bên B (Chủ hàng): Chịu trách nhiệm về tính pháp lý của hàng hóa, đảm bảo không vận chuyển hàng cấm, hàng lậu.", new Guid("c0100001-0001-0000-0000-000000000001"), 2 },
                    { new Guid("69e39161-05b4-43cf-98ef-114bcac00996"), "Điều 10: Cam kết chung: Hai bên cam kết thực hiện đúng các điều khoản trên và tuân thủ các quy định của pháp luật Việt Nam hiện hành.", new Guid("c0100001-0001-0000-0000-000000000001"), 10 },
                    { new Guid("6b3fa344-2959-4509-8348-9109cb0e9fc3"), "Điều 3: Quy cách đóng gói: Bên B có trách nhiệm đóng gói hàng hóa chắc chắn, dán nhãn mác rõ ràng trước khi giao cho Bên A.", new Guid("c0100001-0001-0000-0000-000000000001"), 3 },
                    { new Guid("8e491e5d-83af-46bc-8495-5e59bab49f03"), "Điều 5: Bốc xếp hàng hóa: Cước vận chuyển chưa bao gồm phí bốc xếp hai đầu, trừ khi có thỏa thuận khác được ghi nhận trên đơn hàng.", new Guid("c0100001-0001-0000-0000-000000000001"), 5 },
                    { new Guid("a559c737-213d-410c-9378-4584ddd27bf5"), "Điều 9: Xử lý sự cố: Trong trường hợp xảy ra tai nạn, va quẹt, Bên B phải giữ nguyên hiện trường, báo ngay cho Bên A và cơ quan chức năng.", new Guid("c0200001-0002-0000-0000-000000000001"), 9 },
                    { new Guid("c17c8518-710f-4b1e-868d-17f734113b1b"), "Điều 7: Bảo hiểm và Đền bù: Bên A chịu trách nhiệm bồi thường 100% giá trị hàng hóa nếu xảy ra mất mát, hư hỏng do lỗi chủ quan trong quá trình vận chuyển.", new Guid("c0100001-0001-0000-0000-000000000001"), 7 },
                    { new Guid("ca141759-20fc-47ca-9908-d7878287ee87"), "Điều 1: Phạm vi hợp tác: Bên A (Chủ xe) giao phương tiện cho Bên B (Tài xế) để khai thác dịch vụ vận tải trên nền tảng.", new Guid("c0200001-0002-0000-0000-000000000001"), 1 },
                    { new Guid("ca5cf3ae-eabd-445b-8cfc-37ab7119f104"), "Điều 4: Tuân thủ luật giao thông: Bên B chịu trách nhiệm hoàn toàn về các khoản phạt vi phạm giao thông (phạt nóng và phạt nguội) phát sinh trong thời gian cầm lái.", new Guid("c0200001-0002-0000-0000-000000000001"), 4 },
                    { new Guid("e7ccaf39-4eaa-4a7d-8f87-46f71b025e06"), "Điều 5: Chi phí vận hành: Chi phí nhiên liệu, phí cầu đường (nếu không được bên thuê bao) sẽ được phân chia theo thỏa thuận cụ thể trên từng chuyến.", new Guid("c0200001-0002-0000-0000-000000000001"), 5 },
                    { new Guid("ecbaae45-25e9-4653-872e-d80f10bb47b2"), "Điều 3: Quản lý tài sản: Bên B có trách nhiệm giữ gìn vệ sinh xe, bảo quản các trang thiết bị đi kèm (kích, lốp dự phòng, bình chữa cháy).", new Guid("c0200001-0002-0000-0000-000000000001"), 3 },
                    { new Guid("f34cf2b2-626f-4377-9c79-b77c341b107e"), "Điều 2: Điều kiện Tài xế: Bên B cam kết có Giấy phép lái xe hợp lệ, đủ sức khỏe, không sử dụng rượu bia và chất kích thích khi làm việc.", new Guid("c0200001-0002-0000-0000-000000000001"), 2 },
                    { new Guid("fb37371d-86bb-4634-9d78-635b23e4628a"), "Điều 6: Thanh toán: Bên B thanh toán 100% cước phí vận chuyển qua ví điện tử của hệ thống ngay sau khi Tài xế xác nhận giao hàng thành công.", new Guid("c0100001-0001-0000-0000-000000000001"), 6 }
                });

            migrationBuilder.InsertData(
                table: "DeliveryRecordTerms",
                columns: new[] { "DeliveryRecordTermId", "Content", "DeliveryRecordTemplateId", "DisplayOrder" },
                values: new object[,]
                {
                    { new Guid("07b4896d-684e-4576-8837-1827920be390"), "Xác nhận mức nhiên liệu hoàn trả (Bù trừ chi phí nếu thiếu so với thỏa thuận).", new Guid("d0400001-0006-0000-0000-000000000001"), 7 },
                    { new Guid("0da4059b-448a-4b55-a7be-4f0356f77981"), "Hệ thống đèn (Pha, cos, xi-nhan, đèn hậu, đèn phanh) hoạt động tốt.", new Guid("d0300001-0005-0000-0000-000000000001"), 3 },
                    { new Guid("17438691-8cc5-4e31-b419-4e620caa1dd0"), "Tài xế và Kho/Chủ hàng cùng ký xác nhận vào biên bản nhận hàng.", new Guid("d0100001-0003-0000-0000-000000000001"), 10 },
                    { new Guid("19a483db-7e05-4edd-a1de-f46b1fd9c1b7"), "Ghi nhận hàng hư hỏng/thiếu hụt (nếu có) vào biên bản sự cố.", new Guid("d0200001-0004-0000-0000-000000000001"), 5 },
                    { new Guid("3361be38-1b7c-4eb6-97e5-62368d55fd17"), "Đã nhận đủ chứng từ đi đường (Hóa đơn GTGT/Phiếu vận chuyển nội bộ).", new Guid("d0100001-0003-0000-0000-000000000001"), 4 },
                    { new Guid("35212344-4e37-4f29-8e48-bbadc220fe69"), "Kiểm tra lốp xe: Không bị rách, phù, hoặc mòn bất thường.", new Guid("d0400001-0006-0000-0000-000000000001"), 2 },
                    { new Guid("3653d186-0d84-47c0-9b85-6b2b35ad1d47"), "Kiểm tra sơ bộ động cơ, không có tiếng kêu lạ hoặc báo đèn lỗi (Check Engine).", new Guid("d0400001-0006-0000-0000-000000000001"), 8 },
                    { new Guid("3aeb3b20-b5fe-4876-a1d0-0b5fc55f7a70"), "Thu hồi các chứng từ cần ký nhận (POD - Proof of Delivery) mang về.", new Guid("d0200001-0004-0000-0000-000000000001"), 7 },
                    { new Guid("3dd7bf79-76cb-4d3b-8557-1722a6e85d73"), "Kiểm tra đầy đủ dụng cụ theo xe (Con đội, bình chữa cháy,...) như lúc giao.", new Guid("d0400001-0006-0000-0000-000000000001"), 6 },
                    { new Guid("3df7737a-db73-476d-a965-d20a409f33b1"), "Tra cứu phạt nguội: Chưa ghi nhận vi phạm giao thông trong thời gian sử dụng.", new Guid("d0400001-0006-0000-0000-000000000001"), 9 },
                    { new Guid("4031f16b-08cd-48b9-8f45-d6a75b4d243d"), "Hệ thống điện: Điều hòa, còi, gạt mưa, màn hình/radio hoạt động bình thường.", new Guid("d0300001-0005-0000-0000-000000000001"), 7 },
                    { new Guid("4048ad48-6987-4b32-95a7-99201379afcf"), "Nội thất cabin: Sạch sẽ, ghế ngồi/dây đai an toàn hoạt động tốt.", new Guid("d0300001-0005-0000-0000-000000000001"), 6 },
                    { new Guid("4a8ce617-fc46-42a1-8b75-2a22c7d5eeeb"), "Bàn giao bộ giấy tờ xe gốc (Đăng ký, Đăng kiểm, Bảo hiểm TNDS, Phù hiệu).", new Guid("d0300001-0005-0000-0000-000000000001"), 1 },
                    { new Guid("4d846c80-107a-4581-bd43-346e8a5cde7b"), "Ghi nhận chỉ số Odometer (Km) và mức nhiên liệu hiện tại trên đồng hồ.", new Guid("d0300001-0005-0000-0000-000000000001"), 10 },
                    { new Guid("4ee27ef2-6b7c-4f1a-82f0-dc3b38256267"), "Bàn giao đầy đủ hóa đơn, chứng từ gốc cho người nhận.", new Guid("d0200001-0004-0000-0000-000000000001"), 6 },
                    { new Guid("552caee4-171f-4ec7-b55a-b3f74b800e94"), "Bàn giao lại đầy đủ chìa khóa xe và bộ giấy tờ xe gốc.", new Guid("d0400001-0006-0000-0000-000000000001"), 5 },
                    { new Guid("563ae3ff-a968-4a63-bdf8-c240a76b6319"), "Chụp ảnh hiện trạng hàng hóa sau khi xếp xong lên thùng xe.", new Guid("d0100001-0003-0000-0000-000000000001"), 9 },
                    { new Guid("759ce072-3890-4c3b-95b7-436392d81474"), "Nội thất cabin đã được dọn dẹp sạch sẽ, không để lại rác thải cá nhân.", new Guid("d0400001-0006-0000-0000-000000000001"), 3 },
                    { new Guid("77837252-f291-413c-97ff-622618e39c99"), "Khoang động cơ: Nước làm mát, dầu máy, dầu phanh, nước rửa kính ở mức chuẩn.", new Guid("d0300001-0005-0000-0000-000000000001"), 5 },
                    { new Guid("7dba61d5-589f-4ac5-b8ec-1731e54f1c7f"), "Sàn thùng xe/Thùng container sạch sẽ, đã được quét dọn/rửa sau khi trả hàng.", new Guid("d0400001-0006-0000-0000-000000000001"), 4 },
                    { new Guid("8aef135f-7bbe-462d-9636-ebae7f11c942"), "Hàng hóa được dỡ xuống an toàn, đúng quy trình.", new Guid("d0200001-0004-0000-0000-000000000001"), 2 },
                    { new Guid("95bd9419-19d6-4d42-a1de-1c2f8e958d6b"), "Người nhận ký, ghi rõ họ tên và đóng dấu xác nhận đã nhận đủ hàng.", new Guid("d0200001-0004-0000-0000-000000000001"), 10 },
                    { new Guid("96296b13-a6e4-43c0-b13b-2c6e85384703"), "Xác nhận tải trọng xe không vượt quá mức cho phép sau khi xếp hàng.", new Guid("d0100001-0003-0000-0000-000000000001"), 8 },
                    { new Guid("99b4d2b7-d1af-4176-9fa2-408b6f9e51f9"), "Hàng hóa đã được xếp lên xe an toàn, phân bổ trọng lượng đều.", new Guid("d0100001-0003-0000-0000-000000000001"), 5 },
                    { new Guid("a6254bf5-f6a4-469c-833a-c5f1afacfe22"), "Kiểm tra ngoại quan bao bì tại điểm giao (không vỡ, móp trong quá trình vận chuyển).", new Guid("d0200001-0004-0000-0000-000000000001"), 4 },
                    { new Guid("aa999875-e070-40ac-9e74-d7a3d1577436"), "Kiểm tra số lượng thực tế khớp với Phiếu xuất kho/Vận đơn.", new Guid("d0100001-0003-0000-0000-000000000001"), 1 },
                    { new Guid("ad628507-72a9-412b-9219-def99d98cd1f"), "Lốp xe (4 bánh + lốp dự phòng): Đủ áp suất, gai lốp tốt, đủ ốc tắc-kê.", new Guid("d0300001-0005-0000-0000-000000000001"), 4 },
                    { new Guid("ad8d2b2b-aa04-45b4-9cdf-f446d8f0f82b"), "Kiểm tra kẹp chì/niêm phong (Seal) còn nguyên vẹn trước khi mở thùng.", new Guid("d0200001-0004-0000-0000-000000000001"), 1 },
                    { new Guid("afa4103e-3590-4465-962f-01d6a042e180"), "Thu hồi Pallet/Vật tư luân chuyển (nếu có yêu cầu đổi trả).", new Guid("d0200001-0004-0000-0000-000000000001"), 8 },
                    { new Guid("c94cea7c-589e-4628-9951-b47e98c083bb"), "Kiểm đếm số lượng hàng thực nhận so với chứng từ giao hàng.", new Guid("d0200001-0004-0000-0000-000000000001"), 3 },
                    { new Guid("d59fb18f-5472-4d08-a8eb-356f810628d2"), "Kiểm tra ngoại thất: Không phát sinh vết va quẹt, móp méo mới so với biên bản giao.", new Guid("d0400001-0006-0000-0000-000000000001"), 1 },
                    { new Guid("da5d15e2-be23-4bb7-8941-82f6305ba0fc"), "Nhãn mác hàng hóa (Shipping Mark) đầy đủ, rõ ràng, đúng mã hàng.", new Guid("d0100001-0003-0000-0000-000000000001"), 3 },
                    { new Guid("e82e3f39-7195-4a6d-89f4-2aa153db8d6d"), "Dụng cụ theo xe: Con đội, tay mở lốp, bình chữa cháy, tam giác cảnh báo đầy đủ.", new Guid("d0300001-0005-0000-0000-000000000001"), 8 },
                    { new Guid("e926132d-b263-40bd-82a1-b6e317c53c63"), "Thực hiện thu hộ (COD) và xác nhận số tiền (nếu có).", new Guid("d0200001-0004-0000-0000-000000000001"), 9 },
                    { new Guid("ed064730-9fb0-4c24-9e31-e877648bb1e0"), "Thiết bị giám sát hành trình (GPS) và Camera nghị định 10 hoạt động tốt.", new Guid("d0300001-0005-0000-0000-000000000001"), 9 },
                    { new Guid("ed6fe402-85db-40c1-a8c5-dc96825e5cde"), "Kiểm tra nhiệt độ hàng hóa (đối với hàng đông lạnh/mát) đạt yêu cầu.", new Guid("d0100001-0003-0000-0000-000000000001"), 7 },
                    { new Guid("efd89ea7-5bb6-4e6b-ad34-62c0702ba692"), "Ngoại thất: Sơn vỏ không trầy xước mới, kính chắn gió/gương chiếu hậu nguyên vẹn.", new Guid("d0300001-0005-0000-0000-000000000001"), 2 },
                    { new Guid("f834df96-211a-43f1-b06b-beb6dafdf36c"), "Tài xế bàn giao lại các chứng từ phát sinh (vé cầu đường, biên lai) nếu có.", new Guid("d0400001-0006-0000-0000-000000000001"), 10 },
                    { new Guid("f9234462-dbda-4ab4-8013-f2770abaaf7d"), "Kiểm tra tình trạng bao bì: Nguyên vẹn, không móp méo, rách, ẩm ướt.", new Guid("d0100001-0003-0000-0000-000000000001"), 2 },
                    { new Guid("fc4b7935-c22e-46ed-a45c-22bcedcf91f0"), "Đã thực hiện chèn lót, chằng buộc (Lashing) chắc chắn.", new Guid("d0100001-0003-0000-0000-000000000001"), 6 }
                });

            migrationBuilder.InsertData(
                table: "Drivers",
                columns: new[] { "UserId", "DriverStatus", "HasDeclaredInitialHistory", "IsLicenseVerified", "LicenseClass", "LicenseExpiryDate", "LicenseNumber" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333301"), 0, true, true, "C", new DateTime(2030, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), "GPLX_DLKP" },
                    { new Guid("33333333-3333-3333-3333-333333333302"), 0, true, true, "C", new DateTime(2030, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), "GPLX_DLVH" },
                    { new Guid("33333333-3333-3333-3333-333333333311"), 0, true, true, "C", new DateTime(2030, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), "GPLX_S1" },
                    { new Guid("33333333-3333-3333-3333-333333333312"), 0, true, true, "B2", new DateTime(2030, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9138), "GPLX_S2" }
                });

            migrationBuilder.InsertData(
                table: "Owners",
                columns: new[] { "UserId", "AverageRating", "CompanyName", "TaxCode" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444401"), 5.0m, "Công ty Vận tải Võ Lương", "MST001" },
                    { new Guid("44444444-4444-4444-4444-444444444411"), 5.0m, "Vận tải Mẫu 1", "MST002" },
                    { new Guid("44444444-4444-4444-4444-444444444412"), 5.0m, "Vận tải Mẫu 2", "MST003" }
                });

            migrationBuilder.InsertData(
                table: "Providers",
                columns: new[] { "UserId", "AverageRating", "CompanyName", "TaxCode" },
                values: new object[,]
                {
                    { new Guid("55555555-5555-5555-5555-555555555501"), 4.9m, "Nông sản Hoàng PM", "MST_P001" },
                    { new Guid("55555555-5555-5555-5555-555555555511"), 4.9m, "Kho hàng Mẫu 1", "MST_P002" },
                    { new Guid("55555555-5555-5555-5555-555555555512"), 4.9m, "Kho hàng Mẫu 2", "MST_P003" }
                });

            migrationBuilder.InsertData(
                table: "UserDocuments",
                columns: new[] { "UserDocumentId", "BackImageHash", "BackImageUrl", "CreatedAt", "DateOfBirth", "DocumentType", "EkycLog", "ExpiryDate", "FaceMatchScore", "FrontImageHash", "FrontImageUrl", "FullName", "IdentityNumber", "IsDocumentReal", "IssueDate", "IssuePlace", "LastUpdatedAt", "LicenseClass", "PlaceOfOrigin", "PlaceOfResidence", "PortraitImageHash", "PortraitImageUrl", "RejectionReason", "Status", "UserId", "VerifiedAt" },
                values: new object[,]
                {
                    { new Guid("13209bbb-b69c-4ff8-af10-2538bbfc18ea"), null, "https://example.com/gplx_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(731), null, 1, null, new DateTime(2029, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/gplx_front.jpg", null, "GPLX572830", true, new DateTime(2024, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(731), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333302"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("1706dd1e-ffcf-4bdd-acba-cd2c9f306235"), null, "https://example.com/gplx_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(744), null, 1, null, new DateTime(2029, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/gplx_front.jpg", null, "GPLX599140", true, new DateTime(2024, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(744), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333311"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("489a1732-8b4c-4bb9-9d5e-6e3cc920592c"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(454), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "DANG LAI KP", "079095026991", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(454), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333301"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("491e9626-7229-4581-83f0-5a18445f38ed"), null, null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(749), null, 6, null, new DateTime(2026, 5, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/health_front.jpg", null, null, true, new DateTime(2025, 11, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(749), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333311"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("55d71230-20ea-484a-82e0-aea419e333a3"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(577), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "PROVIDER MAU 1", "079094095534", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(578), null, null, null, null, null, null, 0, new Guid("55555555-5555-5555-5555-555555555511"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("570e6c9d-1584-46a2-800e-e34160c185ad"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(490), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "TAI XE MAU 1", "079093482888", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(490), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333311"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("618b0771-37b7-4551-9f9d-4c1f6316aebc"), null, null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(724), null, 6, null, new DateTime(2026, 5, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/health_front.jpg", null, null, true, new DateTime(2025, 11, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(725), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333301"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("879c89b3-f8e9-4c78-a082-e7de4b96a5e9"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(510), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "CHU XE MAU 2", "079091794438", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(510), null, null, null, null, null, null, 0, new Guid("44444444-4444-4444-4444-444444444412"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("a3b8bbef-c974-4228-b348-eb76acbfc1a6"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(507), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "CHU XE MAU 1", "079098649762", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(507), null, null, null, null, null, null, 0, new Guid("44444444-4444-4444-4444-444444444411"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("a9cf434b-af16-44a9-bdca-0b078f20b72c"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(575), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "HOANG PM", "079095424761", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(575), null, null, null, null, null, null, 0, new Guid("55555555-5555-5555-5555-555555555501"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("ac21843d-2a55-4a86-9e7f-4933d0841f5d"), null, "https://example.com/gplx_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(750), null, 1, null, new DateTime(2029, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/gplx_front.jpg", null, "GPLX973047", true, new DateTime(2024, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(751), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333312"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("c71832ef-633b-4a15-9899-57baecc389c8"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(503), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "VO LUONG NHUT TIEN", "079091989104", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(503), null, null, null, null, null, null, 0, new Guid("44444444-4444-4444-4444-444444444401"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("d4a52a7b-464c-4f1d-a224-52254eda9c90"), null, "https://example.com/gplx_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(717), null, 1, null, new DateTime(2029, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/gplx_front.jpg", null, "GPLX954522", true, new DateTime(2024, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(718), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333301"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("d520ed65-d32b-4d0b-aebf-039783e432af"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(494), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "TAI XE MAU 2", "079098938598", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(494), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333312"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("e7ab4be2-c579-432c-8a36-9523aa165b12"), null, null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(754), null, 6, null, new DateTime(2026, 5, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/health_front.jpg", null, null, true, new DateTime(2025, 11, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(754), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333312"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("e89fb2ba-07c4-4514-97e9-0f0fb362c0b1"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(487), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "DANG LVH", "079091292703", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(487), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333302"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("f56faa8d-c992-4ba1-a2e5-6db0704fccd8"), null, "https://example.com/cccd_back.jpg", new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(581), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, new DateTime(2035, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/cccd_front.jpg", "PROVIDER MAU 2", "079098264280", true, new DateTime(2023, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(581), null, null, null, null, null, null, 0, new Guid("55555555-5555-5555-5555-555555555512"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) },
                    { new Guid("f760d164-5f65-4bb7-9320-ea69bbafcd76"), null, null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(742), null, 6, null, new DateTime(2026, 5, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, null, "https://example.com/health_front.jpg", null, null, true, new DateTime(2025, 11, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388), null, new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(742), null, null, null, null, null, null, 0, new Guid("33333333-3333-3333-3333-333333333302"), new DateTime(2025, 12, 23, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(388) }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "WalletId", "Balance", "CreatedAt", "Currency", "FrozenBalance", "LastUpdatedAt", "Status", "UserId" },
                values: new object[,]
                {
                    { new Guid("1d583ae1-917c-4882-b20d-375db0d61a9f"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("55555555-5555-5555-5555-555555555511") },
                    { new Guid("2f8ba451-4634-4713-89b2-78b0bded0140"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("33333333-3333-3333-3333-333333333302") },
                    { new Guid("36cac77e-a5e5-4ac3-b0a0-ebfe8134f59e"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("33333333-3333-3333-3333-333333333312") },
                    { new Guid("49ba759a-9abc-4a1a-8c49-1d7f9373e630"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("44444444-4444-4444-4444-444444444401") },
                    { new Guid("5a6bd0b4-1803-474f-af01-d93df437cc28"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("cb20f528-14d1-4701-b136-572f628b8bde"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("33333333-3333-3333-3333-333333333311") },
                    { new Guid("cda70826-b1d9-4889-9b64-f54ddfdf2b8c"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("44444444-4444-4444-4444-444444444412") },
                    { new Guid("d157107e-52e4-4436-b7bd-006b92053aa2"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("44444444-4444-4444-4444-444444444411") },
                    { new Guid("d53975f7-a0d3-4aff-8903-4e10aa95605d"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("55555555-5555-5555-5555-555555555512") },
                    { new Guid("f8195b60-a770-49c0-8c7e-41b0dff00b8a"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("fa36031e-d75e-45d4-ad4c-448169a86793"), 500000000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("33333333-3333-3333-3333-333333333301") },
                    { new Guid("fee5d867-057e-4d0a-8641-60f292b814e4"), 14900000m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), "VND", 0m, new DateTime(2025, 12, 23, 15, 6, 39, 570, DateTimeKind.Utc).AddTicks(9577), 0, new Guid("55555555-5555-5555-5555-555555555501") }
                });

            migrationBuilder.InsertData(
                table: "OwnerDriverLinks",
                columns: new[] { "OwnerDriverLinkId", "ApprovedAt", "DriverId", "OwnerId", "RequestedAt", "Status" },
                values: new object[,]
                {
                    { new Guid("4ba347b2-71db-491b-9c11-972de10d6a8a"), new DateTime(2025, 12, 14, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(805), new Guid("33333333-3333-3333-3333-333333333311"), new Guid("44444444-4444-4444-4444-444444444401"), new DateTime(2025, 12, 13, 15, 6, 39, 571, DateTimeKind.Utc).AddTicks(805), 1 },
                    { new Guid("fb05f8e6-6137-4790-b777-0e57eeb145a0"), null, new Guid("33333333-3333-3333-3333-333333333312"), new Guid("44444444-4444-4444-4444-444444444401"), new DateTime(2025, 12, 23, 13, 6, 39, 571, DateTimeKind.Utc).AddTicks(805), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaseContracts_ContractTemplateId",
                table: "BaseContracts",
                column: "ContractTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_BaseContracts_OwnerId",
                table: "BaseContracts",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_BaseUsers_RoleId",
                table: "BaseUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactTokens_TripContactId",
                table: "ContactTokens",
                column: "TripContactId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTerms_ContractTemplateId",
                table: "ContractTerms",
                column: "ContractTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryIssueImages_TripDeliveryIssueId",
                table: "DeliveryIssueImages",
                column: "TripDeliveryIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryRecords_DeliveryRecordTemplateId",
                table: "DeliveryRecords",
                column: "DeliveryRecordTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryRecordTerms_DeliveryRecordTemplateId",
                table: "DeliveryRecordTerms",
                column: "DeliveryRecordTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverActivityLogs_DriverId",
                table: "DriverActivityLogs",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverWorkSessions_DriverId_StartTime",
                table: "DriverWorkSessions",
                columns: new[] { "DriverId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_DriverWorkSessions_Status",
                table: "DriverWorkSessions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DriverWorkSessions_TripId",
                table: "DriverWorkSessions",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHistories_VehicleDocumentId",
                table: "InspectionHistories",
                column: "VehicleDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHistories_VehicleId",
                table: "InspectionHistories",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemImages_ItemId",
                table: "ItemImages",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_OwnerId",
                table: "Items",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_ProviderId",
                table: "Items",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnerDriverLinks_DriverId",
                table: "OwnerDriverLinks",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnerDriverLinks_OwnerId",
                table: "OwnerDriverLinks",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageImages_PackageId",
                table: "PackageImages",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_ItemId",
                table: "Packages",
                column: "ItemId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Packages_OwnerId",
                table: "Packages",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_PostPackageId",
                table: "Packages",
                column: "PostPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_ProviderId",
                table: "Packages",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_Packages_TripId",
                table: "Packages",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_PostContacts_PostPackageId",
                table: "PostContacts",
                column: "PostPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PostPackages_ProviderId",
                table: "PostPackages",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_PostPackages_ShippingRouteId",
                table: "PostPackages",
                column: "ShippingRouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostTripDetails_PostTripId",
                table: "PostTripDetails",
                column: "PostTripId");

            migrationBuilder.CreateIndex(
                name: "IX_PostTrips_OwnerId",
                table: "PostTrips",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_PostTrips_TripId",
                table: "PostTrips",
                column: "TripId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BaseUserUserId",
                table: "Transactions",
                column: "BaseUserUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TripId",
                table: "Transactions",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_WalletId",
                table: "Transactions",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_TripContacts_TripId",
                table: "TripContacts",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryIssues_DeliveryRecordId",
                table: "TripDeliveryIssues",
                column: "DeliveryRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryIssues_ReportedByContactId",
                table: "TripDeliveryIssues",
                column: "ReportedByContactId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryIssues_ReportedByUserId",
                table: "TripDeliveryIssues",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryIssues_TripId",
                table: "TripDeliveryIssues",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryRecords_DriverId",
                table: "TripDeliveryRecords",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryRecords_TripContactId",
                table: "TripDeliveryRecords",
                column: "TripContactId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDeliveryRecords_TripId",
                table: "TripDeliveryRecords",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDriverAssignments_DriverId",
                table: "TripDriverAssignments",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDriverAssignments_TripId",
                table: "TripDriverAssignments",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDriverContracts_CounterpartyId",
                table: "TripDriverContracts",
                column: "CounterpartyId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDriverContracts_TripId",
                table: "TripDriverContracts",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripProviderContracts_CounterpartyId",
                table: "TripProviderContracts",
                column: "CounterpartyId");

            migrationBuilder.CreateIndex(
                name: "IX_TripProviderContracts_OwnerUserId",
                table: "TripProviderContracts",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TripProviderContracts_TripId",
                table: "TripProviderContracts",
                column: "TripId",
                unique: true,
                filter: "[TripId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TripRouteSuggestions_TripId",
                table: "TripRouteSuggestions",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_OwnerId",
                table: "Trips",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_ShippingRouteId",
                table: "Trips",
                column: "ShippingRouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TripRouteId",
                table: "Trips",
                column: "TripRouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trips_VehicleId",
                table: "Trips",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSurcharge_TripDeliveryIssueId",
                table: "TripSurcharge",
                column: "TripDeliveryIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSurcharge_TripId",
                table: "TripSurcharge",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripSurcharge_TripVehicleHandoverIssueId",
                table: "TripSurcharge",
                column: "TripVehicleHandoverIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverIssueImages_TripVehicleHandoverIssueId",
                table: "TripVehicleHandoverIssueImages",
                column: "TripVehicleHandoverIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverIssues_TripVehicleHandoverRecordId",
                table: "TripVehicleHandoverIssues",
                column: "TripVehicleHandoverRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverRecords_DriverId",
                table: "TripVehicleHandoverRecords",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverRecords_OwnerId",
                table: "TripVehicleHandoverRecords",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverRecords_TripId",
                table: "TripVehicleHandoverRecords",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverRecords_VehicleId",
                table: "TripVehicleHandoverRecords",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverTermResults_DeliveryRecordTermId",
                table: "TripVehicleHandoverTermResults",
                column: "DeliveryRecordTermId");

            migrationBuilder.CreateIndex(
                name: "IX_TripVehicleHandoverTermResults_TripVehicleHandoverRecordId",
                table: "TripVehicleHandoverTermResults",
                column: "TripVehicleHandoverRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDeviceTokens_UserId",
                table: "UserDeviceTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDocuments_UserId",
                table: "UserDocuments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTokens_UserId",
                table: "UserTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserViolations_ProcessorId",
                table: "UserViolations",
                column: "ProcessorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserViolations_TripId",
                table: "UserViolations",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_UserViolations_UserId",
                table: "UserViolations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleDocuments_VehicleId",
                table: "VehicleDocuments",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleImages_VehicleId",
                table: "VehicleImages",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OwnerId",
                table: "Vehicles",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_VehicleTypeId",
                table: "Vehicles",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_UserId",
                table: "Wallets",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactTokens");

            migrationBuilder.DropTable(
                name: "ContractTerms");

            migrationBuilder.DropTable(
                name: "DeliveryIssueImages");

            migrationBuilder.DropTable(
                name: "DriverActivityLogs");

            migrationBuilder.DropTable(
                name: "DriverWorkSessions");

            migrationBuilder.DropTable(
                name: "InspectionHistories");

            migrationBuilder.DropTable(
                name: "ItemImages");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OwnerDriverLinks");

            migrationBuilder.DropTable(
                name: "PackageHandlingDetails");

            migrationBuilder.DropTable(
                name: "PackageImages");

            migrationBuilder.DropTable(
                name: "PostContacts");

            migrationBuilder.DropTable(
                name: "PostTripDetails");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "TripDriverAssignments");

            migrationBuilder.DropTable(
                name: "TripDriverContracts");

            migrationBuilder.DropTable(
                name: "TripProviderContracts");

            migrationBuilder.DropTable(
                name: "TripRouteSuggestions");

            migrationBuilder.DropTable(
                name: "TripSurcharge");

            migrationBuilder.DropTable(
                name: "TripVehicleHandoverIssueImages");

            migrationBuilder.DropTable(
                name: "TripVehicleHandoverTermResults");

            migrationBuilder.DropTable(
                name: "TruckRestrictions");

            migrationBuilder.DropTable(
                name: "UserDeviceTokens");

            migrationBuilder.DropTable(
                name: "UserDocuments");

            migrationBuilder.DropTable(
                name: "UserTokens");

            migrationBuilder.DropTable(
                name: "UserViolations");

            migrationBuilder.DropTable(
                name: "VehicleImages");

            migrationBuilder.DropTable(
                name: "VehicleDocuments");

            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.DropTable(
                name: "PostTrips");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropTable(
                name: "BaseContracts");

            migrationBuilder.DropTable(
                name: "TripDeliveryIssues");

            migrationBuilder.DropTable(
                name: "TripVehicleHandoverIssues");

            migrationBuilder.DropTable(
                name: "DeliveryRecordTerms");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "PostPackages");

            migrationBuilder.DropTable(
                name: "ContractTemplates");

            migrationBuilder.DropTable(
                name: "TripDeliveryRecords");

            migrationBuilder.DropTable(
                name: "TripVehicleHandoverRecords");

            migrationBuilder.DropTable(
                name: "Providers");

            migrationBuilder.DropTable(
                name: "TripContacts");

            migrationBuilder.DropTable(
                name: "DeliveryRecords");

            migrationBuilder.DropTable(
                name: "Drivers");

            migrationBuilder.DropTable(
                name: "Trips");

            migrationBuilder.DropTable(
                name: "DeliveryRecordTemplates");

            migrationBuilder.DropTable(
                name: "ShippingRoutes");

            migrationBuilder.DropTable(
                name: "TripRoutes");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Owners");

            migrationBuilder.DropTable(
                name: "VehicleTypes");

            migrationBuilder.DropTable(
                name: "BaseUsers");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
