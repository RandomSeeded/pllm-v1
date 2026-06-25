using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Migrations;

/// <inheritdoc />
public partial class SnakeCaseNamingAndRatings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Fields_Domains_DomainId",
            table: "Fields");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Fields",
            table: "Fields");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Domains",
            table: "Domains");

        migrationBuilder.RenameTable(
            name: "Fields",
            newName: "fields");

        migrationBuilder.RenameTable(
            name: "Domains",
            newName: "domains");

        migrationBuilder.RenameColumn(
            name: "Type",
            table: "fields",
            newName: "type");

        migrationBuilder.RenameColumn(
            name: "Position",
            table: "fields",
            newName: "position");

        migrationBuilder.RenameColumn(
            name: "Name",
            table: "fields",
            newName: "name");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "fields",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "DomainId",
            table: "fields",
            newName: "domain_id");

        migrationBuilder.RenameColumn(
            name: "CreatedAt",
            table: "fields",
            newName: "created_at");

        migrationBuilder.RenameIndex(
            name: "IX_Fields_DomainId_Name",
            table: "fields",
            newName: "ix_fields_domain_id_name");

        migrationBuilder.RenameColumn(
            name: "Name",
            table: "domains",
            newName: "name");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "domains",
            newName: "id");

        migrationBuilder.RenameIndex(
            name: "IX_Domains_Name",
            table: "domains",
            newName: "ix_domains_name");

        migrationBuilder.AddPrimaryKey(
            name: "pk_fields",
            table: "fields",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_domains",
            table: "domains",
            column: "id");

        migrationBuilder.CreateTable(
            name: "ratings",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                domain_id = table.Column<int>(type: "integer", nullable: false),
                item_id = table.Column<int>(type: "integer", nullable: false),
                value = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_ratings", x => x.id);
                table.ForeignKey(
                    name: "fk_ratings_domains_domain_id",
                    column: x => x.domain_id,
                    principalTable: "domains",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_ratings_domain_id_item_id",
            table: "ratings",
            columns: new[] { "domain_id", "item_id" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "fk_fields_domains_domain_id",
            table: "fields",
            column: "domain_id",
            principalTable: "domains",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_fields_domains_domain_id",
            table: "fields");

        migrationBuilder.DropTable(
            name: "ratings");

        migrationBuilder.DropPrimaryKey(
            name: "pk_fields",
            table: "fields");

        migrationBuilder.DropPrimaryKey(
            name: "pk_domains",
            table: "domains");

        migrationBuilder.RenameTable(
            name: "fields",
            newName: "Fields");

        migrationBuilder.RenameTable(
            name: "domains",
            newName: "Domains");

        migrationBuilder.RenameColumn(
            name: "type",
            table: "Fields",
            newName: "Type");

        migrationBuilder.RenameColumn(
            name: "position",
            table: "Fields",
            newName: "Position");

        migrationBuilder.RenameColumn(
            name: "name",
            table: "Fields",
            newName: "Name");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "Fields",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "domain_id",
            table: "Fields",
            newName: "DomainId");

        migrationBuilder.RenameColumn(
            name: "created_at",
            table: "Fields",
            newName: "CreatedAt");

        migrationBuilder.RenameIndex(
            name: "ix_fields_domain_id_name",
            table: "Fields",
            newName: "IX_Fields_DomainId_Name");

        migrationBuilder.RenameColumn(
            name: "name",
            table: "Domains",
            newName: "Name");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "Domains",
            newName: "Id");

        migrationBuilder.RenameIndex(
            name: "ix_domains_name",
            table: "Domains",
            newName: "IX_Domains_Name");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Fields",
            table: "Fields",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Domains",
            table: "Domains",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Fields_Domains_DomainId",
            table: "Fields",
            column: "DomainId",
            principalTable: "Domains",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
