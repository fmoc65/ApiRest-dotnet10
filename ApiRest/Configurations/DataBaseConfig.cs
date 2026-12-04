using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiRest.Model.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiRest.Configurations
{
    public static class DataBaseConfig
    {
        public static IServiceCollection AddDatabaseConfiguration(
            this IServiceCollection services, IConfiguration configuration)
            {
                var connectionString = configuration["ConnectionStrings:MSSQLConnection"];
                //Verifica se a string de conexão está nula ou vazia
                if (string.IsNullOrEmpty(connectionString)){
                    throw new InvalidOperationException("Connection string 'MSSQLConnection' not found.");
                }
                
                services.AddDbContext<MSSQLContext>(options =>
                    options.UseSqlServer(connectionString));
                return services;

            }
        
    }
}