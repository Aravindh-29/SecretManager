using System;
using Microsoft.Maui.Controls;

namespace Test.Pages
{
    public partial class MenuPage : ContentPage
    {
        private MainFlyoutPage _mainPage;

        public MenuPage(MainFlyoutPage mainPage)
        {
            InitializeComponent();
            _mainPage = mainPage;

            BindingContext = new MenuPageViewModel();
        }

        // Example method, call this when category item is tapped or selected
        private void OnCategorySelected(string categoryName)
        {
            // Replace the Detail with a new NavigationPage containing the PasswordEntryPage
            _mainPage.Detail = new NavigationPage(new PasswordEntryPage(categoryName));
            _mainPage.IsPresented = false;
        }

        private void CategoryLabel_Tapped(object sender, EventArgs e)
        {
            var label = sender as Label;
            if (label != null)
            {
                string categoryName = label.Text;
                OnCategorySelected(categoryName);
            }
        }

    }
}
