using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSP_LAB1.Migrations
{
    /// <inheritdoc />
    public partial class ConvertCategorySortOrderToInteger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Provjera prije konverzije: svaki SortOrder mora imati 1 do 4 znamenke.
            //    Ako postoji nevaljan zapis, migracija baca grešku i ništa se ne mijenja.
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM ""Categories"" WHERE ""SortOrder"" !~ '^[0-9]{1,4}$') THEN
                        RAISE EXCEPTION 'Categories.SortOrder contains invalid value(s): expected 1 to 4 digits.';
                    END IF;
                END
                $$;");

            // 2. Konverzija postojećih (valjanih) vrijednosti text -> integer.
            migrationBuilder.Sql(@"
                ALTER TABLE ""Categories""
                ALTER COLUMN ""SortOrder"" TYPE integer USING ""SortOrder""::integer;");

            // 3. CHECK: dopuštene vrijednosti od 0 do 9999.
            migrationBuilder.AddCheckConstraint(
                name: "CK_Category_SortOrder_Range",
                table: "Categories",
                sql: "\"SortOrder\" >= 0 AND \"SortOrder\" <= 9999");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Category_SortOrder_Range",
                table: "Categories");

            migrationBuilder.Sql(@"
                ALTER TABLE ""Categories""
                ALTER COLUMN ""SortOrder"" TYPE text USING ""SortOrder""::text;");
        }
    }
}