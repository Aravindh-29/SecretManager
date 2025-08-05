using System;
using System.Collections.Generic;
namespace Test.Models
{
    public class PasswordEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public List<string> Fields { get; set; } = new();
        public bool IsEditing { get; set; } = true;
    }
}
