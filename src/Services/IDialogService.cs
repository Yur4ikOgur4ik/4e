namespace DrawingApp.Services
{
    public interface IDialogService
    {
        string? ShowOpenFileDialog(string filter, string title = "Open File");
        string? ShowSaveFileDialog(string filter, string defaultExtension, string title = "Save File");
        bool ShowConfirmDialog(string message, string title = "Confirm");
        void ShowErrorDialog(string message, string title = "Error");
        void ShowInfoDialog(string message, string title = "Information");
    }
}
