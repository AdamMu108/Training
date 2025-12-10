using Settings.Models;

namespace Settings.Services
{
    public class SettingsService
    {
        private List<Setting> settings = new List<Setting>
        {
            new Setting { id = 1, SettingKey = "ApiEndpoint", SettingValue = "https://api.example.com/v1", Description = "Primary API endpoint URL" },
            new Setting { id = 2, SettingKey = "MaxConnections", SettingValue = "100", Description = "Maximum concurrent connections" },
            new Setting { id = 3, SettingKey = "CacheDuration", SettingValue = "3600", Description = "Cache expiration time in seconds" },
            new Setting { id = 4, SettingKey = "EnableLogging", SettingValue = "true", Description = "Enable application logging" },
            new Setting { id = 5, SettingKey = "ThemeColor", SettingValue = "#667eea", Description = "Application primary color" },
            new Setting { id = 6, SettingKey = "SessionTimeout", SettingValue = "1800", Description = "User session timeout in seconds" }
        };

        public List<Setting> GetSettings()
        {
            return settings;
        }

        public void UpdateSetting(Setting setting)
        {
            var existingSetting = settings.FirstOrDefault(s => s.id == setting.id);
            if (existingSetting != null)
            {
                existingSetting.SettingValue = setting.SettingValue;
            }
        }
    }
}
