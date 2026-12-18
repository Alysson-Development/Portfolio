using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portfolio.Migrations
{
    /// <inheritdoc />
    public partial class SeparateHeroResumeButtonLabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResumeButtonLabel",
                table: "SiteSectionTranslations",
                type: "text",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "SiteSectionTranslations" AS translation
                SET "ResumeButtonLabel" = CASE
                    WHEN translation."NavigationLabel" IS NULL
                        OR btrim(translation."NavigationLabel") = ''
                        OR lower(btrim(translation."NavigationLabel")) = lower(btrim(translation."Title"))
                        OR lower(btrim(translation."NavigationLabel")) IN ('home', 'inicio', 'início')
                    THEN CASE
                        WHEN language."Code" LIKE 'pt%' THEN 'Baixar currículo'
                        ELSE 'Download résumé'
                    END
                    ELSE translation."NavigationLabel"
                END
                FROM "SiteSections" AS section, "SiteLanguages" AS language
                WHERE translation."SiteSectionId" = section."Id"
                    AND translation."SiteLanguageId" = language."Id"
                    AND section."Key" = 'hero';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResumeButtonLabel",
                table: "SiteSectionTranslations");
        }
    }
}
