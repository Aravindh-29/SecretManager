using Test.Models;
using Microsoft.Maui.Controls;

namespace Test.Pages
{
    public partial class PasswordEntryPage : ContentPage
    {
        private readonly PasswordEntryViewModel _viewModel;

        public PasswordEntryPage(string categoryName)
        {
            InitializeComponent();

            _viewModel = new PasswordEntryViewModel(categoryName);
            BindingContext = _viewModel;

            CategoryLabel.Text = categoryName;
        }

        private async void OnAddNewItemClicked(object sender, System.EventArgs e)
        {
            string result = await DisplayPromptAsync(
                "New Entry",
                "How many fields do you want?",
                "OK",
                "Cancel",
                "3",
                -1,
                Keyboard.Numeric);

            if (!int.TryParse(result, out int numberOfFields) || numberOfFields <= 0)
                return;

            var newEntry = new PasswordEntry();

            for (int i = 0; i < numberOfFields; i++)
            {
                newEntry.Fields.Add(string.Empty);
            }

            await Navigation.PushAsync(new PasswordFieldsPage(newEntry, _viewModel));
        }
    }
}
