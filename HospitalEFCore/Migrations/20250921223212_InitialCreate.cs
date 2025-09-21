using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalEFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consultants",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultants", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Drugs",
                columns: table => new
                {
                    D_Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dosage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drugs", x => x.D_Code);
                });

            migrationBuilder.CreateTable(
                name: "Wards",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    N_Num = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wards", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    PatientID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DOB = table.Column<DateTime>(type: "date", nullable: false),
                    C_ID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.PatientID);
                    table.ForeignKey(
                        name: "FK_Patients_Consultants_C_ID",
                        column: x => x.C_ID,
                        principalTable: "Consultants",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Nurses",
                columns: table => new
                {
                    N_Num = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    W_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nurses", x => x.N_Num);
                    table.ForeignKey(
                        name: "FK_Nurses_Wards_W_ID",
                        column: x => x.W_ID,
                        principalTable: "Wards",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientConsultants",
                columns: table => new
                {
                    P_ID = table.Column<int>(type: "int", nullable: false),
                    C_ID = table.Column<int>(type: "int", nullable: false),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    ConsultantID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientConsultants", x => new { x.P_ID, x.C_ID });
                    table.ForeignKey(
                        name: "FK_PatientConsultants_Consultants_ConsultantID",
                        column: x => x.ConsultantID,
                        principalTable: "Consultants",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientConsultants_Patients_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patients",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientWards",
                columns: table => new
                {
                    P_ID = table.Column<int>(type: "int", nullable: false),
                    W_ID = table.Column<int>(type: "int", nullable: false),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    WardID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientWards", x => new { x.P_ID, x.W_ID });
                    table.ForeignKey(
                        name: "FK_PatientWards_Patients_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patients",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientWards_Wards_WardID",
                        column: x => x.WardID,
                        principalTable: "Wards",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatientNurseDrugs",
                columns: table => new
                {
                    P_ID = table.Column<int>(type: "int", nullable: false),
                    N_Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    D_Code = table.Column<int>(type: "int", nullable: false),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    NurseN_Num = table.Column<int>(type: "int", nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "date", nullable: false),
                    Time = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientNurseDrugs", x => new { x.P_ID, x.N_Name, x.D_Code });
                    table.ForeignKey(
                        name: "FK_PatientNurseDrugs_Drugs_D_Code",
                        column: x => x.D_Code,
                        principalTable: "Drugs",
                        principalColumn: "D_Code",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientNurseDrugs_Nurses_NurseN_Num",
                        column: x => x.NurseN_Num,
                        principalTable: "Nurses",
                        principalColumn: "N_Num",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientNurseDrugs_Patients_PatientID",
                        column: x => x.PatientID,
                        principalTable: "Patients",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Nurses_W_ID",
                table: "Nurses",
                column: "W_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConsultants_ConsultantID",
                table: "PatientConsultants",
                column: "ConsultantID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConsultants_PatientID",
                table: "PatientConsultants",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientNurseDrugs_D_Code",
                table: "PatientNurseDrugs",
                column: "D_Code");

            migrationBuilder.CreateIndex(
                name: "IX_PatientNurseDrugs_NurseN_Num",
                table: "PatientNurseDrugs",
                column: "NurseN_Num");

            migrationBuilder.CreateIndex(
                name: "IX_PatientNurseDrugs_PatientID",
                table: "PatientNurseDrugs",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_C_ID",
                table: "Patients",
                column: "C_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientWards_PatientID",
                table: "PatientWards",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientWards_WardID",
                table: "PatientWards",
                column: "WardID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientConsultants");

            migrationBuilder.DropTable(
                name: "PatientNurseDrugs");

            migrationBuilder.DropTable(
                name: "PatientWards");

            migrationBuilder.DropTable(
                name: "Drugs");

            migrationBuilder.DropTable(
                name: "Nurses");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Wards");

            migrationBuilder.DropTable(
                name: "Consultants");
        }
    }
}
