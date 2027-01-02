using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helpdesk.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixTicketCreatedByColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Users_CretedBy",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "CretedBy",
                table: "Tickets",
                newName: "CreatedBy");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_CretedBy",
                table: "Tickets",
                newName: "IX_Tickets_CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Users_CreatedBy",
                table: "Tickets",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Users_CreatedBy",
                table: "Tickets");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Tickets",
                newName: "CretedBy");

            migrationBuilder.RenameIndex(
                name: "IX_Tickets_CreatedBy",
                table: "Tickets",
                newName: "IX_Tickets_CretedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Users_CretedBy",
                table: "Tickets",
                column: "CretedBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
