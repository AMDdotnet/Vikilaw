using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vikilaw.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifyMatterFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CourtCaseNumber",
                table: "Matters",
                newName: "CaseNumber");

            migrationBuilder.RenameColumn(
                name: "InternalNumber",
                table: "Matters",
                newName: "ArchiveNumber");

            migrationBuilder.RenameIndex(
                name: "UX_Matters_LawyerId_InternalNumber",
                table: "Matters",
                newName: "UX_Matters_LawyerId_ArchiveNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Matters_LawyerId_CourtCaseNumber",
                table: "Matters",
                newName: "IX_Matters_LawyerId_CaseNumber");

            migrationBuilder.AlterColumn<string>(
                name: "CaseNumber",
                table: "Matters",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CaseNumber",
                table: "Matters",
                newName: "CourtCaseNumber");

            migrationBuilder.RenameColumn(
                name: "ArchiveNumber",
                table: "Matters",
                newName: "InternalNumber");

            migrationBuilder.RenameIndex(
                name: "UX_Matters_LawyerId_ArchiveNumber",
                table: "Matters",
                newName: "UX_Matters_LawyerId_InternalNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Matters_LawyerId_CaseNumber",
                table: "Matters",
                newName: "IX_Matters_LawyerId_CourtCaseNumber");

            migrationBuilder.AlterColumn<string>(
                name: "CourtCaseNumber",
                table: "Matters",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                defaultValue: "");
        }

    }
}
