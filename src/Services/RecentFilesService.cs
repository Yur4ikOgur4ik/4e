using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DrawingApp.Services
{
    public interface IRecentFilesService
    {
        IReadOnlyList<string> RecentFiles { get; }
        void AddFile(string filePath);
        void RemoveFile(string filePath);
        void Clear();
        void Load();
        void Save();
        event EventHandler? RecentFilesChanged;
    }

    public class RecentFilesService : IRecentFilesService
    {
        private const int MaxRecentFiles = 10;
        private const string RecentFilesFileName = "recent_files.json";
        private readonly List<string> _recentFiles = new();
        private readonly string _appDataPath;

        public IReadOnlyList<string> RecentFiles => _recentFiles.AsReadOnly();
        public event EventHandler? RecentFilesChanged;

        public RecentFilesService()
        {
            _appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DrawingApp");
            
            Directory.CreateDirectory(_appDataPath);
            Load();
        }

        public void AddFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            // Remove if already exists (to move to top)
            _recentFiles.Remove(filePath);
            
            // Add to beginning
            _recentFiles.Insert(0, filePath);
            
            // Limit to max count
            while (_recentFiles.Count > MaxRecentFiles)
            {
                _recentFiles.RemoveAt(_recentFiles.Count - 1);
            }

            Save();
            OnRecentFilesChanged();
        }

        public void RemoveFile(string filePath)
        {
            if (_recentFiles.Remove(filePath))
            {
                Save();
                OnRecentFilesChanged();
            }
        }

        public void Clear()
        {
            _recentFiles.Clear();
            Save();
            OnRecentFilesChanged();
        }

        public void Load()
        {
            var filePath = Path.Combine(_appDataPath, RecentFilesFileName);
            
            if (!File.Exists(filePath))
                return;

            try
            {
                var json = File.ReadAllText(filePath);
                var files = JsonSerializer.Deserialize<List<string>>(json);
                
                if (files != null)
                {
                    _recentFiles.Clear();
                    _recentFiles.AddRange(files.Where(f => File.Exists(f)));
                    OnRecentFilesChanged();
                }
            }
            catch
            {
                // Ignore load errors
            }
        }

        public void Save()
        {
            var filePath = Path.Combine(_appDataPath, RecentFilesFileName);
            
            try
            {
                var json = JsonSerializer.Serialize(_recentFiles, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                File.WriteAllText(filePath, json);
            }
            catch
            {
                // Ignore save errors
            }
        }

        private void OnRecentFilesChanged()
        {
            RecentFilesChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
