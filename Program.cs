

using UsingDependencies.Interfaces;
using UsingDependencies.Services;

namespace UsingDependencies
{

    //
    //Створіть контролер, який виводить користувачеві список рядкових значень.
    //Зробіть два сервіси, один який надає масив назв днів тижня, другий,
    //який надає масив із названих місяців.
    //Реалізуйте через DI передачу контролеру одного з сервісів, сервіс залежить від налаштувань DI.
    //
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            string providerType = builder.Configuration.GetValue<string>("ProviderSettings:Type");

            if (providerType == "Months")
            {
                builder.Services.AddScoped<INameProviderService, MonthsService>();
            }
            else
            {
                builder.Services.AddScoped<INameProviderService, DaysOfWeekService>();
            }
            builder.Services.AddTransient<UsingDependencies.Services.CalcService>();

            var app = builder.Build();

            app.UseStaticFiles();
            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();

        }
    }
}
