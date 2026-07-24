using Reqnroll;
using EAAppReqnroll.UI.Driver;
using EAAppReqnroll.UI.Helpers;

namespace EAAppReqnroll.UI.Hooks
{
    [Binding]
    public class Hooks
    {
        // ── Before each Scenario ─────────────────────
        [BeforeScenario]
        public void BeforeScenario()
        {
            // Singleton creates browser once per scenario
            DriverManager.Instance.GetDriver();
        }

        // ── After each Scenario ──────────────────────
        [AfterScenario]
        public void AfterScenario()
        {
            // Reset Singleton so next scenario
            // gets a fresh browser
            DriverManager.ResetDriver();
        }

        // ── Before entire Test Run ───────────────────
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            UserDataStore.Clear();
        }

        // ── After entire Test Run ────────────────────
        [AfterTestRun]
        public static void AfterTestRun()
        {
            DriverManager.ResetDriver();
            UserDataStore.Clear();
        }
    }
}
