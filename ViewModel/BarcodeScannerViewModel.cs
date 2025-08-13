using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace food_tracker.ViewModel;

public partial class BarcodeScannerViewModel : ObservableObject
{

    [ObservableProperty]
    private string barcodeString;
    public BarcodeScannerViewModel() {
    
    }

    

}
