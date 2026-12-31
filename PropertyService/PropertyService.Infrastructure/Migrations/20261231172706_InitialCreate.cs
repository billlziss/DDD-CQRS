using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DocumentVaultListingPageAccess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndustryRoleId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PropertyId = table.Column<int>(type: "int", nullable: true),
                    Access = table.Column<int>(type: "int", nullable: true),
                    HasDefaultAccess = table.Column<bool>(type: "bit", nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectedBy = table.Column<int>(type: "int", nullable: true),
                    RejectedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentVaultListingPageAccess", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FavoriteProperty",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: false),
                    Favorite = table.Column<bool>(type: "bit", nullable: false),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteProperty", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ListingPageAccess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndustryRoleId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Access = table.Column<int>(type: "int", nullable: true),
                    HasDefaultAccess = table.Column<bool>(type: "bit", nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectedBy = table.Column<int>(type: "int", nullable: true),
                    RejectedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingPageAccess", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OeplPropertyTracker",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Device = table.Column<int>(type: "int", nullable: false),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OeplPropertyTracker", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Property",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PropertyContent = table.Column<string>(type: "text", nullable: true),
                    CDDescription = table.Column<string>(type: "text", nullable: true),
                    FeaturedImage = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    BannerImage = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    FeaturedImageAltText = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    BannerImageAltText = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    URLSlug = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    PrivateURL = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    PrivateURLSlug = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    HashId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PropertyStatusId = table.Column<int>(type: "int", nullable: true),
                    StatusDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EntityStatusId = table.Column<int>(type: "int", nullable: false),
                    SaveStatusId = table.Column<int>(type: "int", nullable: false),
                    FeaturedHome = table.Column<int>(type: "int", nullable: false),
                    PrivateList = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    FeaturedCloseDeal = table.Column<int>(type: "int", nullable: false),
                    FeaturedCloseDealOrder = table.Column<int>(type: "int", nullable: false),
                    Occupancy = table.Column<int>(type: "int", nullable: false),
                    APN = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    MainVideo = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    ReportDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    IsCollab = table.Column<bool>(type: "bit", nullable: true),
                    CollabStatus = table.Column<short>(type: "smallint", nullable: false),
                    ShowVideoInPageBanner = table.Column<bool>(type: "bit", nullable: false),
                    ShowVideoInPhotoReel = table.Column<bool>(type: "bit", nullable: false),
                    IsImageRight = table.Column<bool>(type: "bit", nullable: false),
                    ImageRightDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageRightBy = table.Column<int>(type: "int", nullable: false),
                    EncumbranceTypeId = table.Column<int>(type: "int", nullable: false),
                    HotelAssetTypeId = table.Column<int>(type: "int", nullable: false),
                    HotelClassificationTypeId = table.Column<int>(type: "int", nullable: false),
                    LaborTypeId = table.Column<int>(type: "int", nullable: false),
                    OwnershipInterestTypeId = table.Column<int>(type: "int", nullable: false),
                    LeaseCategoryId = table.Column<int>(type: "int", nullable: true),
                    IsMigrated = table.Column<bool>(type: "bit", nullable: true),
                    IsDocumentVaultNotificationEnabled = table.Column<bool>(type: "bit", nullable: true),
                    IsCustomWebsite = table.Column<bool>(type: "bit", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Property", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAddress",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SubMarket = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(18,8)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(18,8)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAddress", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAgents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    AgentId = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                    EntityStatusId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IsNotificationEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsCANotificationEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsAdditionalAgent = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ListingPageAccess = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAgents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyFinancialDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PricePSF = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AskingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AcresPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsUnpriced = table.Column<bool>(type: "bit", nullable: false),
                    IsConfidential = table.Column<bool>(type: "bit", nullable: false),
                    IsSaleConfidentialPSF = table.Column<bool>(type: "bit", nullable: false),
                    T12CapRate = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    InPlaceCapRate = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Year1CapRate = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    MarkToMarketCapRate = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    StabilizedCapRate = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    InPlaceNOI = table.Column<int>(type: "int", nullable: true),
                    Year1NOI = table.Column<int>(type: "int", nullable: true),
                    T12NOI = table.Column<int>(type: "int", nullable: true),
                    StabilizedNOI = table.Column<int>(type: "int", nullable: true),
                    InPlaceRents = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MarketRents = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AvgInPlaceRentsBelowMarket = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InvestmentPeriod = table.Column<int>(type: "int", nullable: true),
                    LeveredIRR = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    UnleveredIRR = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    ReturnOnCost = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    CashOnCash = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Yr10EquityMultiple = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    YrlRR10 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GRM = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    PotentialGRM = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Walt = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CapitalInvested = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ADR = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RevPAR = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFinancialDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyHighlights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    EntityStatusId = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Field = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SortingOrder = table.Column<short>(type: "smallint", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyHighlights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyListingSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    PrivacyLevelId = table.Column<int>(type: "int", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyListingSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamSubCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSubCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TourRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserLicense",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLicense", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    EntityStatusId = table.Column<int>(type: "int", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    PropertyId = table.Column<int>(type: "int", nullable: true),
                    RelatedUserId = table.Column<int>(type: "int", nullable: true),
                    ConfigurationId = table.Column<int>(type: "int", nullable: true),
                    AdditionalData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HostedConfigurationId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsightId = table.Column<int>(type: "int", nullable: true),
                    DDRequestedId = table.Column<int>(type: "int", nullable: true),
                    InsightPageId = table.Column<int>(type: "int", nullable: true),
                    ListingPageId = table.Column<int>(type: "int", nullable: true),
                    NoteMentionedId = table.Column<int>(type: "int", nullable: true),
                    OMRequestedId = table.Column<int>(type: "int", nullable: true),
                    PrivacyPageRequestedId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserNotifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTeamCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TeamCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTeamCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserTeamCategories_TeamSubCategory_TeamCategoryId",
                        column: x => x.TeamCategoryId,
                        principalTable: "TeamSubCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultListingPageAccess_IndustryRoleId_PropertyId",
                table: "DocumentVaultListingPageAccess",
                columns: new[] { "IndustryRoleId", "PropertyId" },
                filter: "[IndustryRoleId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultListingPageAccess_PropertyId",
                table: "DocumentVaultListingPageAccess",
                column: "PropertyId",
                filter: "[PropertyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentVaultListingPageAccess_UserId_PropertyId",
                table: "DocumentVaultListingPageAccess",
                columns: new[] { "UserId", "PropertyId" },
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteProperty_AdminId_PropertyId",
                table: "FavoriteProperty",
                columns: new[] { "AdminId", "PropertyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteProperty_ConfigurationId",
                table: "FavoriteProperty",
                column: "ConfigurationId",
                filter: "[ConfigurationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteProperty_PropertyId",
                table: "FavoriteProperty",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPageAccess_ConfigurationId",
                table: "ListingPageAccess",
                column: "ConfigurationId",
                filter: "[ConfigurationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPageAccess_IndustryRoleId_ConfigurationId",
                table: "ListingPageAccess",
                columns: new[] { "IndustryRoleId", "ConfigurationId" },
                filter: "[IndustryRoleId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPageAccess_UserId_ConfigurationId",
                table: "ListingPageAccess",
                columns: new[] { "UserId", "ConfigurationId" },
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OeplPropertyTracker_ConfigurationId",
                table: "OeplPropertyTracker",
                column: "ConfigurationId",
                filter: "[ConfigurationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OeplPropertyTracker_PropertyId",
                table: "OeplPropertyTracker",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_OeplPropertyTracker_UserId",
                table: "OeplPropertyTracker",
                column: "UserId",
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Property_ConfigurationId",
                table: "Property",
                column: "ConfigurationId",
                filter: "[ConfigurationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Property_HashId",
                table: "Property",
                column: "HashId",
                filter: "[HashId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Property_PropertyStatusId",
                table: "Property",
                column: "PropertyStatusId",
                filter: "[PropertyStatusId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Property_URLSlug",
                table: "Property",
                column: "URLSlug",
                filter: "[URLSlug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAddress_City",
                table: "PropertyAddress",
                column: "City",
                filter: "[City] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAddress_PropertyId",
                table: "PropertyAddress",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAddress_State",
                table: "PropertyAddress",
                column: "State",
                filter: "[State] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAddress_ZipCode",
                table: "PropertyAddress",
                column: "ZipCode",
                filter: "[ZipCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAgents_AgentId",
                table: "PropertyAgents",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAgents_PropertyId",
                table: "PropertyAgents",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAgents_PropertyId_EntityStatusId",
                table: "PropertyAgents",
                columns: new[] { "PropertyId", "EntityStatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFinancialDetails_PropertyId",
                table: "PropertyFinancialDetails",
                column: "PropertyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PropertyHighlights_PropertyId",
                table: "PropertyHighlights",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyHighlights_PropertyId_EntityStatusId",
                table: "PropertyHighlights",
                columns: new[] { "PropertyId", "EntityStatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyHighlights_PropertyId_SortingOrder",
                table: "PropertyHighlights",
                columns: new[] { "PropertyId", "SortingOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyListingSetting_PropertyId",
                table: "PropertyListingSetting",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_CreatedDate",
                table: "TourRequests",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_PropertyId",
                table: "TourRequests",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_PropertyId_CreatedDate",
                table: "TourRequests",
                columns: new[] { "PropertyId", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_TourRequests_UserId",
                table: "TourRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_ConfigurationId",
                table: "UserNotifications",
                column: "ConfigurationId",
                filter: "[ConfigurationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_TypeId",
                table: "UserNotifications",
                column: "TypeId",
                filter: "[TypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifications_UserId",
                table: "UserNotifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTeamCategories_TeamCategoryId",
                table: "UserTeamCategories",
                column: "TeamCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentVaultListingPageAccess");

            migrationBuilder.DropTable(
                name: "FavoriteProperty");

            migrationBuilder.DropTable(
                name: "ListingPageAccess");

            migrationBuilder.DropTable(
                name: "OeplPropertyTracker");

            migrationBuilder.DropTable(
                name: "Property");

            migrationBuilder.DropTable(
                name: "PropertyAddress");

            migrationBuilder.DropTable(
                name: "PropertyAgents");

            migrationBuilder.DropTable(
                name: "PropertyFinancialDetails");

            migrationBuilder.DropTable(
                name: "PropertyHighlights");

            migrationBuilder.DropTable(
                name: "PropertyListingSetting");

            migrationBuilder.DropTable(
                name: "TourRequests");

            migrationBuilder.DropTable(
                name: "UserLicense");

            migrationBuilder.DropTable(
                name: "UserNotifications");

            migrationBuilder.DropTable(
                name: "UserTeamCategories");

            migrationBuilder.DropTable(
                name: "TeamSubCategory");
        }
    }
}
