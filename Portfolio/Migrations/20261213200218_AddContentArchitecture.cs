using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Portfolio.Migrations
{
    /// <inheritdoc />
    public partial class AddContentArchitecture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Technologies",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IconAssetId",
                table: "Technologies",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Technologies",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPortfolioTechnology",
                table: "Technologies",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "TechnologyAreaId",
                table: "Technologies",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "SiteSettings",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LogoAssetId",
                table: "SiteSettings",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProfileImageAssetId",
                table: "SiteSettings",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResumeAssetId",
                table: "SiteSettings",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Projects",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "Projects",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "EndDate",
                table: "Projects",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PlayUrl",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjectCategoryId",
                table: "Projects",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RepositoryUrl",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "StartDate",
                table: "Projects",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "Projects",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<int>(
                name: "CertificateAssetId",
                table: "Languages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralLevel",
                table: "Languages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Listening",
                table: "Languages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reading",
                table: "Languages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Speaking",
                table: "Languages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Writing",
                table: "Languages",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AboutContentBlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutContentBlocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BlobUrl = table.Column<string>(type: "text", nullable: false),
                    OriginalFileName = table.Column<string>(type: "text", nullable: false),
                    ContentType = table.Column<string>(type: "text", nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Kind = table.Column<string>(type: "text", nullable: false),
                    DeletionStatus = table.Column<string>(type: "text", nullable: false),
                    DeleteAttempts = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeleteRequestedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastDeleteError = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Icon = table.Column<string>(type: "text", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsVisible = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slug = table.Column<string>(type: "text", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slug = table.Column<string>(type: "text", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectContentBlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectContentBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectContentBlocks_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteLanguages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    NativeName = table.Column<string>(type: "text", nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteLanguages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Key = table.Column<string>(type: "text", nullable: false),
                    Route = table.Column<string>(type: "text", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsVisible = table.Column<bool>(type: "boolean", nullable: false),
                    ShowInNavigation = table.Column<bool>(type: "boolean", nullable: false),
                    IsProtected = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SoftSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftSkills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TechnologyAreas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Icon = table.Column<string>(type: "text", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnologyAreas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ThemeSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PrimaryColor1 = table.Column<string>(type: "text", nullable: false),
                    PrimaryColor2 = table.Column<string>(type: "text", nullable: false),
                    PrimaryColor3 = table.Column<string>(type: "text", nullable: false),
                    FixedBlack = table.Column<string>(type: "text", nullable: false),
                    FixedWhite = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThemeSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AboutSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProfileAssetId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AboutSettings_Assets_ProfileAssetId",
                        column: x => x.ProfileAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FontSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HeadingFontAssetId = table.Column<int>(type: "integer", nullable: true),
                    DescriptionFontAssetId = table.Column<int>(type: "integer", nullable: true),
                    HeadingFontFamily = table.Column<string>(type: "text", nullable: true),
                    DescriptionFontFamily = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FontSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FontSettings_Assets_DescriptionFontAssetId",
                        column: x => x.DescriptionFontAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FontSettings_Assets_HeadingFontAssetId",
                        column: x => x.HeadingFontAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    MediaType = table.Column<string>(type: "text", nullable: false),
                    AssetId = table.Column<int>(type: "integer", nullable: true),
                    ExternalUrl = table.Column<string>(type: "text", nullable: true),
                    Caption = table.Column<string>(type: "text", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectMedia", x => x.Id);
                    table.CheckConstraint("CK_ProjectMedia_Source", "(\"MediaType\" = 'Image' AND \"AssetId\" IS NOT NULL AND \"ExternalUrl\" IS NULL) OR (\"MediaType\" = 'YouTube' AND \"AssetId\" IS NULL AND \"ExternalUrl\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ProjectMedia_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectMedia_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Experiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperienceCategoryId = table.Column<int>(type: "integer", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true),
                    LinkedInUrl = table.Column<string>(type: "text", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experiences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Experiences_ExperienceCategories_ExperienceCategoryId",
                        column: x => x.ExperienceCategoryId,
                        principalTable: "ExperienceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AboutContentBlockTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AboutContentBlockId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutContentBlockTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AboutContentBlockTranslations_AboutContentBlocks_AboutConte~",
                        column: x => x.AboutContentBlockId,
                        principalTable: "AboutContentBlocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AboutContentBlockTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContactLinkTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContactLinkId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactLinkTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactLinkTranslations_ContactLinks_ContactLinkId",
                        column: x => x.ContactLinkId,
                        principalTable: "ContactLinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContactLinkTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceCategoryTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperienceCategoryId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceCategoryTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceCategoryTranslations_ExperienceCategories_Experie~",
                        column: x => x.ExperienceCategoryId,
                        principalTable: "ExperienceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExperienceCategoryTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LanguageTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LanguageId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    GeneralLevel = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LanguageTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LanguageTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LanguageTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectCategoryTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectCategoryId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectCategoryTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectCategoryTranslations_ProjectCategories_ProjectCatego~",
                        column: x => x.ProjectCategoryId,
                        principalTable: "ProjectCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectCategoryTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectContentBlockTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectContentBlockId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectContentBlockTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectContentBlockTranslations_ProjectContentBlocks_Projec~",
                        column: x => x.ProjectContentBlockId,
                        principalTable: "ProjectContentBlocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectContentBlockTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Organization = table.Column<string>(type: "text", nullable: true),
                    ShortDescription = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectTranslations_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettingsTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SiteSettingsId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    SiteName = table.Column<string>(type: "text", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    ProfessionalTitle = table.Column<string>(type: "text", nullable: true),
                    HeroTitle = table.Column<string>(type: "text", nullable: true),
                    HeroDescription = table.Column<string>(type: "text", nullable: true),
                    SeoTitle = table.Column<string>(type: "text", nullable: true),
                    SeoDescription = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettingsTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteSettingsTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiteSettingsTranslations_SiteSettings_SiteSettingsId",
                        column: x => x.SiteSettingsId,
                        principalTable: "SiteSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TechnologyTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TechnologyId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnologyTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnologyTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TechnologyTranslations_Technologies_TechnologyId",
                        column: x => x.TechnologyId,
                        principalTable: "Technologies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteSectionTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SiteSectionId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    NavigationLabel = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSectionTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteSectionTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiteSectionTranslations_SiteSections_SiteSectionId",
                        column: x => x.SiteSectionId,
                        principalTable: "SiteSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SoftSkillTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SoftSkillId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftSkillTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SoftSkillTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SoftSkillTranslations_SoftSkills_SoftSkillId",
                        column: x => x.SoftSkillId,
                        principalTable: "SoftSkills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TechnologyAreaTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TechnologyAreaId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnologyAreaTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnologyAreaTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TechnologyAreaTranslations_TechnologyAreas_TechnologyAreaId",
                        column: x => x.TechnologyAreaId,
                        principalTable: "TechnologyAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceContentBlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperienceId = table.Column<int>(type: "integer", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceContentBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceContentBlocks_Experiences_ExperienceId",
                        column: x => x.ExperienceId,
                        principalTable: "Experiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperienceId = table.Column<int>(type: "integer", nullable: false),
                    MediaType = table.Column<string>(type: "text", nullable: false),
                    AssetId = table.Column<int>(type: "integer", nullable: true),
                    ExternalUrl = table.Column<string>(type: "text", nullable: true),
                    Caption = table.Column<string>(type: "text", nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceMedia", x => x.Id);
                    table.CheckConstraint("CK_ExperienceMedia_Source", "(\"MediaType\" = 'Image' AND \"AssetId\" IS NOT NULL AND \"ExternalUrl\" IS NULL) OR (\"MediaType\" = 'YouTube' AND \"AssetId\" IS NULL AND \"ExternalUrl\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ExperienceMedia_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExperienceMedia_Experiences_ExperienceId",
                        column: x => x.ExperienceId,
                        principalTable: "Experiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceProjects",
                columns: table => new
                {
                    ExperienceId = table.Column<int>(type: "integer", nullable: false),
                    ProjectId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceProjects", x => new { x.ExperienceId, x.ProjectId });
                    table.ForeignKey(
                        name: "FK_ExperienceProjects_Experiences_ExperienceId",
                        column: x => x.ExperienceId,
                        principalTable: "Experiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExperienceProjects_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperienceId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Institution = table.Column<string>(type: "text", nullable: true),
                    ShortDescription = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceTranslations_Experiences_ExperienceId",
                        column: x => x.ExperienceId,
                        principalTable: "Experiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExperienceTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceContentBlockTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExperienceContentBlockId = table.Column<int>(type: "integer", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceContentBlockTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperienceContentBlockTranslations_ExperienceContentBlocks_~",
                        column: x => x.ExperienceContentBlockId,
                        principalTable: "ExperienceContentBlocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExperienceContentBlockTranslations_SiteLanguages_SiteLangua~",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CertificateAssetId", "GeneralLevel", "Listening", "Reading", "Speaking", "Writing" },
                values: new object[] { null, null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CertificateAssetId", "GeneralLevel", "Listening", "Reading", "Speaking", "Writing" },
                values: new object[] { null, null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DisplayName", "LogoAssetId", "ProfileImageAssetId", "ResumeAssetId" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.UpdateData(
                table: "Technologies",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "DisplayOrder", "IconAssetId", "IsActive", "IsPortfolioTechnology", "TechnologyAreaId" },
                values: new object[] { 0, null, true, true, null });

            migrationBuilder.CreateIndex(
                name: "IX_Technologies_IconAssetId",
                table: "Technologies",
                column: "IconAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Technologies_TechnologyAreaId",
                table: "Technologies",
                column: "TechnologyAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettings_LogoAssetId",
                table: "SiteSettings",
                column: "LogoAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettings_ProfileImageAssetId",
                table: "SiteSettings",
                column: "ProfileImageAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettings_ResumeAssetId",
                table: "SiteSettings",
                column: "ResumeAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProjectCategoryId",
                table: "Projects",
                column: "ProjectCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Slug",
                table: "Projects",
                column: "Slug",
                unique: true,
                filter: "\"Slug\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Languages_CertificateAssetId",
                table: "Languages",
                column: "CertificateAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutContentBlockTranslations_AboutContentBlockId_SiteLangu~",
                table: "AboutContentBlockTranslations",
                columns: new[] { "AboutContentBlockId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AboutContentBlockTranslations_SiteLanguageId",
                table: "AboutContentBlockTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutSettings_ProfileAssetId",
                table: "AboutSettings",
                column: "ProfileAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_BlobUrl",
                table: "Assets",
                column: "BlobUrl",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactLinkTranslations_ContactLinkId_SiteLanguageId",
                table: "ContactLinkTranslations",
                columns: new[] { "ContactLinkId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactLinkTranslations_SiteLanguageId",
                table: "ContactLinkTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceCategories_Slug",
                table: "ExperienceCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceCategoryTranslations_ExperienceCategoryId_SiteLan~",
                table: "ExperienceCategoryTranslations",
                columns: new[] { "ExperienceCategoryId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceCategoryTranslations_SiteLanguageId",
                table: "ExperienceCategoryTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceContentBlocks_ExperienceId",
                table: "ExperienceContentBlocks",
                column: "ExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceContentBlockTranslations_ExperienceContentBlockId~",
                table: "ExperienceContentBlockTranslations",
                columns: new[] { "ExperienceContentBlockId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceContentBlockTranslations_SiteLanguageId",
                table: "ExperienceContentBlockTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceMedia_AssetId",
                table: "ExperienceMedia",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceMedia_ExperienceId",
                table: "ExperienceMedia",
                column: "ExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceProjects_ProjectId",
                table: "ExperienceProjects",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Experiences_ExperienceCategoryId",
                table: "Experiences",
                column: "ExperienceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceTranslations_ExperienceId_SiteLanguageId",
                table: "ExperienceTranslations",
                columns: new[] { "ExperienceId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceTranslations_SiteLanguageId",
                table: "ExperienceTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_FontSettings_DescriptionFontAssetId",
                table: "FontSettings",
                column: "DescriptionFontAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_FontSettings_HeadingFontAssetId",
                table: "FontSettings",
                column: "HeadingFontAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_LanguageTranslations_LanguageId_SiteLanguageId",
                table: "LanguageTranslations",
                columns: new[] { "LanguageId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LanguageTranslations_SiteLanguageId",
                table: "LanguageTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectCategories_Slug",
                table: "ProjectCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectCategoryTranslations_ProjectCategoryId_SiteLanguageId",
                table: "ProjectCategoryTranslations",
                columns: new[] { "ProjectCategoryId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectCategoryTranslations_SiteLanguageId",
                table: "ProjectCategoryTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectContentBlocks_ProjectId",
                table: "ProjectContentBlocks",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectContentBlockTranslations_ProjectContentBlockId_SiteL~",
                table: "ProjectContentBlockTranslations",
                columns: new[] { "ProjectContentBlockId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectContentBlockTranslations_SiteLanguageId",
                table: "ProjectContentBlockTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMedia_AssetId",
                table: "ProjectMedia",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMedia_ProjectId",
                table: "ProjectMedia",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectTranslations_ProjectId_SiteLanguageId",
                table: "ProjectTranslations",
                columns: new[] { "ProjectId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectTranslations_SiteLanguageId",
                table: "ProjectTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteLanguages_Code",
                table: "SiteLanguages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteLanguages_IsDefault",
                table: "SiteLanguages",
                column: "IsDefault",
                unique: true,
                filter: "\"IsDefault\" = TRUE");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSections_Key",
                table: "SiteSections",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteSectionTranslations_SiteLanguageId",
                table: "SiteSectionTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSectionTranslations_SiteSectionId_SiteLanguageId",
                table: "SiteSectionTranslations",
                columns: new[] { "SiteSectionId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettingsTranslations_SiteLanguageId",
                table: "SiteSettingsTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettingsTranslations_SiteSettingsId_SiteLanguageId",
                table: "SiteSettingsTranslations",
                columns: new[] { "SiteSettingsId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SoftSkillTranslations_SiteLanguageId",
                table: "SoftSkillTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SoftSkillTranslations_SoftSkillId_SiteLanguageId",
                table: "SoftSkillTranslations",
                columns: new[] { "SoftSkillId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechnologyAreaTranslations_SiteLanguageId",
                table: "TechnologyAreaTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnologyAreaTranslations_TechnologyAreaId_SiteLanguageId",
                table: "TechnologyAreaTranslations",
                columns: new[] { "TechnologyAreaId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechnologyTranslations_SiteLanguageId",
                table: "TechnologyTranslations",
                column: "SiteLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnologyTranslations_TechnologyId_SiteLanguageId",
                table: "TechnologyTranslations",
                columns: new[] { "TechnologyId", "SiteLanguageId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Languages_Assets_CertificateAssetId",
                table: "Languages",
                column: "CertificateAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_ProjectCategories_ProjectCategoryId",
                table: "Projects",
                column: "ProjectCategoryId",
                principalTable: "ProjectCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteSettings_Assets_LogoAssetId",
                table: "SiteSettings",
                column: "LogoAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteSettings_Assets_ProfileImageAssetId",
                table: "SiteSettings",
                column: "ProfileImageAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SiteSettings_Assets_ResumeAssetId",
                table: "SiteSettings",
                column: "ResumeAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technologies_Assets_IconAssetId",
                table: "Technologies",
                column: "IconAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technologies_TechnologyAreas_TechnologyAreaId",
                table: "Technologies",
                column: "TechnologyAreaId",
                principalTable: "TechnologyAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Languages_Assets_CertificateAssetId",
                table: "Languages");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_ProjectCategories_ProjectCategoryId",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteSettings_Assets_LogoAssetId",
                table: "SiteSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteSettings_Assets_ProfileImageAssetId",
                table: "SiteSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_SiteSettings_Assets_ResumeAssetId",
                table: "SiteSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_Technologies_Assets_IconAssetId",
                table: "Technologies");

            migrationBuilder.DropForeignKey(
                name: "FK_Technologies_TechnologyAreas_TechnologyAreaId",
                table: "Technologies");

            migrationBuilder.DropTable(
                name: "AboutContentBlockTranslations");

            migrationBuilder.DropTable(
                name: "AboutSettings");

            migrationBuilder.DropTable(
                name: "ContactLinkTranslations");

            migrationBuilder.DropTable(
                name: "ExperienceCategoryTranslations");

            migrationBuilder.DropTable(
                name: "ExperienceContentBlockTranslations");

            migrationBuilder.DropTable(
                name: "ExperienceMedia");

            migrationBuilder.DropTable(
                name: "ExperienceProjects");

            migrationBuilder.DropTable(
                name: "ExperienceTranslations");

            migrationBuilder.DropTable(
                name: "FontSettings");

            migrationBuilder.DropTable(
                name: "LanguageTranslations");

            migrationBuilder.DropTable(
                name: "ProjectCategoryTranslations");

            migrationBuilder.DropTable(
                name: "ProjectContentBlockTranslations");

            migrationBuilder.DropTable(
                name: "ProjectMedia");

            migrationBuilder.DropTable(
                name: "ProjectTranslations");

            migrationBuilder.DropTable(
                name: "SiteSectionTranslations");

            migrationBuilder.DropTable(
                name: "SiteSettingsTranslations");

            migrationBuilder.DropTable(
                name: "SoftSkillTranslations");

            migrationBuilder.DropTable(
                name: "TechnologyAreaTranslations");

            migrationBuilder.DropTable(
                name: "TechnologyTranslations");

            migrationBuilder.DropTable(
                name: "ThemeSettings");

            migrationBuilder.DropTable(
                name: "AboutContentBlocks");

            migrationBuilder.DropTable(
                name: "ContactLinks");

            migrationBuilder.DropTable(
                name: "ExperienceContentBlocks");

            migrationBuilder.DropTable(
                name: "ProjectCategories");

            migrationBuilder.DropTable(
                name: "ProjectContentBlocks");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "SiteSections");

            migrationBuilder.DropTable(
                name: "SoftSkills");

            migrationBuilder.DropTable(
                name: "TechnologyAreas");

            migrationBuilder.DropTable(
                name: "SiteLanguages");

            migrationBuilder.DropTable(
                name: "Experiences");

            migrationBuilder.DropTable(
                name: "ExperienceCategories");

            migrationBuilder.DropIndex(
                name: "IX_Technologies_IconAssetId",
                table: "Technologies");

            migrationBuilder.DropIndex(
                name: "IX_Technologies_TechnologyAreaId",
                table: "Technologies");

            migrationBuilder.DropIndex(
                name: "IX_SiteSettings_LogoAssetId",
                table: "SiteSettings");

            migrationBuilder.DropIndex(
                name: "IX_SiteSettings_ProfileImageAssetId",
                table: "SiteSettings");

            migrationBuilder.DropIndex(
                name: "IX_SiteSettings_ResumeAssetId",
                table: "SiteSettings");

            migrationBuilder.DropIndex(
                name: "IX_Projects_ProjectCategoryId",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_Slug",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Languages_CertificateAssetId",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "IconAssetId",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "IsPortfolioTechnology",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "TechnologyAreaId",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "LogoAssetId",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "ProfileImageAssetId",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "ResumeAssetId",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "PlayUrl",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProjectCategoryId",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "RepositoryUrl",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CertificateAssetId",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "GeneralLevel",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "Listening",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "Reading",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "Speaking",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "Writing",
                table: "Languages");
        }
    }
}
