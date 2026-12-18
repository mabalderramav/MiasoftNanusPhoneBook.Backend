using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiasoftNanus.PhoneBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAgendaFullNameIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_agendas_full_name_id",
                table: "agendas",
                columns: new[] { "full_name", "id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_agendas_full_name_id",
                table: "agendas");
        }
    }
}
