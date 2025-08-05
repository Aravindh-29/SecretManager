using System.Collections.Generic;
using Test.Models;

namespace Test.Services
{
    public static class PasswordStore
    {
        public static Dictionary<string, List<PasswordEntry>> CategoryEntries = new();
    }
}
