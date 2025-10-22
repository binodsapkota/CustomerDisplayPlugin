

using System.IO.Ports;

namespace CustomerDisplayWinForms.Services
{
    public static class CashDrawerService
    {
        private static string portName = "COM1"; // Replace with actual COM port

        public static void Open()
        {
            try
            {
                using SerialPort port = new SerialPort(portName, 9600);
                port.Open();
                byte[] openCommand = new byte[] { 27, 112, 0, 25, 250 }; // ESC/POS command
                port.Write(openCommand, 0, openCommand.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error opening cash drawer: " + ex.Message);
            }
        }

        public static void OpenManual()
        {
            Open();
        }
    }
}
