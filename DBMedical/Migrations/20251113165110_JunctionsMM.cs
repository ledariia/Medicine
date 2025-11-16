using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DBMedical.Migrations
{
    /// <inheritdoc />
    public partial class JunctionsMM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProcedureEquipments",
                columns: table => new
                {
                    ProcedureID = table.Column<int>(type: "int", nullable: false),
                    EquipmentID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureEquipments", x => new { x.ProcedureID, x.EquipmentID });
                    table.ForeignKey(
                        name: "FK_ProcedureEquipments_Equipment_EquipmentID",
                        column: x => x.EquipmentID,
                        principalTable: "Equipment",
                        principalColumn: "EquipmentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProcedureEquipments_Procedures_ProcedureID",
                        column: x => x.ProcedureID,
                        principalTable: "Procedures",
                        principalColumn: "ProcedureID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProgramProcedures",
                columns: table => new
                {
                    ProgramID = table.Column<int>(type: "int", nullable: false),
                    ProcedureID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramProcedures", x => new { x.ProgramID, x.ProcedureID });
                    table.ForeignKey(
                        name: "FK_ProgramProcedures_Procedures_ProcedureID",
                        column: x => x.ProcedureID,
                        principalTable: "Procedures",
                        principalColumn: "ProcedureID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProgramProcedures_TreatmentPrograms_ProgramID",
                        column: x => x.ProgramID,
                        principalTable: "TreatmentPrograms",
                        principalColumn: "ProgramID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureEquipments_EquipmentID",
                table: "ProcedureEquipments",
                column: "EquipmentID");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramProcedures_ProcedureID",
                table: "ProgramProcedures",
                column: "ProcedureID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcedureEquipments");

            migrationBuilder.DropTable(
                name: "ProgramProcedures");
        }
    }
}
