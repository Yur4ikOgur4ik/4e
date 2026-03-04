using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using DrawingApp.Models;
using DrawingApp.Utilities;
using Microsoft.Extensions.Logging;

namespace DrawingApp.Services
{
    public class BackupService : IBackupService, IDisposable
    {
        private readonly ILogger<BackupService> _logger;
        private readonly string _backupDirectory;
        private Timer? _autoBackupTimer;
        private DrawingDocument? _currentDocument;
        private bool _autoBackupEnabled;

        public BackupService(ILogger<BackupService> logger)
        {
            _logger = logger;
            _backupDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DrawingApp",
                "Backups");

            Directory.CreateDirectory(_backupDirectory);
            _logger.LogInformation("Backup service initialized. Directory: {BackupDirectory}", _backupDirectory);
        }

        public async Task CreateBackupAsync(DrawingDocument document)
        {
            try
            {
                if (document?.Image == null)
                {
                    _logger.LogWarning("Cannot create backup: document or image is null");
                    return;
                }

                _currentDocument = document;
                var backupPath = GetBackupPath();
                
                await Task.Run(() =>
                {
                    using var fileStream = new FileStream(backupPath, FileMode.Create);
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(document.Image));
                    encoder.Save(fileStream);
                });

                var metadataPath = GetMetadataPath();
                await File.WriteAllTextAsync(metadataPath, 
                    $"{document.FilePath ?? "Untitled"}\n{document.Width}\n{document.Height}\n{DateTime.Now:O}");

                _logger.LogInformation("Backup created successfully: {BackupPath}", backupPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create backup");
            }
        }

        public async Task<DrawingDocument?> RestoreBackupAsync()
        {
            try
            {
                if (!HasBackup())
                {
                    _logger.LogInformation("No backup available to restore");
                    return null;
                }

                var backupPath = GetBackupPath();
                var metadataPath = GetMetadataPath();

                var metadata = await File.ReadAllLinesAsync(metadataPath);
                var originalPath = metadata.Length > 0 ? metadata[0] : null;

                WriteableBitmap? bitmap = null;
                await Task.Run(() =>
                {
                    using var fileStream = new FileStream(backupPath, FileMode.Open, FileAccess.Read);
                    var decoder = BitmapDecoder.Create(fileStream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                    var frame = decoder.Frames[0];
                    
                    bitmap = new WriteableBitmap(frame);
                    bitmap.Freeze();
                });

                if (bitmap != null)
                {
                    var document = new DrawingDocument
                    {
                        Image = bitmap,
                        FilePath = originalPath != "Untitled" ? originalPath : null,
                        IsModified = true
                    };

                    _logger.LogInformation("Backup restored successfully");
                    return document;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to restore backup");
            }

            return null;
        }

        public bool HasBackup()
        {
            return File.Exists(GetBackupPath()) && File.Exists(GetMetadataPath());
        }

        public void ClearBackup()
        {
            try
            {
                var backupPath = GetBackupPath();
                var metadataPath = GetMetadataPath();

                if (File.Exists(backupPath))
                    File.Delete(backupPath);
                
                if (File.Exists(metadataPath))
                    File.Delete(metadataPath);

                _logger.LogInformation("Backup cleared");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clear backup");
            }
        }

        public void EnableAutoBackup(bool enable, int intervalMinutes = 5)
        {
            _autoBackupEnabled = enable;

            if (enable)
            {
                _autoBackupTimer?.Dispose();
                _autoBackupTimer = new Timer(
                    async _ => await AutoBackupCallback(),
                    null,
                    TimeSpan.FromMinutes(intervalMinutes),
                    TimeSpan.FromMinutes(intervalMinutes));

                _logger.LogInformation("Auto-backup enabled with {Interval} minute interval", intervalMinutes);
            }
            else
            {
                _autoBackupTimer?.Dispose();
                _autoBackupTimer = null;
                _logger.LogInformation("Auto-backup disabled");
            }
        }

        private async Task AutoBackupCallback()
        {
            if (_currentDocument != null && _currentDocument.IsModified)
            {
                await CreateBackupAsync(_currentDocument);
            }
        }

        private string GetBackupPath()
        {
            return Path.Combine(_backupDirectory, "latest_backup.png");
        }

        private string GetMetadataPath()
        {
            return Path.Combine(_backupDirectory, "latest_backup.meta");
        }

        public void Dispose()
        {
            _autoBackupTimer?.Dispose();
        }
    }
}
