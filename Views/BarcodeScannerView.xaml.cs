using BarcodeScanning;
using CommunityToolkit.Mvvm.Input;
using food_tracker.ViewModel;


namespace food_tracker.Views;

public partial class BarcodeScannerView : ContentPage
{

    public BarcodeScannerView()
    {
        InitializeComponent();

        BindingContext = new BarcodeScannerViewModel();


    }



    protected override async void OnAppearing()
    {
        await Methods.AskForRequiredPermissionAsync();
        base.OnAppearing();
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Permission Denied", "Camera permission is required.", "OK");
        }
        Barcode.CameraEnabled = true;
        
    }

    private void OnBarcodeDetected(object sender, OnDetectionFinishedEventArg e)
    {
        if (e.BarcodeResults.Count > 0)
        {
            string barcodeString = $"CODE: 0{e.BarcodeResults.FirstOrDefault().RawValue}";
            Console.WriteLine(barcodeString);
        }

    }
}
