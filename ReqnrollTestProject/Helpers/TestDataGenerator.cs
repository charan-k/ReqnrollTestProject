namespace EAAppReqnroll.UI.Helpers
{
    public static class TestDataGenerator
    {
        // Keep it short to avoid app username length limits
        public static string UniqueUsername(string prefix = "user")
            => $"{prefix}{DateTime.UtcNow:MMddHHmmss}{Guid.NewGuid():N}".Substring(0, 18);

        public static string UniqueEmail(string prefix = "user")
            => $"{prefix}_{Guid.NewGuid():N}@test.com";
    }
}