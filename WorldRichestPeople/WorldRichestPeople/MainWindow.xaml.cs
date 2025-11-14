using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WorldRichestPeople
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private bool _initialized;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void RootHost_Loaded(object sender, RoutedEventArgs e)
        {
            if (_initialized) return;
            _initialized = true;

            if (RootHost.DataContext is not RichestPeopleViewModel vm)
                return;

            bool apiOk;
            try
            {
                apiOk = await vm.CheckApiAsync();
            }
            catch
            {
                apiOk = false;
            }

            if (apiOk)
            {
                await vm.RefreshForSelectedYearAsync();
                return;
            }

            MissingApiDialog.XamlRoot = RootHost.XamlRoot;

            var result = await ShowDialogAfterOtherDialogsAsync(
                MissingApiDialog,
                RootHost,
                timeout: TimeSpan.FromSeconds(60),
                retryDelayMs: 200);

            if (result == ContentDialogResult.Primary)
            {
                await vm.RefreshForSelectedYearAsync();
            }
            else if (result == ContentDialogResult.Secondary)
            {
                Application.Current.Exit();
            }
            else
            {
            }
        }

        private static async Task<ContentDialogResult> ShowDialogAfterOtherDialogsAsync(
            ContentDialog dialog,
            FrameworkElement root,
            TimeSpan? timeout,
            int retryDelayMs)
        {
            dialog.XamlRoot = root.XamlRoot;

            var sw = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    return await dialog.ShowAsync();
                }
                catch (COMException)
                {
                    if (timeout.HasValue && sw.Elapsed >= timeout.Value)
                        return ContentDialogResult.None;

                    await Task.Delay(retryDelayMs);
                }
                catch (InvalidOperationException)
                {
                    if (timeout.HasValue && sw.Elapsed >= timeout.Value)
                        return ContentDialogResult.None;

                    await Task.Delay(retryDelayMs);
                }
            }
        }
    }
}
