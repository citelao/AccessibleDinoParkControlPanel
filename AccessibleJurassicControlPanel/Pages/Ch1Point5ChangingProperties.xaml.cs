using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AccessibleJurassicControlPanel.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Ch1Point5ChangingProperties : Page
    {
        public int NumRaptors = 1;

        public Ch1Point5ChangingProperties()
        {
            this.InitializeComponent();
        }

        private void RaptorRequestButton_Click(object sender, RoutedEventArgs e)
        {
            NumRaptors++;
            AutomationProperties.SetFullDescription(RaptorRequestButton, $"{NumRaptors} raptors so far");
            RaptorStatus.Text = $"{NumRaptors} raptors so far.";
        }
    }
}
