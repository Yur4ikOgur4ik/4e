namespace DrawingApp.Services
{
    public enum AppTheme
    {
        Light,
        Dark,
        System
    }

    public interface IThemeService
    {
        AppTheme CurrentTheme { get; }
        void SetTheme(AppTheme theme);
        void ApplyTheme();
    }
}
