using System;
using System.IO;
using VisionViewers.Enum;
using VisionViewers.SqlLite;

namespace VisionViewers.Services
{
    internal sealed class AppSettingsService
    {
        public string SolutionPath { get; private set; }
        public bool IsHiddenRightPanel { get; private set; }
        public bool IsHiddenFooter { get; private set; }
        public LanguageType Language { get; private set; }
        public int TriggerReadIntervalMs { get; private set; }
        public int ConnectReadIntervalMs { get; private set; }
        public decimal PlcResultMultiplier { get; private set; }
        public string LicenseKey { get; private set; }

        public static AppSettingsService Read()
        {
            var row = SqlLiteConnect.Query("SELECT * FROM AppSettings WHERE Id = 1;").Rows[0];
            var language = (LanguageType)Convert.ToInt32(row["Language"]);
            return new AppSettingsService
            {
                SolutionPath = Convert.ToString(row["SolutionPath"]),
                IsHiddenRightPanel = Convert.ToBoolean(row["IsHiddenRightPanel"]),
                IsHiddenFooter = Convert.ToBoolean(row["IsHiddenFooter"]),
                Language = System.Enum.IsDefined(typeof(LanguageType), language) ? language : LanguageType.English,
                TriggerReadIntervalMs = Convert.ToInt32(row["TriggerReadIntervalMs"]),
                ConnectReadIntervalMs = Convert.ToInt32(row["ConnectReadIntervalMs"]),
                PlcResultMultiplier = Convert.ToDecimal(row["PlcResultMultiplier"], System.Globalization.CultureInfo.InvariantCulture),
                LicenseKey = Convert.ToString(row["LicenseKey"])
            };
        }

        public static string ValidateSolutionPath(string path)
        {
            var fullPath = Path.GetFullPath(path);
            if (!string.Equals(Path.GetExtension(fullPath), ".solw", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Chỉ chấp nhận file .solw.");
            using (var file = File.OpenRead(fullPath))
                if (file.ReadByte() == -1) throw new IOException("File Solution trống.");
            return fullPath;
        }

        public static void SaveSolutionPath(string path) => Save("SolutionPath", ValidateSolutionPath(path));
        public static void SaveRightPanel(bool hidden) => Save("IsHiddenRightPanel", hidden ? 1 : 0);
        public static void SaveFooter(bool hidden) => Save("IsHiddenFooter", hidden ? 1 : 0);
        public static void SaveTriggerReadInterval(int milliseconds) => SaveInterval("TriggerReadIntervalMs", milliseconds);
        public static void SaveConnectReadInterval(int milliseconds) => SaveInterval("ConnectReadIntervalMs", milliseconds);

        public static void SavePlcResultMultiplier(decimal value) => Save("PlcResultMultiplier", value);
        internal static void SaveLicenseKey(string key) => Save("LicenseKey", key);

        private static void SaveInterval(string column, int milliseconds)
        {
            if (milliseconds < 50 || milliseconds > 600000)
                throw new ArgumentOutOfRangeException(nameof(milliseconds), "Interval must be between 50 and 600000 ms.");
            Save(column, milliseconds);
        }

        public static void SaveLanguage(LanguageType language)
        {
            if (!System.Enum.IsDefined(typeof(LanguageType), language))
                throw new ArgumentOutOfRangeException(nameof(language));
            Save("Language", (int)language);
        }

        private static void Save(string column, object value) => SqlLiteConnect.Execute(
            "UPDATE AppSettings SET " + column + " = @value WHERE Id = 1;", SqlLiteConnect.Parameter("@value", value));
    }
}
