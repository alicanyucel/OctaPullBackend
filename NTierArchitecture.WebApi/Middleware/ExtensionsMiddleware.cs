using Microsoft.AspNetCore.Identity;
using NTierArchitecture.Entities.Models;

    public static class ExtensionsMiddleware
    {
    public static void CreateFirstUser(WebApplication app)
    {
        using (var scoped = app.Services.CreateScope())
        {
            var userManager = scoped.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            if (!userManager.Users.Any(p => p.UserName == "admin"))
            {
               
                AppUser user = new()
                {
                    UserName = "adminadmin",
                    Email = "admin@admin.com",
                    Name = "Ali Can",
                    Lastname = "Yücel",
                    EmailConfirmed = true
                };
              
                userManager.CreateAsync(user, "123456").Wait();
            }
        }
    }
}