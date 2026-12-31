using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertySearchTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PropertyAcquisitionCriteria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    AcquisitionCriteriaTypeId = table.Column<int>(type: "int", nullable: false),
                    AcquisitionCriteriaSubTypeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAcquisitionCriteria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAcquisitionCriteria_Property_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Property",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PropertyPhysicalDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    PropertyAddressId = table.Column<int>(type: "int", nullable: true),
                    Building = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SqFeet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    YearBuilt = table.Column<short>(type: "smallint", nullable: true),
                    YearRenovated = table.Column<int>(type: "int", nullable: true),
                    LotSize = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Stories = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FloorPlates = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Elevators = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParkingRatio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TotalParking = table.Column<int>(type: "int", nullable: true),
                    ParkingStalls = table.Column<int>(type: "int", nullable: true),
                    ZoningType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ZoningTypeId = table.Column<int>(type: "int", nullable: true),
                    BuildingClassId = table.Column<int>(type: "int", nullable: true),
                    AvailableSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Occupancy = table.Column<int>(type: "int", nullable: true),
                    LoadFactorPercent = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    OperatingExpensesPerSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OwnershipInterestTypeId = table.Column<int>(type: "int", nullable: true),
                    OfficePercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    ClearHeightMinMax = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DockHighDoors = table.Column<int>(type: "int", nullable: true),
                    GradeLevelDoors = table.Column<int>(type: "int", nullable: true),
                    ColumnSpacingFt = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TruckCourtDepthFt = table.Column<int>(type: "int", nullable: true),
                    OutdoorStorageSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FloorLoadingPSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SprinklerTypeId = table.Column<int>(type: "int", nullable: true),
                    PowerSupply = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InlineSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FrontageFt = table.Column<int>(type: "int", nullable: true),
                    TrafficCount = table.Column<int>(type: "int", nullable: true),
                    CoTenancyClauses = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SignageRightsId = table.Column<int>(type: "int", nullable: true),
                    AvgUnitSizeSf = table.Column<int>(type: "int", nullable: true),
                    AvgRentMo = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TwelveMonthLeaseExp = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DevelopableAcres = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    EntitlementId = table.Column<int>(type: "int", nullable: true),
                    TopographyId = table.Column<int>(type: "int", nullable: true),
                    AccessFrontage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HighestBestUse = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LotDimensions = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Beds = table.Column<int>(type: "int", nullable: true),
                    Rooms = table.Column<int>(type: "int", nullable: true),
                    OperatingRooms = table.Column<int>(type: "int", nullable: true),
                    MeetingSpaceSf = table.Column<int>(type: "int", nullable: true),
                    FbOutlets = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ClimateControlledId = table.Column<int>(type: "int", nullable: true),
                    DriveupAccessId = table.Column<int>(type: "int", nullable: true),
                    PueRatio = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    PowerCapacityMw = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailablePowerMw = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CoolingRedundancyId = table.Column<int>(type: "int", nullable: true),
                    GeneratorBackupId = table.Column<int>(type: "int", nullable: true),
                    NoOfStages = table.Column<int>(type: "int", nullable: true),
                    CeilingHeightFt = table.Column<int>(type: "int", nullable: true),
                    LoadingDockId = table.Column<int>(type: "int", nullable: true),
                    PowerSupplyAmps = table.Column<int>(type: "int", nullable: true),
                    DressingRooms = table.Column<int>(type: "int", nullable: true),
                    OfficeSf = table.Column<int>(type: "int", nullable: true),
                    PetPolicyId = table.Column<int>(type: "int", nullable: true),
                    GrossLeasableArea = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailableGLA = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalUnits = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailableUnits = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAcres = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    BuildingSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailableBuildingSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalRooms = table.Column<int>(type: "int", nullable: true),
                    AvailableRooms = table.Column<int>(type: "int", nullable: true),
                    WhiteSpaceSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailableWhiteSpaceSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StageSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailableStageSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyPhysicalDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyPhysicalDetails_PropertyAddress_PropertyAddressId",
                        column: x => x.PropertyAddressId,
                        principalTable: "PropertyAddress",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PropertyPhysicalDetails_Property_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Property",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAcquisitionCriteria_PropertyId_AcquisitionCriteriaTypeId_AcquisitionCriteriaSubTypeId",
                table: "PropertyAcquisitionCriteria",
                columns: new[] { "PropertyId", "AcquisitionCriteriaTypeId", "AcquisitionCriteriaSubTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PropertyPhysicalDetails_PropertyAddressId",
                table: "PropertyPhysicalDetails",
                column: "PropertyAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyPhysicalDetails_PropertyId",
                table: "PropertyPhysicalDetails",
                column: "PropertyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PropertyAcquisitionCriteria");

            migrationBuilder.DropTable(
                name: "PropertyPhysicalDetails");
        }
    }
}
