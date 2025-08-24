using EasyProbe.Models.Bluetooth;

namespace EasyProbe.Service.Bluetooth
{
    public interface IBluetoothService
    {
        void SetFilter(string filter);
        bool CheckBluetoothState();
        void StartScanner();
        void StopScanner();
        object GetPropValue(object src, string propName);
        TagBluetooth GetLastItem(string tagName);
    }

}
