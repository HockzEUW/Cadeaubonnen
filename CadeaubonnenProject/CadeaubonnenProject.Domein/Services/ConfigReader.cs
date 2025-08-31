using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CadeaubonnenProject.Domein.Services
{
    internal static class ConfigReader
    {
        public static SmtpSettings LoadSmtpSettings()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

            path = @"../../../appsettings.json";

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("appsettings.json niet gevonden op locatie: " + path);
            }

            string json = File.ReadAllText(path);

            using JsonDocument doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("SmtpSettings", out JsonElement smtpSettings))
            {
                throw new InvalidOperationException("SmtpSettings ontbreken in appsettings.json");
            }

            return JsonSerializer.Deserialize<SmtpSettings>(smtpSettings.GetRawText());
        }
    }
}