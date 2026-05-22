using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsLeague.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addmatchlineups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MatchLineup_Matches_MatchId",
                table: "MatchLineup");

            migrationBuilder.DropForeignKey(
                name: "FK_MatchLineup_Players_PlayerId",
                table: "MatchLineup");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MatchLineup",
                table: "MatchLineup");

            migrationBuilder.DropIndex(
                name: "IX_MatchLineup_MatchId",
                table: "MatchLineup");

            migrationBuilder.RenameTable(
                name: "MatchLineup",
                newName: "MatchLineups");

            migrationBuilder.RenameIndex(
                name: "IX_MatchLineup_PlayerId",
                table: "MatchLineups",
                newName: "IX_MatchLineups_PlayerId");

            migrationBuilder.AlterColumn<string>(
                name: "Position",
                table: "MatchLineups",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MatchLineups",
                table: "MatchLineups",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Sponsors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sponsors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TournamentSponsors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TournamentId = table.Column<int>(type: "int", nullable: false),
                    SponsorId = table.Column<int>(type: "int", nullable: false),
                    ContractAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentSponsors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentSponsors_Sponsors_SponsorId",
                        column: x => x.SponsorId,
                        principalTable: "Sponsors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TournamentSponsors_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MatchLineups_MatchId_PlayerId",
                table: "MatchLineups",
                columns: new[] { "MatchId", "PlayerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sponsors_Name",
                table: "Sponsors",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TournamentSponsors_SponsorId",
                table: "TournamentSponsors",
                column: "SponsorId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentSponsors_TournamentId_SponsorId",
                table: "TournamentSponsors",
                columns: new[] { "TournamentId", "SponsorId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MatchLineups_Matches_MatchId",
                table: "MatchLineups",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MatchLineups_Players_PlayerId",
                table: "MatchLineups",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MatchLineups_Matches_MatchId",
                table: "MatchLineups");

            migrationBuilder.DropForeignKey(
                name: "FK_MatchLineups_Players_PlayerId",
                table: "MatchLineups");

            migrationBuilder.DropTable(
                name: "TournamentSponsors");

            migrationBuilder.DropTable(
                name: "Sponsors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MatchLineups",
                table: "MatchLineups");

            migrationBuilder.DropIndex(
                name: "IX_MatchLineups_MatchId_PlayerId",
                table: "MatchLineups");

            migrationBuilder.RenameTable(
                name: "MatchLineups",
                newName: "MatchLineup");

            migrationBuilder.RenameIndex(
                name: "IX_MatchLineups_PlayerId",
                table: "MatchLineup",
                newName: "IX_MatchLineup_PlayerId");

            migrationBuilder.AlterColumn<string>(
                name: "Position",
                table: "MatchLineup",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MatchLineup",
                table: "MatchLineup",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MatchLineup_MatchId",
                table: "MatchLineup",
                column: "MatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_MatchLineup_Matches_MatchId",
                table: "MatchLineup",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MatchLineup_Players_PlayerId",
                table: "MatchLineup",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
