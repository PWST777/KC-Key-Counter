using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static KC_Setup.Classes.Theme.ColorScheme;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.Design.AxImporter;


namespace KC_Setup.Classes
{
    public static class SaveManage {

        public static string save_settingsDir = Path.Combine(AppContext.BaseDirectory, "data", "Database");
        public static string save_settingsPath = Path.Combine(save_settingsDir, "settings.kc");
        public static Settings settings = new Settings();

        public static void Initial() {
            if (!File.Exists(save_settingsPath))
                SaveSettings();

            LoadSettings();
        }

        public static void SaveSettings() {
            if (!Directory.Exists(save_settingsDir))
                Directory.CreateDirectory(save_settingsDir);

            settings.SaveToFile();
        }

        public static void LoadSettings() {
            using (Stream stream = new FileStream(save_settingsPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite)) {
                if (File.Exists(save_settingsPath) && stream.Length > 0) {
                    // read the entire file using a `StreamReader`
                    string fileContents;
                    using (StreamReader reader = new StreamReader(stream)) {
                        fileContents = reader.ReadToEnd();
                    }
                    // deserialize the contents of the file
                    JsonSerializerOptions sOptions = new JsonSerializerOptions();
                    sOptions.IncludeFields = true;

                    settings = JsonSerializer.Deserialize<Settings>(fileContents, sOptions);
                }
            }

            PushSettingData();
        }

        public static void PushSettingData() {
            int selectedPreset = settings.selectedSkinIndex;
            Theme.ColorScheme.DisplayedModes selectedMode = (Theme.ColorScheme.DisplayedModes)settings.themeMode;

            Theme.ChangeThemeMode(selectedMode);

            Theme.currentSelectedPreset = selectedPreset;
            Theme.ChangeThemeIndex(selectedPreset);

            Theme.selectedCustom = settings.currentCustomPreset;
            // Add the system for all the custom presets loaded in the list

            Theme.currentBkgMode = (Theme.BackgroundTypes)settings.backgroundMode;
            Theme.UpdateAllBackgrounds();

            Theme.HighContrast = settings.highContrast;

            Theme.UIScaleOption = settings.selectedUIScaleIndex;
            Theme.InvalidateGraphic(Theme.ExtraInvalidationActions.ScaleUI);
        }

    }

    public class Settings {
        [JsonPropertyName("skinIndex")] public int selectedSkinIndex { get; set; }
        [JsonPropertyName("theme")] public int themeMode { get; set; }
        [JsonPropertyName("currentCustomColorPreset")] public ColorSchemePreset currentCustomPreset { get; set; } =
            Theme.Define_ColorSchemePreset("Custom Preset", 20, 5, 14,   255, 100, 180,   255, 210, 230,   104, 31, 64);
        [JsonPropertyName("allCustomColorPresets")] public List<ColorSchemePreset> definedCustomSystems { get; set; }
        [JsonPropertyName("uiScaleOption")] public int selectedUIScaleIndex { get; set; } = 1;
        [JsonPropertyName("background")] public int backgroundMode { get; set; } = 0;
        [JsonPropertyName("highContrast")] public bool highContrast { get; set; } = false;

        public void SaveToFile() {
            // This gotta be redifined everytime we serialized cuz idk we can't be civilized people ;-;
            JsonSerializerOptions sOptions = new JsonSerializerOptions();
            sOptions.WriteIndented = true;

            string serializedData = JsonSerializer.Serialize(SaveManage.settings, sOptions);
            File.WriteAllText(SaveManage.save_settingsPath, serializedData);
        }
    }
}
