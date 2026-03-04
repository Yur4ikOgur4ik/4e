namespace DrawingApp.Services
{
    public interface IWindowArrangementService
    {
        void OpenNewWindow();
        void CascadeWindows();
        void TileHorizontal();
        void TileVertical();
    }
}
