using EasyProbe.Models.Bluetooth;
using EasyProbe.Service.Bluetooth;
using EasyProbe.ViewModel.Base;
using MvvmHelpers.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace EasyProbe.ViewModel.Popups
{
    public class ListTagsViewModel : ViewModelBase
    {
        ObservableCollection<TagBluetooth> items = new ObservableCollection<TagBluetooth>();
        TagBluetooth currentItem = null;

        private readonly IBluetoothService _bluetooth;
        public ICommand ScanCommand { get; }


        public ListTagsViewModel(IBluetoothService bluetoothService)
        {
            _bluetooth = bluetoothService ?? throw new ArgumentNullException(nameof(bluetoothService));
            Items.Clear();

            MessagingCenter.Send<App, string>((App)Application.Current, MessengerKeys.UPDATE_FILTER, "");
            MessagingCenter.Subscribe<App, TagBluetooth>((App)Application.Current, MessengerKeys.UPDATE_TAG, OnUpdate);
            ScanCommand = new Xamarin.Forms.Command(StartScanSafe);
            // NEW: start scan manually (button)
            //ScanCommand = new Xamarin.Forms.Command(StartScanSafe);
            //MessagingCenter.Subscribe<object, bool>(this, MessengerKeys.BT_READY, (sender, ready) =>
            //{
            //if (ready) StartScanSafe();   // your method that calls BluetoothService.StartScan()
            //});
        }
        void StartScanSafe()
        {
            try { _bluetooth.StopScanner(); } catch { /* ignore */ }
            try { _bluetooth.StartScanner(); } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        void OnUpdate(App sender, TagBluetooth tagNew)
        {
            //    bool exist = Items.Any(tag => tag.TagName == tagNew.TagName);
            //    if (!exist)
            //        Items.Add(tagNew);
            if (tagNew == null || string.IsNullOrWhiteSpace(tagNew.TagName))
                return;

            Device.BeginInvokeOnMainThread(() =>
            {
                var existing = Items.FirstOrDefault(t => t.TagName == tagNew.TagName);
                if (existing == null)
                {
                    Items.Add(tagNew);
                }
                else
                {
                    // Update existing bindable properties to refresh UI
                    existing.Temperature = tagNew.Temperature;
                    existing.Farenheit   = tagNew.Farenheit;
                    existing.Rssi        = tagNew.Rssi;
                }
            });
        }

        public ObservableCollection<TagBluetooth> Items
        {
            get => items;
            set => SetProperty(ref items, value);
        }
        public TagBluetooth CurrentItem
        {
            get { return currentItem; }
            set { 
                if(currentItem != value)
                {
                    currentItem = value;
                    MessagingCenter.Send<App, string>((App)Application.Current, MessengerKeys.UPDATE_FILTER, value.TagName);
                    SetProperty(ref currentItem, value);
                }
            }
        }

        public void Dispose()
        {
            try
            {
                MessagingCenter.Unsubscribe<App, TagBluetooth>(this, MessengerKeys.UPDATE_TAG);
                _bluetooth?.StopScanner();
            }
            catch { /* ignore */ }
        }
    }
}
