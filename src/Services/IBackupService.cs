using System.Threading.Tasks;
using DrawingApp.Models;

namespace DrawingApp.Services
{
    public interface IBackupService
    {
        Task CreateBackupAsync(DrawingDocument document);
        Task<DrawingDocument?> RestoreBackupAsync();
        bool HasBackup();
        void ClearBackup();
        void EnableAutoBackup(bool enable, int intervalMinutes = 5);
    }
}
