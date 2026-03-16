using System;
using System.IO;
using System.Text.Json;

namespace BarcodePrintingApp
{
    public class Config
    {
        public string ServerUrl { get; set; } = "https://bas.dwatson.online";
        public string SecretKey { get; set; } = "af6b9d94b8cf05eeac88e08a9cd34ef718378e36b12d332e8680a25f7232d307254787015fa4f39c";
        public string Branch { get; set; } = "";

        private static string ConfigPath = "appsettings.json";

        public static Config Load()
        {
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    var defaultConfig = new Config();
                    Save(defaultConfig);
                    return defaultConfig;
                }
                string json = File.ReadAllText(ConfigPath);
                return JsonSerializer.Deserialize<Config>(json) ?? new Config();
            }
            catch
            {
                return new Config();
            }
        }

        public static void Save(Config config)
        {
            try {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            } catch (Exception ex) {
                Console.WriteLine("Error saving config: " + ex.Message);
            }
        }
    }
}
