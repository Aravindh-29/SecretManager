using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Test.Models;

namespace Test.Pages
{
    public partial class PasswordFieldsPage : ContentPage
    {
        private PasswordEntry _entry;
        private PasswordEntryViewModel _parentViewModel;
        private List<Entry> _fieldEntries = new();
        private bool _isEditMode;
        private PasswordItem _originalItem;

        public PasswordFieldsPage(PasswordEntry entry, PasswordEntryViewModel parentViewModel, bool isEditMode = false, PasswordItem originalItem = null)
        {
            InitializeComponent();

            _entry = entry;
            _parentViewModel = parentViewModel;
            _isEditMode = isEditMode;
            _originalItem = originalItem;

            for (int i = 0; i < _entry.Fields.Count; i++)
            {
                var entryField = new Entry
                {
                    Placeholder = $"Field {i + 1}",
                    Text = _entry.Fields[i]
                };
                _fieldEntries.Add(entryField);
                FieldsStack.Children.Insert(i, entryField);
            }
        }

        private async void Save_Clicked(object sender, System.EventArgs e)
        {
            for (int i = 0; i < _fieldEntries.Count; i++)
            {
                _entry.Fields[i] = _fieldEntries[i].Text;
            }

            if (_isEditMode && _originalItem != null)
            {
                _originalItem.Title = _entry.Fields.Count > 0 ? _entry.Fields[0] : "";
                _originalItem.Username = _entry.Fields.Count > 1 ? _entry.Fields[1] : "";
                _originalItem.Password = _entry.Fields.Count > 2 ? _entry.Fields[2] : "";
                _originalItem.Fields = new List<string>(_entry.Fields);
            }
            else
            {
                var newItem = new PasswordItem
                {
                    Title = _entry.Fields.Count > 0 ? _entry.Fields[0] : "",
                    Username = _entry.Fields.Count > 1 ? _entry.Fields[1] : "",
                    Password = _entry.Fields.Count > 2 ? _entry.Fields[2] : "",
                    Fields = new List<string>(_entry.Fields)
                };
                _parentViewModel.AddSavedEntry(newItem);
            }
            await Navigation.PopAsync();
        }

        private async void Cancel_Clicked(object sender, System.EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
