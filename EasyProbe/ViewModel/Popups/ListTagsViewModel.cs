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

        readonly BleScannerService _bluetooth = new BleScannerService();
        public ICommand ScanCommand { get; }


        public ListTagsViewModel()
        {
            Items.Clear();

            MessagingCenter.Send<App, string>((App)Application.Current, MessengerKeys.UPDATE_FILTER, "");
            MessagingCenter.Subscribe<App, TagBluetooth>((App)Application.Current, MessengerKeys.UPDATE_TAG, OnUpdate);
            
            // NEW: start scan manually (button)
            ScanCommand = new Xamarin.Forms.Command(StartScanSafe);
            MessagingCenter.Subscribe<object, bool>(this, MessengerKeys.BT_READY, (sender, ready) =>
            {
                if (ready) StartScanSafe();   // your method that calls BluetoothService.StartScan()
            });
        }
        void StartScanSafe()
        {
            try { _bluetooth.StartScan(); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Scan start failed: {ex}"); }
        }

        void OnUpdate(App sender, TagBluetooth tagNew)
        {
            bool exist = Items.Any(tag => tag.TagName == tagNew.TagName);
            if (!exist)
                Items.Add(tagNew);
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
    }
}
