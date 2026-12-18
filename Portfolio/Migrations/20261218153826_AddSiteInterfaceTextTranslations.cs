using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Portfolio.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteInterfaceTextTranslations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiteInterfaceTextTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Key = table.Column<string>(type: "text", nullable: false),
                    SiteLanguageId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteInterfaceTextTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteInterfaceTextTranslations_SiteLanguages_SiteLanguageId",
                        column: x => x.SiteLanguageId,
                        principalTable: "SiteLanguages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiteInterfaceTextTranslations_Key_SiteLanguageId",
                table: "SiteInterfaceTextTranslations",
                columns: new[] { "Key", "SiteLanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteInterfaceTextTranslations_SiteLanguageId",
                table: "SiteInterfaceTextTranslations",
                column: "SiteLanguageId");

            migrationBuilder.Sql("""
                UPDATE "SiteSectionTranslations" AS translation
                SET "Description" = CASE
                    WHEN section."Key" = 'projects' AND language."Code" = 'en' THEN 'Explore selected work across different categories and technologies.'
                    WHEN section."Key" = 'projects' AND language."Code" LIKE 'pt%' THEN 'Explore projetos selecionados de diferentes categorias e tecnologias.'
                    WHEN section."Key" = 'technologies' AND language."Code" = 'en' THEN 'Browse the tools and technologies used across selected projects.'
                    WHEN section."Key" = 'technologies' AND language."Code" LIKE 'pt%' THEN 'Conheça as ferramentas e tecnologias utilizadas nos projetos selecionados.'
                    WHEN section."Key" = 'experience' AND language."Code" = 'en' THEN 'A selection of professional, learning, and community experiences.'
                    WHEN section."Key" = 'experience' AND language."Code" LIKE 'pt%' THEN 'Uma seleção de experiências profissionais, acadêmicas e comunitárias.'
                    WHEN section."Key" = 'contact' AND language."Code" = 'en' THEN 'Feel free to get in touch and connect!'
                    WHEN section."Key" = 'contact' AND language."Code" LIKE 'pt%' THEN 'Sinta-se à vontade para entrar em contato e se conectar!'
                END
                FROM "SiteSections" AS section, "SiteLanguages" AS language
                WHERE translation."SiteSectionId" = section."Id"
                    AND translation."SiteLanguageId" = language."Id"
                    AND (translation."Description" IS NULL OR btrim(translation."Description") = '')
                    AND (
                        (language."Code" = 'en' AND section."Key" IN ('projects', 'technologies', 'experience', 'contact'))
                        OR (language."Code" LIKE 'pt%' AND section."Key" IN ('projects', 'technologies', 'experience', 'contact'))
                    );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteInterfaceTextTranslations");
        }
    }
}
