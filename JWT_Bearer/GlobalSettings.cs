namespace JWT_Bearer {
    public static class GlobalSettings {
        private static IConfigurationSection _appSettings;
        private static IConfigurationSection _connectionStrings;

        public static void Init(IConfiguration config) {
            _appSettings = config.GetSection("AppSettings");
            _connectionStrings = config.GetSection("ConnectionStrings");
        }
        #region(get app settings json value)

        #region(get string value)
        private static string GetString(string key, string defaultVal = "") {
            var value = _appSettings[key];          // Priority to AppSettings
            if (string.IsNullOrWhiteSpace(value))
                value = _connectionStrings[key];    // Priority to ConnectionStrings

            return string.IsNullOrWhiteSpace(value) ? defaultVal : value;
        }
        #endregion

        #region(get bool value)
        private static bool GetBool(string key, bool defaultVal = false) =>
            bool.TryParse(GetString(key), out var val) ? val : defaultVal;
        #endregion

        #region(get int value)
        private static int GetInt(string key, int defaultVal = 0) =>
            int.TryParse(GetString(key), out var val) ? val : defaultVal;
        #endregion

        #region(get list of string)
        private static List<string> GetStringList(string key, List<string> defaultVal = null) {
            var value = _appSettings[key];
            return !string.IsNullOrWhiteSpace(value)
                ? value.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList()
                : defaultVal ?? new List<string>();
        }
        #endregion

        #region(get list of int)
        private static List<int> GetIntList(string key, List<int> defaultVal = null) {
            var value = _appSettings[key];
            return !string.IsNullOrWhiteSpace(value)
                ? value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(x => int.TryParse(x.Trim(), out var i) ? i : (int?)null)
                       .Where(i => i.HasValue)
                       .Select(i => i.Value)
                       .ToList()
                : defaultVal ?? new List<int>();
        }
        #endregion

        #endregion

        // 🔓 Properties of AppSettings
        public static bool AuthorizationEnabled => GetBool("AuthorizationEnabled");
        public static string AuthorizationBearer => GetString("AuthorizationBearer");
        public static string ValidToken => GetString("ValidToken");
        public static int OWCSMSCommunicationVNforOLY => GetInt("OWCSMSCommunicationVNforOLY");
        public static List<string> LeadApiClientCode => GetStringList("LeadApiClientCode");

    }
}
