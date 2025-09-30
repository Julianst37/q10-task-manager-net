using Microsoft.Extensions.Configuration;
using Q10.TaskManager.Infrastructure.Interfaces;

namespace Q10.TaskManager.Infrastructure.Repositories
{
    public class SettingsRepository: IConfig
    {
        private readonly IConfiguration _configuration;
       
        public SettingsRepository(IConfiguration configuration)
        {
             _configuration = configuration;
        }

        public string GetValue(string key)
        {
            return _configuration[key] ?? string.Empty;
        }
    }
}
