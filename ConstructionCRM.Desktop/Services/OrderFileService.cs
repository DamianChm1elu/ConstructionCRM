using System;
using System.IO;

namespace ConstructionCRM.Desktop.Services
{
    public class OrderFileService
    {
        private readonly string _basePath;

        public OrderFileService()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _basePath = Path.Combine(appData, "ConstructionCRM", "Files");
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        public string GetOrderFolderPath(int orderId)
        {
            string path = Path.Combine(_basePath, orderId.ToString());
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        public string SaveFile(string sourcePath, int orderId)
        {
            string folder = GetOrderFolderPath(orderId);
            string fileName = Path.GetFileName(sourcePath);
            string destPath = Path.Combine(folder, fileName);

            // Handle duplicates
            if (File.Exists(destPath))
            {
                string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                string ext = Path.GetExtension(fileName);
                fileName = $"{nameWithoutExt}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                destPath = Path.Combine(folder, fileName);
            }

            File.Copy(sourcePath, destPath);
            // Return relative path: "{OrderId}\{FileName}"
            return Path.Combine(orderId.ToString(), fileName);
        }

        public string GetFullPath(string relativePath)
        {
            return Path.Combine(_basePath, relativePath);
        }
        
        public void OpenFile(string relativePath)
        {
            string fullPath = GetFullPath(relativePath);
            if (File.Exists(fullPath))
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = fullPath,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            else
            {
               throw new FileNotFoundException("Nie znaleziono pliku.", fullPath);
            }
        }
    }
}
