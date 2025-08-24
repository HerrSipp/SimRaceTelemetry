using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SimRaceTelemetry.ViewModels
{
    public class TelemetryViewModel : INotifyPropertyChanged
    {
        private float _speedKmh;
        public float SpeedKmh
        {
            get => _speedKmh;
            set { _speedKmh = value; OnPropertyChanged(); }
        }

        private float _rpm;
        public float Rpm
        {
            get => _rpm;
            set { _rpm = value; OnPropertyChanged(); }
        }

        private int _gearRaw;
        public int GearRaw
        {
            get => _gearRaw;
            set
            {
                _gearRaw = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(GearDisplay));
            }
        }

        private string _gearDisplay;
        public string GearDisplay
        {
            get => _gearDisplay;
            set { _gearDisplay = value; OnPropertyChanged(); }
        }

        private float _throttle;
        public float Throttle
        {
            get => _throttle;
            set { _throttle = value; OnPropertyChanged(); }
        }

        private float _brake;
        public float Brake
        {
            get => _brake;
            set { _brake = value; OnPropertyChanged(); }
        }

        private string _CurrentLap;
        public string CurrentLap
        {
            get => _CurrentLap;
            set { _CurrentLap = value; OnPropertyChanged(); }
        }

        private string _BestLap;
        public string BestLap
        {
            get => _BestLap;
            set { _BestLap = value; OnPropertyChanged(); }
        }

        private string _LastLap;
        public string LastLap
        {
            get => _LastLap;
            set { _LastLap = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
