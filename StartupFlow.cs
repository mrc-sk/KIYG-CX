using System.Diagnostics;

namespace KIYG_CX
{
    internal sealed class StartupApplicationContext : ApplicationContext
    {
        private readonly bool hasConfigurationFile;
        private readonly Main startupForm;
        private readonly TimeSpan minimumDisplayTime;

        public StartupApplicationContext(bool hasConfigurationFile)
        {
            this.hasConfigurationFile = hasConfigurationFile;
            minimumDisplayTime = TimeSpan.FromMilliseconds(
                2200 + (StartupDiagnostics.LanguageCount * 55) + (hasConfigurationFile ? 250 : 700));

            startupForm = new Main();
            MainForm = startupForm;
            startupForm.Shown += ShowDestinationAfterLoading;
            startupForm.Show();
        }

        private async void ShowDestinationAfterLoading(object? sender, EventArgs e)
        {
            await Task.Delay(minimumDisplayTime);

            if (startupForm.IsDisposed)
                return;

            if (hasConfigurationFile)
            {
                await WriteStartupLogAsync();
                return;
            }

            var setupForm = new Initialsetup1();
            setupForm.Shown += async (_, _) => await WriteStartupLogAsync();
            MainForm = setupForm;
            setupForm.Show();
            startupForm.Close();
        }

        private async Task WriteStartupLogAsync()
        {
            try
            {
                await Task.Run(() => StartupDiagnostics.WriteStartupLog(hasConfigurationFile));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
            {
                Trace.TraceError("Failed to write startup diagnostics: {0}", ex);
                MessageBox.Show(
                    $"无法写入启动检查日志。应用将继续运行。\n{ex.Message}",
                    "启动日志写入失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
