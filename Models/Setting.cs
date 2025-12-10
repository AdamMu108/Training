using System.ComponentModel.DataAnnotations;

namespace Settings.Models
{
    public class Setting
    {
        [Key]
        public int id { get; set; }
        public string SettingKey { get; set; } = string.Empty;
        public string SettingValue { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
