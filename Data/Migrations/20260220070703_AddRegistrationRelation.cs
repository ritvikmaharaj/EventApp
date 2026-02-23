using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registrations_Events_EventId",
                table: "Registrations");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "Registrations",
                newName: "EventsId");

            migrationBuilder.RenameIndex(
                name: "IX_Registrations_EventId",
                table: "Registrations",
                newName: "IX_Registrations_EventsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registrations_Events_EventsId",
                table: "Registrations",
                column: "EventsId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registrations_Events_EventsId",
                table: "Registrations");

            migrationBuilder.RenameColumn(
                name: "EventsId",
                table: "Registrations",
                newName: "EventId");

            migrationBuilder.RenameIndex(
                name: "IX_Registrations_EventsId",
                table: "Registrations",
                newName: "IX_Registrations_EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registrations_Events_EventId",
                table: "Registrations",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
