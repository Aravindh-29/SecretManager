using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Pages
{
    public class MainFlyoutPage: FlyoutPage
    {
        public MainFlyoutPage() 
        { 
            Flyout = new MenuPage(this);
            Detail = new NavigationPage(new HomePage());
        }

    }
}
