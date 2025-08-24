using System.Text;
using EasyProbe.Models.Bluetooth;
using EasyProbe.Tools;
using ElaTagClassLibrary.ElaTags.Bluetooth.Data;
using Plugin.BLE;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;
using Plugin.BLE.Abstractions.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using System.Globalization;

namespace EasyProbe.Service.Bluetooth
{
    public partial class BluetoothService : IBluetoothService
    {
        private string Filter = ""; //"PROBE";
        IDisposable adapter = null;
        private bool IsScanning = false;

        private readonly IBluetoothLE _ble;
        private readonly IAdapter _adapter;
        private CancellationTokenSource _scanCts;

        private Dictionary<String, TagBluetooth> devices = new Dictionary<string, TagBluetooth>();

        public TagBluetooth CurrentTag { get; set; }
        public String CurrentTemp { get; set; }

        public BluetoothService()
        {
            _ble = CrossBluetoothLE.Current;
            _adapter = _ble.Adapter;
            // scan callbacks are attached/detached in Start/Stop
        }

        public void SetFilter(string filter)
        {
            this.Filter = filter;
        }

        public void StartScanner()
        {
            System.Diagnostics.Debug.WriteLine("StartScanner fired");

            if (IsScanning)
                return;

            try
            {
                if (_ble.State != BluetoothState.On)
                {
                    // On Android 13+ you cannot programmatically toggle BT. Prompt the user in UI if needed.
                    System.Diagnostics.Debug.WriteLine($"Bluetooth state: {_ble.State}");
                    // Optionally, show a toast or navigate to settings
                }

                _scanCts = new CancellationTokenSource();
                _adapter.ScanMode = ScanMode.Balanced;

                _adapter.DeviceDiscovered += OnDeviceDiscovered;
                _adapter.ScanTimeoutElapsed += OnScanTimeout;

                // Optional filter by advertised service UUID(s) if you know them:
                // var filters = new[] { Guid.Parse("0000xxxx-0000-1000-8000-00805f9b34fb") };
                // await _adapter.StartScanningForDevicesAsync(filters, _scanCts.Token);
                // Using no explicit service filter to keep parity with your current logic:
                Task.Run(async () =>
                {
                    IsScanning = true;
                    try
                    {
                        await _adapter.StartScanningForDevicesAsync(_scanCts.Token);
                    }
                    catch (OperationCanceledException) { }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Scan error: {ex}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"StartScanner exception: {ex}");
            }
        }

        public async void StopScanner()
        {
            System.Diagnostics.Debug.WriteLine("StopScanner fired");

            try
            {
                _scanCts?.Cancel();
                if (_adapter.IsScanning)
                    await _adapter.StopScanningForDevicesAsync();
            }
            catch { /* ignore */ }
            finally
            {
                _adapter.DeviceDiscovered -= OnDeviceDiscovered;
                _adapter.ScanTimeoutElapsed -= OnScanTimeout;
                _scanCts?.Dispose();
                _scanCts = null;
                IsScanning = false;
            }
        }

        private void OnScanTimeout(object sender, EventArgs e)
        {
            // You can auto-restart here if you want continuous scanning:
            // StartScanner();
        }

        private void OnDeviceDiscovered(object sender, DeviceEventArgs e)
        {
            try
            {
                var device = e.Device;
                if (device == null)
                    return;

                // Try to get a "local name" equivalent
                var localName = device.Name;
                if (string.IsNullOrWhiteSpace(localName))
                {
                    // Fallback to advertisement records
                    //localName = device.AdvertisementRecords?
                    //    .FirstOrDefault(r =>
                    //        r.Type == AdvertisementRecordType.CompleteLocalName ||
                    //        r.Type == AdvertisementRecordType.ShortLocalName)
                    //    ?.Data?.GetStringFromUtf8() ?? string.Empty;
                    var nameRec = device.AdvertisementRecords?
                    .FirstOrDefault(r =>
                        r.Type == AdvertisementRecordType.CompleteLocalName ||
                        r.Type == AdvertisementRecordType.ShortLocalName);

                    if (nameRec?.Data != null && nameRec.Data.Length > 0)
                    {
                        try { localName = Encoding.UTF8.GetString(nameRec.Data); }
                        catch { localName = string.Empty; }
                    }
                    else
                    {
                        localName = string.Empty;
                    }
                }

                if (string.IsNullOrWhiteSpace(localName))
                    return;

                if (!string.IsNullOrEmpty(this.Filter) &&
                    (localName.IndexOf(this.Filter, StringComparison.OrdinalIgnoreCase) < 0))
                    return;

                // Pull "Service Data" records like your old code
                var serviceDataRecords = device.AdvertisementRecords?
                    .Where(r => r.Type == AdvertisementRecordType.ServiceData)
                    .ToList();

                if (serviceDataRecords == null || serviceDataRecords.Count == 0)
                    return;

                foreach (var rec in serviceDataRecords)
                {
                    var data = rec.Data; // byte[]
                    if (data == null || data.Length == 0)
                        continue;

                    // Use your existing ELA parser
                    var raw = new AdvertisingValue();
                    raw.setRawData(data);

                    if (!raw.isThermometer())
                        continue;

                    var tag = new TagBluetooth
                    {
                        // RawData used to be IScanResult; store the device (object) to keep parity without breaking types.
                        RawData = device,
                        Temperature = Converter.StringToCelcius(raw.StrDataValue),
                        Farenheit = Converter.CelciusToFaren(raw.StrDataValue),
                        TagName = localName,
                        Rssi = device.Rssi
                    };

                    this.CurrentTag = tag;
                    //this.CurrentTemp = tag.Temperature;
                    this.CurrentTemp = tag.Temperature.ToString(CultureInfo.InvariantCulture);

                    // Upsert dictionary
                    devices[localName] = tag;

                    // Notify UI like before
                    MessagingCenter.Send<App, TagBluetooth>((App)Application.Current, MessengerKeys.UPDATE_TAG, this.CurrentTag);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"OnDeviceDiscovered error: {ex}");
            }
        }

        public TagBluetooth GetLastItem(string tagName)
        {
            if (!string.IsNullOrEmpty(tagName) && devices.TryGetValue(tagName, out var tag))
                return tag;
            return null;
        }

        public object GetPropValue(object src, string propName)
            => src?.GetType().GetProperty(propName)?.GetValue(src, null);

        public bool CheckBluetoothState()
            => CrossBluetoothLE.Current.State == BluetoothState.On;

    }
    // Small helper to decode UTF8 safely from advertisement data
    internal static class AdvExtensions
    {
        public static string GetStringFromUtf8(this byte[] data)
        {
            if (data == null || data.Length == 0) return string.Empty;
            try { return Encoding.UTF8.GetString(data); }
            catch { return string.Empty; }
        }
    }
}
    //public void StartScanner()
    //{
    //    System.Diagnostics.Debug.WriteLine("StartScanner fired");

