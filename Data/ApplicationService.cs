using SakilaMvc.Services;

namespace SakilaMvc.Data
{
    public static class ApplicationService
    {
        /// <summary>
        /// 添加service层
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection RegisterService(this IServiceCollection services)
        {
            services.AddSingleton<FilmService>();
            services.AddSingleton<CustomerService>();
            services.AddSingleton<PaymentService>();
            services.AddSingleton<ActorService>();
            return services;
        }

        public static IServiceCollection RegisterDb(this IServiceCollection services)
        {
            services.AddSingleton<SakilaDbContext>();
            return services;
        }
    }
}
