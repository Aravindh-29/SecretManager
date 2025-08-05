using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Test.Pages
{
    public class MenuPageViewModel : BindableObject
    {
        public ObservableCollection<string> Categories { get; set; } = new ObservableCollection<string>();

        public ICommand AddCategoryCommand { get; set; }
        public ICommand EditCategoryCommand { get; set; }
        public ICommand DeleteCategoryCommand { get; set; }
        public ICommand NavigateToCategoryCommand { get; set; }

        public MenuPageViewModel()
        {
            AddCategoryCommand = new Command(async () => await AddCategory());
            EditCategoryCommand = new Command<string>(async (item) => await EditCategory(item));
            DeleteCategoryCommand = new Command<string>(async (item) => await DeleteCategory(item));
            NavigateToCategoryCommand = new Command<string>((category) => NavigateToCategory(category));


        }

        private async Task AddCategory()
        {
            string result = await App.Current.MainPage.DisplayPromptAsync(
                "New Category",
                "Enter category name",
                "Save",
                "Cancel",
                placeholder: "e.g. Wipro");

            if (string.IsNullOrWhiteSpace(result))
                return;

            Categories.Add(result.Trim());
        }

        private async Task EditCategory(string oldName)
        {
            string result = await App.Current.MainPage.DisplayPromptAsync(
                "Edit Category",
                "Update category name",
                "Save",
                "Cancel",
                initialValue: oldName);

            if (string.IsNullOrWhiteSpace(result))
                return;

            int index = Categories.IndexOf(oldName);
            if (index >= 0)
                Categories[index] = result.Trim();
        }

        private async Task DeleteCategory(string item)
        {
            bool isConfirmed = await App.Current.MainPage.DisplayAlert(
                "Delete Confirmation",
                $"Are you sure you want to delete \"{item}\"?",
                "Yes",
                "Cancel");

            // Remove item only if user confirmed deletion
            if (isConfirmed && Categories.Contains(item))
            {
                Categories.Remove(item);
            }
        }
        private void NavigateToCategory(string category)
        {
            Application.Current.MainPage = new NavigationPage(new PasswordEntryPage(category));
        }



    }
}
