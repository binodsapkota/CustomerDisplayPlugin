using CustomerDisplayWinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Timer = System.Windows.Forms.Timer;

namespace CustomerDisplayWinForms.Services
{
    public class DisplayService
    {
        private CustomerDisplayForm _displayForm;
        private Timer _idleTimer;
        private int _idleTimeoutSeconds = 5; // Switch to idle after 5 seconds

        public DisplayService()
        {
            _idleTimer = new Timer();
            _idleTimer.Interval = _idleTimeoutSeconds * 1000;
            _idleTimer.Tick += (s, e) => ShowIdleScreen();
        }

        /// <summary>
        /// Show sale info on the display
        /// </summary>
        public void ShowSale(SaleData sale)
        {
            EnsureForm();

            _displayForm.Invoke((MethodInvoker)(() =>
            {
                _displayForm.ShowIdleScreen();
            }));

            _idleTimer.Stop();
            _idleTimer.Start();
        }

        /// <summary>
        /// Switch the display to idle screen
        /// </summary>
        public void ShowIdleScreen()
        {
            _idleTimer.Stop();

            if (_displayForm == null) return;

            _displayForm.Invoke((MethodInvoker)(() =>
            {
                _displayForm.ShowIdleScreen();
            }));
        }

        /// <summary>
        /// Ensure the display form exists and is visible
        /// </summary>
        private void EnsureForm()
        {
            if (_displayForm == null || _displayForm.IsDisposed)
            {
                _displayForm = new CustomerDisplayForm();
                _displayForm.Show();
            }
        }
    }
}
