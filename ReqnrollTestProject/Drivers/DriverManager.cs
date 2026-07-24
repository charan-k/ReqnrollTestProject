using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace EAAppReqnroll.UI.Driver
{
    public sealed class DriverManager
    {
        private static readonly Lazy<DriverManager> _instance
            = new Lazy<DriverManager>(
                () => new DriverManager());

        private readonly object _lock = new object();

        // ── WebDriver ────────────────────────────────
        private IWebDriver? _driver;

        // ── Private Constructor ──────────────────────
        private DriverManager() { }

        public static DriverManager Instance
            => _instance.Value;

        public IWebDriver GetDriver()
        {
            // lock protects this block —
            // only one thread enters at a time
            lock (_lock)
            {
                if (_driver == null)
                    _driver = CreateChromeDriver();

                return _driver;
            }
        }

        public void QuitDriver()
        {
            lock (_lock)
            {
                if (_driver != null)
                {
                    _driver.Quit();
                    _driver.Dispose();
                    _driver = null;
                }
            }
        }

        public static void ResetDriver()
        {
            if (_instance.IsValueCreated)
                _instance.Value.QuitDriver();
        }

        // ── CreateChromeDriver ───────────────────────
        private IWebDriver CreateChromeDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");

            // Uncomment for headless CI/CD runs
            // options.AddArgument("--headless");
            // options.AddArgument("--no-sandbox");
            // options.AddArgument("--disable-dev-shm-usage");
            // options.AddArgument("--window-size=1920,1080");

            var driver = new ChromeDriver(options);

            driver.Manage().Timeouts().ImplicitWait
                = TimeSpan.FromSeconds(10);

            driver.Manage().Timeouts().PageLoad
                = TimeSpan.FromSeconds(30);

            return driver;
        }
    }
}
