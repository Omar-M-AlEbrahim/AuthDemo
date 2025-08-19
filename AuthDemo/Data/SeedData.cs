using AuthDemo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AuthDemo.Data
{
    public static class SeedData
    {
        public static async Task Initialize(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // تطبيق أي Migrations على قاعدة البيانات
            await db.Database.MigrateAsync();

            // إنشاء مستخدم افتراضي إذا لم يكن موجود
            var user = await userManager.FindByNameAsync("Omar");
            if (user == null)
            {
                user = new IdentityUser("Omar");
                await userManager.CreateAsync(user, "Password123!");
                await userManager.AddClaimsAsync(user, new[]
                {
                    new Claim("Permission", "Employees.View"),
                    new Claim("Permission", "Employees.EditSalary"),
                    new Claim("Permission", "Employees.ViewNotes"),
                    new Claim("Permission", "Employees.EditNotes")

                });
            }

            // إضافة موظفين إذا لم تكن هناك بيانات
            if (!await db.Employees.AnyAsync())
            {
                db.Employees.AddRange(
                    new Employee { Name = "Ali", Salary = 5000, Notes = "HR Staff" },
                    new Employee { Name = "Omar", Salary = 6000, Notes = "Developer" }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
