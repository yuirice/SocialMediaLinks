using SocialMediaLinks.Options;

namespace SocialMediaLinks
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;

            var env = builder.Environment;

            // 預設使用全域 configuration
            var section = builder.Configuration.GetSection("SocialMediaLinks");

            if (env.IsDevelopment())
            {
                // 在開發環境中，使用 appsettings.Development.json 的設定
                var devConfig = new ConfigurationBuilder()
                    .SetBasePath(env.ContentRootPath)
                    .AddJsonFile($"appsettings.Development.json", optional: true, reloadOnChange: true)
                    .Build();
                section = devConfig.GetSection("SocialMediaLinks");
            }
            

            builder.Services.Configure<SocialMediaLinksOptions>(section);

            builder.Services.AddControllersWithViews();
            var app = builder.Build();
             
            if(env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllers();

            app.Run();
        }
    }
}
