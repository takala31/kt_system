using kt_system.Helpers;
using System.Data;

namespace kt_system.Helpers
{
    public static class SettingsService
    {
        private static Dictionary<string, string> _settings = new();

        public static void Load()
        {
            _settings.Clear();
            DataTable dt = DaoHelper.GetDataTable("SELECT SettingName, SettingValue FROM SystemSettings");
            foreach (DataRow row in dt.Rows)
            {
                _settings[row["SettingName"].ToString()] = row["SettingValue"].ToString();
            }
        }

        public static string Get(string name, string defaultValue = "")
        {
            if (_settings.ContainsKey(name))
                return _settings[name];

            return defaultValue;
        }

        public static bool GetBool(string name, bool defaultValue = false)
        {
            if (!_settings.ContainsKey(name)) return defaultValue; else return _settings[name].Equals("True", StringComparison.OrdinalIgnoreCase);
        }

        public static void SaveSetting(string settingName, string settingValue)
        {
            string sql = $@"
                        IF EXISTS (SELECT 1 FROM SystemSettings WHERE SettingName = '{settingName}')
                            UPDATE SystemSettings SET SettingValue = '{settingValue}' WHERE SettingName = '{settingName}'
                        ELSE
                            INSERT INTO SystemSettings (SettingName,SettingValue) VALUES('{settingName}','{settingValue}')";

            DaoHelper.DExecute(sql);

            SettingsService.Load();
        }

        internal static void SaveSetting(string v1, int v2)
        {
            throw new NotImplementedException();
        }
    }
}



