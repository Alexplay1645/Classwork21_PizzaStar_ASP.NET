using Classwork21_PizzaStar_ASP.NET.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Classwork21_PizzaStar_ASP.NET.Data
{
    public class DbInit
    {

        private static void ClearData(ApplicationContext context)
        {
            context.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
            context.Database.BeginTransaction();
            context.Database.ExecuteSqlRaw("DELETE FROM Products");
            context.Database.CommitTransaction();
        }

        public static async Task CreateSeedDataAsync(ApplicationContext context, int[] categories, int rowCount = 50, bool cleaData = true)
        {
            if (cleaData)
            {
                ClearData(context);
            }
            context.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
            context.Database.ExecuteSqlRaw("DROP PROCEDURE IF EXISTS CreateSeedData");
            context.Database.ExecuteSqlRaw($@"
        CREATE PROCEDURE CreateSeedData 
        @RowCount decimal,
        @pizzaCategoryId int,
        @saladCategoryId int,
        @drinkCategoryId int
        AS
        BEGIN
        SET NOCOUNT ON
        DECLARE @i INT = 0;

BEGIN TRANSACTION 

        WHILE @i < @RowCount
        BEGIN
        insert into Products (CategoryId, Image, Name, Description, Brand, Calories, Weight, Price, DateOfPublication, Type)
        values (@pizzaCategoryId, CONCAT('/productFiles/','pizza.png'), CONCAT('Pizza - ', @i), CONCAT('So tasty pizza - ', @i), 
        CONCAT('Brand - St', @i), RAND() * (500-50+1), RAND() * (200-50+1), RAND() * (300-70+1), 
        DATEADD(DAY, ABS(CHECKSUM(NEWID()) % 3650), '2014-01-01'), 0);
        SET @i = @i + 1;
        END

        SET @i = 0;

        WHILE @i < @RowCount
        BEGIN
        insert into Products (CategoryId, Image, Name, Description, Brand, Calories, Weight, Price, DateOfPublication, Type)
        values (@saladCategoryId, CONCAT('/productFiles/','salad.png'), CONCAT('Salad - ', @i), CONCAT('Ooo`h so good salad - ', @i), 
        CONCAT('Brand - Ki', @i), RAND() * (500-50+1), RAND() * (200-50+1), RAND() * (300-70+1), 
        DATEADD(DAY, ABS(CHECKSUM(NEWID()) % 3650), '2014-01-01'), 2);
        SET @i = @i + 1;
        END

        SET @i = 0;

        WHILE @i < @RowCount
        BEGIN
        insert into Products (CategoryId, Image, Name, Description, Brand, Calories, Weight, Price, DateOfPublication, Type)
        values (@drinkCategoryId, CONCAT('/productFiles/','drink.png'), CONCAT('Drink - ', @i), CONCAT('Drink fresh drinks - ', @i), 
        CONCAT('Brand - Jh', @i), RAND() * (500-50+1), RAND() * (200-50+1), RAND() * (300-70+1), 
        DATEADD(DAY, ABS(CHECKSUM(NEWID()) % 3650), '2014-01-01'), 1);
        SET @i = @i + 1;
        END

        COMMIT
        END");
            context.Database.BeginTransaction();
            context.Database.ExecuteSqlRaw($"EXEC CreateSeedData @RowCount = {rowCount}," +
                $"@pizzaCategoryId = {categories[0]}, @saladCategoryId = {categories[1]}, @drinkCategoryId = {categories[2]}");
            context.Database.CommitTransaction();
        }

        internal static async Task InitializeContentAsync(ApplicationContext applicationContext)
        {
            throw new NotImplementedException();
        }

        internal static async Task InitializeAsync(UserManager<User> userManager, RoleManager<IdentityRole> rolesManager)
        {
            throw new NotImplementedException();
        }
    }
}