    //    try
    //        {
    //            if (Xamarin.Forms.Device.RuntimePlatform == Xamarin.Forms.Device.Android)
    //            {
    //                if (CrossBleAdapterAndroid.Current.Status == AdapterStatus.PoweredOff ||
    //                        CrossBleAdapterAndroid.Current.Status == AdapterStatus.Resetting ||
    //                        CrossBleAdapterAndroid.Current.Status == AdapterStatus.Unauthorized ||
    //                        CrossBleAdapterAndroid.Current.Status == AdapterStatus.Unsupported)
    //                {
    //                    CrossBleAdapterAndroid.Current.SetAdapterState(true);
    //                }

    //                adapter = CrossBleAdapterAndroid.Current.Scan().Subscribe(scanResult =>
    //                {
    //                    receiveScanResult(scanResult);
    //                    IsScanning = true;
    //                });
    //            }
    //            else
    //            {
    //                if (CrossBleAdapteriOS.Current.Status == AdapterStatus.PoweredOff ||
    //                   CrossBleAdapteriOS.Current.Status == AdapterStatus.Resetting ||
    //                   CrossBleAdapteriOS.Current.Status == AdapterStatus.Unauthorized ||
    //                   CrossBleAdapteriOS.Current.Status == AdapterStatus.Unsupported)
    //                {
    //                    if (CrossBleAdapteriOS.Current.CanOpenSettings())
    //                        CrossBleAdapteriOS.Current.OpenSettings();
    //                }
    //                else
    //                {
    //                    adapter = CrossBleAdapteriOS.Current.Scan().Subscribe(scanResult =>
    //                    {
    //                        receiveScanResult(scanResult);
    //                        IsScanning = true;
    //                    });
    //                }
    //            }
    //        }
    //        catch (Exception)
    //        {

    //        }

    //}

    //public void StopScanner()
    //{
    //    System.Diagnostics.Debug.WriteLine("StopScanner fired");
    //    adapter.Dispose();
    //    IsScanning = false;
    //}

    //private void receiveScanResult(IScanResult scanResult)
    //{

    //    if(scanResult.AdvertisementData.LocalName == null) { return; }

    //    if (scanResult.AdvertisementData.LocalName.Equals("")) { return; }

    //    if (this.Filter == "" || scanResult.AdvertisementData.LocalName.ToUpper().Contains(this.Filter.ToUpper()))
    //    {
    //        if (scanResult.AdvertisementData.ServiceData != null)
    //        {
    //            foreach (byte[] data in scanResult.AdvertisementData.ServiceData)
    //            {
    //                var raw = new AdvertisingValue();
    //                raw.setRawData(data);
    //                if (raw.isThermometer())
    //                {
    //                    TagBluetooth tag = new TagBluetooth()
    //                    {
    //                        RawData = scanResult,
    //                        Temperature = Converter.StringToCelcius(raw.StrDataValue),
    //                        Farenheit = Converter.CelciusToFaren(raw.StrDataValue),
    //                        TagName = scanResult.AdvertisementData.LocalName,
    //                        Rssi = scanResult.Rssi
    //                    };
    //                    this.CurrentTag = tag;
    //                    if (this.devices.ContainsKey(tag.TagName))
    //                        this.devices[tag.TagName] = tag;
    //                    else
    //                        this.devices.Add(tag.TagName, tag);
    //                    MessagingCenter.Send<App, TagBluetooth>((App)Application.Current, MessengerKeys.UPDATE_TAG, this.CurrentTag);
    //                }

    //            }
    //        }
    //    }
    //}

    //public TagBluetooth GetLastItem(string tagName)
    //{
    //    if (tagName != String.Empty || tagName != "")
    //        return this.devices[tagName];
    //    else
    //        return null;
    //}

    //public object GetPropValue(object src, string propName)
    //{
    //    return src.GetType().GetProperty(propName).GetValue(src, null);
    //}

    //public bool CheckBluetoothState()
    //{
    //    throw new NotImplementedException();
    //}
//}

//}
