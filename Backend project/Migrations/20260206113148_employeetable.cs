using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend_project.Migrations
{
    /// <inheritdoc />
    public partial class employeetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
               name: "EmployeeMaster",
               columns: table => new
               {
                   Row_Id = table.Column<int>(type: "int", nullable: false)
                       .Annotation("SqlServer:Identity", "1, 1"),
                   EmployeeCode = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: false),
                   FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                   LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                   CountryId = table.Column<int>(type: "int", nullable: false),
                   StateId = table.Column<int>(type: "int", nullable: false),
                   CityId = table.Column<int>(type: "int", nullable: false),
                   EmailAddress = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                   MobileNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                   PanNumber = table.Column<string>(type: "varchar(12)", maxLength: 12, nullable: false),
                   PassportNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                   ProfileImage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                   Gender = table.Column<byte>(type: "tinyint", nullable: true),
                   IsActive = table.Column<bool>(type: "bit", nullable: false),
                   DateOfBirth = table.Column<DateTime>(type: "date", nullable: false),
                   DateOfJoinee = table.Column<DateTime>(type: "date", nullable: true),
                   CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false),
                   UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                   IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                   DeletedDate = table.Column<DateTime>(type: "datetime", nullable: true)
               },
               constraints: table =>
               {
                   table.PrimaryKey("PK_EmployeeMaster", x => x.Row_Id);
                   table.ForeignKey(
                       name: "FK_EmployeeMaster_Cities_CityId",
                       column: x => x.CityId,
                       principalTable: "Cities",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.Restrict);
                   table.ForeignKey(
                       name: "FK_EmployeeMaster_Countries_CountryId",
                       column: x => x.CountryId,
                       principalTable: "Countries",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.Restrict);
                   table.ForeignKey(
                       name: "FK_EmployeeMaster_States_StateId",
                       column: x => x.StateId,
                       principalTable: "States",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.Restrict);
               });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_CityId",
                table: "EmployeeMaster",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_CountryId",
                table: "EmployeeMaster",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_StateId",
                table: "EmployeeMaster",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_EmailAddress",
                table: "EmployeeMaster",
                column: "EmailAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_MobileNumber",
                table: "EmployeeMaster",
                column: "MobileNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_PanNumber",
                table: "EmployeeMaster",
                column: "PanNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMaster_PassportNumber",
                table: "EmployeeMaster",
                column: "PassportNumber",
                unique: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeMaster");
        }


    }
}
