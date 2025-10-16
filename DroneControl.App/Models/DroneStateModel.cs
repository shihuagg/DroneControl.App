using LiveCharts;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneControl.App.Models
{
    public class DroneStateModel:BindableBase
    {
        // 经度
        private string _longitude;
        public string Longitude
        {
            get => _longitude;
            set => SetProperty(ref _longitude, value);
        }

        // 纬度
        private string _latitude;
        public string Latitude
        {
            get => _latitude;
            set => SetProperty(ref _latitude, value);
            
        }

        // 高度
        private string _altitude;
        public string Altitude
        {
            get => _altitude;
            set
            {
                SetProperty(ref _altitude, value);
                AltitudeHistory.Add(double.Parse(value));
                if (AltitudeHistory.Count > 5)
                {
                    AltitudeHistory.RemoveAt(0);
                }
            }
            
        }

        // 滚转角
        private string _roll;
        public string Roll
        {
            get => _roll;
            set => SetProperty(ref _roll, value);
            
        }

        // 偏航角
        private string _yaw;
        public string Yaw
        {
            get => _yaw;
            set => SetProperty(ref _yaw, value);
            
        }

        // 俯仰角
        private string _pitch;
        public string Pitch
        {
            get => _pitch;
            set => SetProperty(ref _pitch, value);
            
        }

        // 速度
        private string _speed;
        public string Speed
        {
            get => _speed;
            set
            {
                SetProperty(ref _speed, value);
                SpeedHistory.Add(double.Parse(value));
                if (SpeedHistory.Count > 5)
                {
                    SpeedHistory.RemoveAt(0);
                }
            }
            
        }

        // 飞行状态数据   速度  高度
        public ChartValues<double> SpeedHistory { get; set; } = new ChartValues<double>();
        public ChartValues<double> AltitudeHistory { get; set; } = new ChartValues<double>();
    }
}
