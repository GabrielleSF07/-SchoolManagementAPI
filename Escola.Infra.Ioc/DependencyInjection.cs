using Escola.Aplicattion.Interfaces;
using Escola.Aplicattion.Services;
using Escola.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Escola.Domain.Interfaces;
using Escola.Infra.Data.Repositories;

namespace Escola.Infra.Ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
            });

            services.AddScoped<ICursoRepository, CursoRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IMatriculaRepository, MatriculaRepository>();
            services.AddScoped<ITurmaRepository, TurmaRepository>();
            services.AddScoped<INotaRepository, NotaRepository>();

            services.AddScoped<ICursoService, CursoService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IMatriculaService, MatriculaService>();
            services.AddScoped<ITurmaService, TurmaService>();
            services.AddScoped<INotaService, NotaService>();

            return services;
        }
    }
}
