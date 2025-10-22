using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;


using CustomerDisplayWinForms.Services;

using System.Threading.Tasks;
using Timer = System.Windows.Forms.Timer;
using CustomerDisplayWinForms.Utils;
using System.Net;
using System.Text;

namespace CustomerDisplayWinForms
{
    public partial class MainForm : Form
    {
        private CustomerDisplayForm _displayForm;
        private LocalHttpServer _httpServer;
        public MainForm()
        {
            InitializeComponent();

            
            this.FormBorderStyle = FormBorderStyle.None;
            //this.WindowState = FormWindowState.Maximized;
            //this.TopMost = true;
            
            _displayForm = new CustomerDisplayForm();
            _displayForm.Show();
            

            _httpServer = new LocalHttpServer(_displayForm);
            _httpServer.Start();

        }

    }
}
