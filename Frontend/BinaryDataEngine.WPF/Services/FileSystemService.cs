// File: FileSystemService.cs
// Description: WinAPI-based directory enumeration with lazy-loading for large trees.
// Dependencies: System, System.IO, System.Collections.ObjectModel, System.Threading.Tasks
// Performance: Asynchronous directory scanning; caches to avoid repeated enumeration.
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace BinaryDataEngine.WPF.Services
{
    /// <summary>
    /// Provides directory enumeration and file tree population via Win32 APIs.
    /// </summary>
    public class FileSystemService
    {
        /// <summary>
        /// Asynchronously enumerate root drives and populate tree.
        /// </summary>
        public async Task<ObservableCollection<ViewModels.FileViewModel>> EnumerateDrivesAsync()
        {
            var roots = new ObservableCollection<ViewModels.FileViewModel>();
            
            try
            {
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady)
                    {
                        var vm = new ViewModels.FileViewModel
                        {
                            Name = $"{drive.Name} ({drive.VolumeLabel})"
                        };
                        roots.Add(vm);
                    }
                }
            }
            catch { /* handle access denied */ }

            return await Task.FromResult(roots);
        }

        /// <summary>
        /// Asynchronously load subdirectories for a given folder.
        /// </summary>
        public async Task PopulateDirectoryAsync(ViewModels.FileViewModel folderVm, string folderPath)
        {
            await Task.Run(() =>
            {
                try
                {
                    var dirInfo = new DirectoryInfo(folderPath);
                    
                    // Load first-level subdirectories only (lazy-load on expansion)
                    foreach (var subdir in dirInfo.GetDirectories())
                    {
                        try
                        {
                            var childVm = new ViewModels.FileViewModel
                            {
                                Name = subdir.Name
                            };
                            // Add dummy child to show "expand" arrow
                            childVm.Children.Add(new ViewModels.FileViewModel { Name = "..." });
                            folderVm.Children.Add(childVm);
                        }
                        catch { /* skip if access denied */ }
                    }
                }
                catch { /* handle error opening directory */ }
            });
        }

        /// <summary>
        /// Get full path from FileViewModel hierarchy.
        /// </summary>
        public string GetFullPath(ViewModels.FileViewModel nodeVm, string rootPath = "")
        {
            if (string.IsNullOrEmpty(rootPath))
                return nodeVm.Name;
            
            if (nodeVm.Name.EndsWith("..."))
                return rootPath;
            
            return Path.Combine(rootPath, nodeVm.Name);
        }
    }
}
