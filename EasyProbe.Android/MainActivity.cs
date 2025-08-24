using Android;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.Core.App;
using System;
using System.Linq;
using Xamarin.Forms;

namespace EasyProbe.Droid
{
    [Activity(Label = "EasyProbe", Icon = "@mipmap/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize )]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {

        const int RequestBluetoothId = 1000;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;
            AppCompatDelegate.DefaultNightMode = AppCompatDelegate.ModeNightNo;
            base.OnCreate(savedInstanceState);

            if (Build.VERSION.SdkInt >= BuildVersionCodes.S) // Android 12+
            {
                if (CheckSelfPermission(Android.Manifest.Permission.BluetoothScan) != Permission.Granted ||
                    CheckSelfPermission(Android.Manifest.Permission.BluetoothConnect) != Permission.Granted)
                    {
                        RequestPermissions(new string[] {
                    Android.Manifest.Permission.BluetoothScan,
                    Android.Manifest.Permission.BluetoothConnect
                    }, RequestBluetoothId);
                }
            }
                else
                {
                    if (CheckSelfPermission(Android.Manifest.Permission.AccessFineLocation) != Permission.Granted)
                    {
                        RequestPermissions(new string[] {
                            Android.Manifest.Permission.AccessFineLocation
                        }, RequestBluetoothId);
                    }
            }


            Rg.Plugins.Popup.Popup.Init(this);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);
            Acr.UserDialogs.UserDialogs.Init(this);
            ActivityCompat.RequestPermissions(this,new String[]{
                Manifest.Permission.BluetoothAdmin, Manifest.Permission.AccessFineLocation, Manifest.Permission.AccessCoarseLocation}, 0);
            LoadApplication(new App());
        }
        //public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        //{
        //    Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

        //    base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        //}

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == RequestBluetoothId)
            {
                if (grantResults.All(r => r == Permission.Granted))
                    System.Diagnostics.Debug.WriteLine("✅ Bluetooth permissions granted");
                else
                    System.Diagnostics.Debug.WriteLine("❌ Bluetooth permissions denied");
            }
            MessagingCenter.Send<object, bool>(this, MessengerKeys.BT_READY, true);
            //MessagingCenter.Send<App, bool>((EasyProbe.App)Xamarin.Forms.Application.Current, MessengerKeys.BT_READY, true);
        }
    }
}