using Plugin.BLE.Abstractions.Contracts;   // NEW: xabre Plugin.BLE
using System;
using System.Globalization;
using Xamarin.Forms;

namespace EasyProbe.Models.Bluetooth
{
    public class TagBluetooth : BindableObject
    {
        // Was: public IScanResult RawData = null;  (old Allan Ritchie lib)
        // Now use Plugin.BLE's device abstraction:
        public IDevice RawData { get; set; }

        private string tagName = string.Empty;
        private float temperature = 0.0f;
        private float farenheit = 0.0f;
        private int rssi = 0;

        public string TagName
        {
            get => tagName;
            set
            {
                if (tagName != value)
                {
                    tagName = value;
                    OnPropertyChanged();
                }
            }
        }

        public float Temperature
        {
            get => temperature;
            set
            {
                if (Math.Abs(temperature - value) > float.Epsilon)
                {
                    temperature = value;
                    OnPropertyChanged();
                }
            }
        }

        public float Farenheit
        {
            get => farenheit;
            set
            {
                if (Math.Abs(farenheit - value) > float.Epsilon)
                {
                    farenheit = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Rssi
        {
            get => rssi;
            set
            {
                if (rssi != value)
                {
                    rssi = value;
                    OnPropertyChanged();
                }
            }
        }

        public override string ToString()
        {
            return "Name :" + TagName + "\n" +
                   "Rssi :" + Rssi + "\n" +
                   "Temperature :" + Temperature.ToString(CultureInfo.InvariantCulture) + "\n" +
                   "Farenheit :" + Farenheit.ToString(CultureInfo.InvariantCulture) + "\n";
        }
    }
}