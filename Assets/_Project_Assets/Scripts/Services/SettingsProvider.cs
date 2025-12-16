using Scripts.Services.Interfaces;

namespace Scripts.Services
{
    public class SettingsProvider : ISettingsProvider
    {
        public bool IsMusicOn { get; set; }
        public bool IsSoundOn { get; set; }
    }
}