using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace SitePsicologia.Servicos
{

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegistrarUseCases(this IServiceCollection services)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            var handlers = assembly.GetTypes()
                .Where(t => t.IsClass
                            && t.Name.EndsWith("Handler")
                            && t.Namespace != null
                            && t.Namespace.StartsWith("SitePsicologia.CasosDeUso"));

            foreach (var handler in handlers)
            {
                services.AddScoped(handler, handler);
            }

            return services;
        }
    }



}
