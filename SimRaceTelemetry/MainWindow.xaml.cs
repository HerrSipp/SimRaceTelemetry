using SimRaceTelemetry.Models;
using SimRaceTelemetry.Services;
using SimRaceTelemetry.Services.SimRaceTelemetry.Services;
using SimRaceTelemetry.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimRaceTelemetry
{
    public partial class MainWindow : Window
    {
        private readonly ForzaUdpListener _listener;
        private readonly TelemetryViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new TelemetryViewModel();
            DataContext = _viewModel;   // <-- WPF Binding aktivieren

            _listener = new ForzaUdpListener();
            _listener.DataReceived += OnDataReceived;
            _ = _listener.StartListeningAsync();
        }

        private void OnDataReceived(byte[] data)
        {
            try
            {
                var forzaData = ForzaParser.FromBytes(data);

                Dispatcher.Invoke(() =>
                {
                    _viewModel.SpeedKmh = ForzaParser.CalculateSpeedKmh(forzaData);
                    _viewModel.Rpm = forzaData.CurrentEngineRpm;
                    _viewModel.GearRaw = (int)forzaData.Gear;
                    // Throttle in % (0–100)
                    _viewModel.Throttle = forzaData.Throttle / 255f * 100f;

                    // Brake in % (0–100)
                    _viewModel.Brake = forzaData.Brake / 255f * 100f;

                    // Gear → "N", "R" oder Zahl
                    if (forzaData.Gear == 0)
                        _viewModel.GearDisplay = "N";
                    else if (forzaData.Gear < 0)
                        _viewModel.GearDisplay = "R";
                    else
                        _viewModel.GearDisplay = forzaData.Gear.ToString();

                    _viewModel.CurrentLap = TimeSpan.FromSeconds(forzaData.CurrentLap).ToString(@"mm\:ss\.fff");
                    
                    
                    _viewModel.BestLap = TimeSpan.FromSeconds(forzaData.BestLap).ToString(@"mm\:ss\.fff");
                    
                    
                    _viewModel.LastLap = TimeSpan.FromSeconds(forzaData.LastLap).ToString(@"mm\:ss\.fff");
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Parsing-Fehler: {ex.Message}");
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _listener.Dispose();
            base.OnClosed(e);
        }
    }
}