using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations;

/// <inheritdoc />
public partial class _20261121183650_IlkSema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Birimler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Birimler", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Demirbaslar",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SeriNo = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Kategori = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Durum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                BirimId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Demirbaslar", x => x.Id);
                table.ForeignKey(
                    name: "FK_Demirbaslar_Birimler_BirimId",
                    column: x => x.BirimId,
                    principalTable: "Birimler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Personeller",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BirimId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Personeller", x => x.Id);
                table.ForeignKey(
                    name: "FK_Personeller_Birimler_BirimId",
                    column: x => x.BirimId,
                    principalTable: "Birimler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PersonelId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey(
                    name: "FK_Users_Personeller_PersonelId",
                    column: x => x.PersonelId,
                    principalTable: "Personeller",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "ZimmetKayitlari",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DemirbasId = table.Column<int>(type: "int", nullable: false),
                PersonelId = table.Column<int>(type: "int", nullable: false),
                VerilisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                IadeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ZimmetKayitlari", x => x.Id);
                table.ForeignKey(
                    name: "FK_ZimmetKayitlari_Demirbaslar_DemirbasId",
                    column: x => x.DemirbasId,
                    principalTable: "Demirbaslar",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ZimmetKayitlari_Personeller_PersonelId",
                    column: x => x.PersonelId,
                    principalTable: "Personeller",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Demirbaslar_BirimId",
            table: "Demirbaslar",
            column: "BirimId");

        migrationBuilder.CreateIndex(
            name: "IX_Demirbaslar_SeriNo",
            table: "Demirbaslar",
            column: "SeriNo",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Personeller_BirimId",
            table: "Personeller",
            column: "BirimId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_PersonelId",
            table: "Users",
            column: "PersonelId");

        migrationBuilder.CreateIndex(
            name: "IX_ZimmetKayitlari_DemirbasId",
            table: "ZimmetKayitlari",
            column: "DemirbasId");

        migrationBuilder.CreateIndex(
            name: "IX_ZimmetKayitlari_PersonelId",
            table: "ZimmetKayitlari",
            column: "PersonelId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "ZimmetKayitlari");

        migrationBuilder.DropTable(
            name: "Demirbaslar");

        migrationBuilder.DropTable(
            name: "Personeller");

        migrationBuilder.DropTable(
            name: "Birimler");
    }
}
