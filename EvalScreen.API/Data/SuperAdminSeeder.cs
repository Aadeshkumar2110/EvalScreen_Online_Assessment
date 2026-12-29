    using EvalScreen.API.Models.Entities;
    using Microsoft.AspNetCore.Identity;

    namespace EvalScreen.API.Data
    {
        public static class SuperAdminSeeder
        {
            public static async Task SeederAdmin(UserManager<ApplicationUser> userManager)
            {
                var email = "superadmin@gmail.com";
                var fName = "Super Admin";
                var userName = "SuperAdmin@evalScreen";
                var phoneNumber = "9876543210";
                var password = "Admin@123";
            
                var user =  await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        FName = fName,
                        LName = "",
                        Email = email,
                        UserName=userName,
                        PhoneNumber = phoneNumber,
                        EmailConfirmed=true
                    };

                    var userCreated = await userManager.CreateAsync(user, password);
                    if (!userCreated.Succeeded)
                    {
                        throw new Exception(string.Join(",",userCreated.Errors.Select(e=>e.Description)));
                    }
                }
                if (!await userManager.IsInRoleAsync(user, "SuperAdmin"))
                {
                    var roleResult = await userManager.AddToRoleAsync(user, "SuperAdmin");

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(string.Join(",", roleResult.Errors.Select(e => e.Description)));
                    }

                }
            }
        }
    }
