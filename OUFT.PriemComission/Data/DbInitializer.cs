using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CollegeDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Применяем миграции
            await context.Database.MigrateAsync();

            // Создаем роли
            string[] roleNames = { "Admin", "Employee", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Создаем администратора
            var adminEmail = "admin@ouft.ru";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Создаем сотрудника
            var employeeEmail = "employee@ouft.ru";
            var employeeUser = await userManager.FindByEmailAsync(employeeEmail);
            if (employeeUser == null)
            {
                employeeUser = new IdentityUser
                {
                    UserName = employeeEmail,
                    Email = employeeEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(employeeUser, "Employee123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(employeeUser, "Employee");
                }
            }

            // Добавляем специальности, если их нет
            if (!await context.Specialties.AnyAsync())
            {
                var specialties = new List<Specialty>
                {
                    // Бюджетные специальности
                    new Specialty
                    {
                        Code = "38.02.06",
                        Name = "Финансы",
                        Department = "Бюджетное отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 25,
                        PaidPlaces = 0
                    },
                    new Specialty
                    {
                        Code = "40.02.01",
                        Name = "Право и организация социального обеспечения",
                        Department = "Бюджетное отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 25,
                        PaidPlaces = 0
                    },
                    // Заочные бюджетные
                    new Specialty
                    {
                        Code = "38.02.06-З",
                        Name = "Финансы (заочная)",
                        Department = "Бюджетное отделение",
                        StudyForm = "Заочная",
                        BudgetPlaces = 15,
                        PaidPlaces = 0
                    },
                    new Specialty
                    {
                        Code = "40.02.01-З",
                        Name = "Право и организация социального обеспечения (заочная)",
                        Department = "Бюджетное отделение",
                        StudyForm = "Заочная",
                        BudgetPlaces = 15,
                        PaidPlaces = 0
                    },
                    // Коммерческие специальности
                    new Specialty
                    {
                        Code = "38.02.06-К",
                        Name = "Финансы",
                        Department = "Коммерческое отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 0,
                        PaidPlaces = 30
                    },
                    new Specialty
                    {
                        Code = "40.02.01-К",
                        Name = "Право и организация социального обеспечения",
                        Department = "Коммерческое отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 0,
                        PaidPlaces = 30
                    },
                    new Specialty
                    {
                        Code = "38.02.01-К",
                        Name = "Экономика и бухгалтерский учет",
                        Department = "Коммерческое отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 0,
                        PaidPlaces = 25
                    },
                    new Specialty
                    {
                        Code = "38.02.03-К",
                        Name = "Операционная деятельность в логистике",
                        Department = "Коммерческое отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 0,
                        PaidPlaces = 25
                    },
                    new Specialty
                    {
                        Code = "40.02.01-К-ПД",
                        Name = "Право и организация социального обеспечения (ПД)",
                        Department = "Коммерческое отделение",
                        StudyForm = "Очная",
                        BudgetPlaces = 0,
                        PaidPlaces = 20
                    }
                };

                await context.Specialties.AddRangeAsync(specialties);
                await context.SaveChangesAsync();
            }

            // ===== ДОБАВЛЯЕМ ЛЬГОТНЫЕ КАТЕГОРИИ, ЕСЛИ ИХ НЕТ =====
            if (!await context.BenefitCategories.AnyAsync())
            {
                var benefits = new List<BenefitCategory>
                {
                    new BenefitCategory
                    {
                        Code = "CHILDREN_HEROES",
                        Name = "Дети-герои (имеющие звание Героя РФ)",
                        Description = "Дети лиц, имеющих звание Героя РФ",
                        BonusPoints = 10,
                        RequiresDocument = true,
                        IsActive = true
                    },
                    new BenefitCategory
                    {
                        Code = "CHILDREN_SI",
                        Name = "Дети-сироты и дети, оставшиеся без попечения родителей",
                        Description = "Дети-сироты и дети, оставшиеся без попечения родителей",
                        BonusPoints = 8,
                        RequiresDocument = true,
                        IsActive = true
                    },
                    new BenefitCategory
                    {
                        Code = "DISABLED_CHILDREN",
                        Name = "Дети-инвалиды и инвалиды I и II групп",
                        Description = "Дети-инвалиды и инвалиды I и II групп",
                        BonusPoints = 5,
                        RequiresDocument = true,
                        IsActive = true
                    },
                    new BenefitCategory
                    {
                        Code = "OLYMPIAD_WINNERS",
                        Name = "Победители и призеры олимпиад",
                        Description = "Победители и призеры олимпиад школьников",
                        BonusPoints = 7,
                        RequiresDocument = true,
                        IsActive = true
                    },
                    new BenefitCategory
                    {
                        Code = "GTO",
                        Name = "Значок ГТО",
                        Description = "Наличие золотого значка ГТО",
                        BonusPoints = 2,
                        RequiresDocument = true,
                        IsActive = true
                    },
                    new BenefitCategory
                    {
                        Code = "VOLUNTEERS",
                        Name = "Волонтерская деятельность",
                        Description = "Участие в волонтерской деятельности",
                        BonusPoints = 2,
                        RequiresDocument = true,
                        IsActive = true
                    },
                    new BenefitCategory
                    {
                        Code = "TARGET",
                        Name = "Целевое направление",
                        Description = "Целевое направление от предприятия/организации",
                        BonusPoints = 8,
                        RequiresDocument = true,
                        IsActive = true
                    }
                };

                await context.BenefitCategories.AddRangeAsync(benefits);
                await context.SaveChangesAsync();
            }
        }
    }
}