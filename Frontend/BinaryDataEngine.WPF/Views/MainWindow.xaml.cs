// File: MainWindow.xaml.cs
// Description: Code-behind for MainWindow UI, initializes view model and handles window events.
// Dependencies: System.Windows, BinaryDataEngine.WPF.ViewModels, System.Windows.Controls
// Performance: UI thread; keep logic lightweight to maintain responsive interface.
using System.Windows;
using System.Windows.Controls;
using BinaryDataEngine.WPF.ViewModels;

namespace BinaryDataEngine.WPF.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        /// <summary>
        /// Called when TreeViewItem is expanded - loads children asynchronously.
        /// </summary>
        private void OnTreeViewItemExpanded(object sender, RoutedEventArgs e)
        {
            if (e.Source is TreeViewItem treeViewItem && 
                treeViewItem.DataContext is FileViewModel folderVm &&
                DataContext is MainViewModel mainVm)
            {
                // Execute ExpandFolderCommand with the folder view model
                mainVm.ExpandFolderCommand?.Execute(folderVm);
            }
            e.Handled = true;
        }
    }
}
