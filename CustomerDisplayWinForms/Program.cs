namespace CustomerDisplayWinForms
{
    internal static class Program
    {
        // Mutex ensures single instance
        static Mutex mutex = new Mutex(true, "CustomerDisplayWinFormsMutex");

        [STAThread]
        static void Main()
        {
            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {
                // Another instance is already running
                MessageBox.Show("Customer display is already running.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}