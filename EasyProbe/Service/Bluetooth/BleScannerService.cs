using EasyProbe.Models.Bluetooth;
using Plugin.BluetoothLE;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using System;
using System.Collections.Generic;
using Plugin.BluetoothLE;
using Xamarin.Forms;
using EasyProbe.Models.Bluetooth;

namespace EasyProbe.Service.Bluetooth
{
    public class BleScannerService
    {
        IDisposable _scan;
        readonly HashSet<string> _seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public bool IsScanning => _scan != null;

        public void StartScan()
        {
            //StopScan();           // never double-scan
            //_seen.Clear();

            //// Optional: check adapter state for better logs
            //var status = CrossBleAdapter.Current.Status;
            //System.Diagnostics.Debug.WriteLine($"BT adapter status: {status}");
            //if (!status.HasFlag(AdapterStatus.PoweredOn))
            //{
            //    System.Diagnostics.Debug.WriteLine("Bluetooth is not PoweredOn; aborting scan.");
            //    return;
            //}

            //_scan = CrossBleAdapter.Current
            //    .Scan()           // add filters here if needed
            //    .Subscribe(result =>
            //    {
            //        var dev = result?.Device;
            //        if (dev == null) return;

            //        var id = dev.Uuid.ToString();
            //        if (!_seen.Add(id)) return; // skip duplicates

            //        var tag = new TagBluetooth
            //        {
            //            TagName = string.IsNullOrWhiteSpace(dev.Name) ? id : dev.Name
            //        };

            //        // Publish to VM
            //        MessagingCenter.Send<App, TagBluetooth>((App)Application.Current,
            //            MessengerKeys.UPDATE_TAG, tag);

            //        System.Diagnostics.Debug.WriteLine($"📡 Found: {tag.TagName} ({id}) RSSI:{result.Rssi}");
            //    },
            //    ex => System.Diagnostics.Debug.WriteLine($"⚠️ Scan error: {ex}"));
        }

        public void StopScan()
        {
            //_scan?.Dispose();
            //_scan = null;
        }
    }
}
