using Mapper_identitiy.Model.Models;
using Microsoft.AspNetCore.Identity;

namespace Mapper_identitiy.DbContext
{
    public class DbSeeder
    {
        public async Task SeedRolesAndUsers(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Hospital Manager";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }

            var user = await userManager.FindByEmailAsync("ahmad.w.bitar@gmail.com");

            if (user == null)
            {
                var admin = new HospitalAdmin
                {
                    UserName = "ahmadbitar",
                    Email = "ahmad.w.bitar@gmail.com",
                    Gender = "Male",
                    Name = "Ahmad Bitar",
                    PhoneNumber = "123456789",
                    UserType = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Ahmad@ab12");

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(admin, roleName);
            }
        }

        public async Task DoctorRole(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Doctor";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }

            var user = await userManager.FindByEmailAsync("Doctor@gmail.com");

            if (user == null)
            {
                var doctor = new Doctor
                {
                    UserName = "Doctor",
                    Email = "Doctor@gmail.com",
                    Gender = "Male",
                    Name = "Doctor",
                    PhoneNumber = "123456789",
                    UserType = "Doctor",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(doctor, "Ahmad@ab12");

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(doctor, roleName);
            }
        }

      

        public async Task AdminRole(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Admin";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }
        }
    }
}