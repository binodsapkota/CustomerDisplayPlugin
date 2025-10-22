using CustomerDisplayWinForms.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomerDisplayWinForms
{
    public partial class CustomerDisplayForm : Form
    {
        private Label lblSaleInfo;
        public CustomerDisplayForm()
        {
            InitializeComponent();
            lblSaleInfo = new Label()
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Arial", 24),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Text = "Idle Screen"
            };
            Controls.Add(lblSaleInfo);

            Load += CustomerDisplayForm_Load;
        }
        private void CustomerDisplayForm_Load(object sender, EventArgs e)
        {
            // Get target screen: secondary if exists, otherwise primary
            Screen targetScreen = Screen.AllScreens.Length > 1
                ? Screen.AllScreens[1]
                : Screen.PrimaryScreen;

            // Set window to fill the target screen
            StartPosition = FormStartPosition.Manual;
            Location = targetScreen.Bounds.Location;
            Size = targetScreen.Bounds.Size;

            // Fullscreen without borders
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
        }

        public void ShowSale(SaleData sale)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowSale(sale)));
                return;
            }

            string text = $"Sale #{sale.Id}\nTotal: {sale.Total:C}\n";

            foreach (var item in sale.Items)
                text += $"{item.Quantity} x {item.Name} @ {item.Price:C}\n";

            lblSaleInfo.Text = text;
        }

        public void ShowIdleScreen()
        {
            // TODO: Clear screen or show default message
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowIdleScreen()));
                return;
            }
            lblSaleInfo.Text = "Idle Screen";
        }
    }
}
