using Test.Pages;

namespace Test
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new MainFlyoutPage();
        }
        
    }
}
