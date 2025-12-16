namespace Scripts.Services.Interfaces
{
    public interface ISettingsProvider
    {
        bool IsMusicOn { get; set; }
        bool IsSoundOn { get; set; }
    }
}