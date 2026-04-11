using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace BinaryDataEngine.WPF.Services
{
    /// <summary>
    /// Provides directory enumeration and file tree population.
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
                            Name = $"{drive.Name} ({drive.VolumeLabel})",
                            Path = drive.RootDirectory.FullName,
                            IsDirectory = true
                        };
                        // Add dummy child to show expand arrow
                        vm.Children.Add(new ViewModels.FileViewModel { Name = "..." });
                        roots.Add(vm);
                    }
                }
            }
            catch { /* handle access denied */ }

            return await Task.FromResult(roots);
        }

        /// <summary>
        /// Asynchronously load subdirectories and files for a given folder using its Path property.
        /// </summary>
        public Task PopulateDirectoryAsync(ViewModels.FileViewModel folderVm)
        {
            return PopulateDirectoryAsync(folderVm, folderVm.Path);
        }

        /// <summary>
        /// Asynchronously load subdirectories and files for a given folder.
        /// </summary>
        public async Task PopulateDirectoryAsync(ViewModels.FileViewModel folderVm, string folderPath)
        {
            await Task.Run(() =>
            {
                try
                {
                    var dirInfo = new DirectoryInfo(folderPath);
                    if (!dirInfo.Exists) return;

                    // Load subdirectories
                    foreach (var subdir in dirInfo.GetDirectories())
                    {
                        try
                        {
                            var childVm = new ViewModels.FileViewModel
                            {
                                Name = subdir.Name,
                                Path = subdir.FullName,
                                IsDirectory = true
                            };
                            // Add dummy child to show "expand" arrow
                            childVm.Children.Add(new ViewModels.FileViewModel { Name = "..." });
                            folderVm.Children.Add(childVm);
                        }
                        catch { /* skip if access denied */ }
                    }

                    // Load files
                    foreach (var file in dirInfo.GetFiles())
                    {
                        try
                        {
                            var childVm = new ViewModels.FileViewModel
                            {
                                Name = file.Name,
                                Path = file.FullName,
                                IsDirectory = false
                            };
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
            if (!string.IsNullOrEmpty(nodeVm.Path))
                return nodeVm.Path;

            if (string.IsNullOrEmpty(rootPath))
                return nodeVm.Name;

            return System.IO.Path.Combine(rootPath, nodeVm.Name);
        }
    }
}
