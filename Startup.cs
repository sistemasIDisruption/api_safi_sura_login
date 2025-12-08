using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.Empresa;
using api_safi_sura_login.DAO.Login;
using api_safi_sura_login.DAO.Modulo;
using api_safi_sura_login.DAO.Perfil;
using api_safi_sura_login.DAO.PerfilModulo;
using api_safi_sura_login.DAO.Seccion;
using api_safi_sura_login.DAO.Usuario;
using api_safi_sura_login.DAO.UsuarioPerfil;
using api_safi_sura_login.DAO.Parametro;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

namespace api_safi_sura_login
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var postreSQLConnectionConfiguration = new PostgreSQLConfiguracion(Configuration.GetConnectionString("PostgreSQLConnection"));
            services.AddSingleton(postreSQLConnectionConfiguration);
            services.AddScoped<UsuarioInterface, UsuarioDAO>();
            services.AddScoped<EmpresaInterface, EmpresaDAO>();
            services.AddScoped<SeccionInterface, SeccionDAO>();
            services.AddScoped<ModuloInterface, ModuloDAO>();
            services.AddScoped<PerfilInterface, PerfilDAO>();
            services.AddScoped<PerfilModuloInterface, PerfilModuloDAO>();
            services.AddScoped<UsuarioPerfilInterface, UsuarioPerfilDAO>();
            services.AddScoped<LoginInterface, LoginDAO>();
            services.AddScoped<ParametroInterface, ParametroDAO>();
            services.AddScoped<PostgreSQLInterface, PostgreSQLConection>();

            services.AddControllers();

            services.AddCors(o => {
                o.AddPolicy("CorsPolicy", builder =>
                builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
            });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "api_safi_sura_login", Version = "v1" });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "api_safi_sura_login v1"));
            }
            else if (env.IsProduction())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "api_safi_sura_login v1"));
            }

            app.UseCors("CorsPolicy");

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
