using Microsoft.AspNetCore.SignalR.Client;


namespace CustomerDisplayWinForms.Services
{
    internal class CommunicationService
    {
        private HubConnection connection;
        private DisplayService displayService;

        public CommunicationService(string hubUrl, DisplayService display)
        {
            displayService = display;

            connection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();

            // Listen for "NewSale" event from server
            //connection.On<string>("NewSale", saleInfo =>
            //{
            //    displayService.ShowSale(saleInfo);
            //});
        }

        // Start the connection
        public async Task StartAsync()
        {
            try
            {
                await connection.StartAsync();
                Console.WriteLine("SignalR Connected!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SignalR connection failed: " + ex.Message);
            }
        }

        // Stop the connection
        public async Task StopAsync()
        {
            await connection.StopAsync();
        }
    }
}
