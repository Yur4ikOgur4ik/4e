namespace DrawingApp.Services
{
    public interface IAccessibilityService
    {
        void EnableHighContrast(bool enable);
        bool IsHighContrastEnabled { get; }
        void AnnounceToScreenReader(string message);
        void SetKeyboardNavigationMode(bool enable);
    }
}
