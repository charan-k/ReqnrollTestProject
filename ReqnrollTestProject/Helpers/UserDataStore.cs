using System.Collections.Generic;

namespace EAAppReqnroll.UI.Helpers
{
    public static class UserDataStore
    {
        // HashSet
        private static readonly HashSet<string> _usernames = new();

        // List 
        private static readonly List<string> _usernameList = new();

        private static string N(string s) => (s ?? "").Trim().ToLowerInvariant();

        public static bool TryAddUsername(string username)
        {
            username = N(username);

            if (_usernames.Contains(username))
                return false;

            _usernames.Add(username);
            _usernameList.Add(username);
            return true;
        }

        // LINQ search (returns the stored username or null)
        public static string? FindUsername(string username)
        {
            username = N(username);
            return _usernameList.FirstOrDefault(u => u == username);
        }

        // LINQ existence check
        public static bool UsernameExists(string username)
        {
            username = N(username);
            return _usernameList.Any(u => u == username);
        }

        public static void Clear()
        {
            _usernames.Clear();
            _usernameList.Clear();
        }
    }
}