using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Test.Models;

namespace Test.Pages
{
    public class PasswordItem : INotifyPropertyChanged
    {
        private string title;
        public string Title
        {
            get => title;
            set { title = value; OnPropertyChanged(); }
        }

        private string username;
        public string Username
        {
            get => username;
            set { username = value; OnPropertyChanged(); }
        }

        private string password;
        public string Password
        {
            get => password;
            set { password = value; OnPropertyChanged(); }
        }

        // Store all fields entered by user dynamically
        public List<string> Fields { get; set; } = new();

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class PasswordEntryViewModel : INotifyPropertyChanged
    {
        public static Dictionary<string, ObservableCollection<PasswordItem>> CategoryPasswords = new();

        private string _categoryName;

        public ObservableCollection<PasswordItem> SavedPasswords { get; private set; }

        private string title;
        public string Title
        {
            get => title;
            set { title = value; OnPropertyChanged(); }
        }

        private string username;
        public string Username
        {
            get => username;
            set { username = value; OnPropertyChanged(); }
        }

        private string password;
        public string Password
        {
            get => password;
            set { password = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        private PasswordItem itemBeingEdited;

        public PasswordEntryViewModel(string categoryName)
        {
            _categoryName = categoryName;

            if (!CategoryPasswords.ContainsKey(_categoryName))
                CategoryPasswords[_categoryName] = new ObservableCollection<PasswordItem>();

            SavedPasswords = CategoryPasswords[_categoryName];

            SaveCommand = new Command(SavePassword);

            EditCommand = new Command<PasswordItem>(async (item) => await EditPassword(item));

            DeleteCommand = new Command<PasswordItem>(async (item) => await DeletePassword(item));
        }

        public void AddSavedEntry(PasswordItem item)
        {
            SavedPasswords.Add(item);
        }

        private void SavePassword()
        {
            if (itemBeingEdited != null)
            {
                itemBeingEdited.Title = Title;
                itemBeingEdited.Username = Username;
                itemBeingEdited.Password = Password;
                itemBeingEdited = null;
            }
            else if (!string.IsNullOrWhiteSpace(Title))
            {
                SavedPasswords.Add(new PasswordItem
                {
                    Title = Title,
                    Username = Username,
                    Password = Password
                });
            }

            Title = Username = Password = string.Empty;
        }

        private async Task EditPassword(PasswordItem item)
        {
            System.Diagnostics.Debug.WriteLine($"Edit command fired for: {item?.Title}");
            if (item == null)
                return;

            var entry = new PasswordEntry();

            if (item.Fields != null && item.Fields.Count > 0)
                entry.Fields.AddRange(item.Fields);
            else
            {
                entry.Fields.Add(item.Title ?? "");
                entry.Fields.Add(item.Username ?? "");
                entry.Fields.Add(item.Password ?? "");
            }

            var flyoutPage = Application.Current.MainPage as FlyoutPage;
            if (flyoutPage?.Detail is NavigationPage navPage)
            {
                await navPage.Navigation.PushAsync(
                    new PasswordFieldsPage(entry, this, isEditMode: true, originalItem: item));
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Navigation failed: Detail is not a NavigationPage");
            }
        }

        private async Task DeletePassword(PasswordItem item)
        {
            if (item == null)
                return;

            bool isConfirmed = await Application.Current.MainPage.DisplayAlert(
                "Delete Confirmation",
                $"Are you sure you want to delete \"{item.Title}\"?",
                "Delete",
                "Cancel");

            if (isConfirmed && SavedPasswords.Contains(item))
            {
                SavedPasswords.Remove(item);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
