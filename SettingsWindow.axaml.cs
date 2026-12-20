using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace EnterpriseMetricsApp;

public sealed class AppSettings
{
    public int DefaultOperationIndex { get; set; } = 0;
    public bool DefaultShowInRubles { get; set; } = false;
    public bool ShowToolbarOnStart { get; set; } = true;

    public static string GetSettingsFilePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "settings.txt");
    }

    public static AppSettings Load()
    {
        var settings = new AppSettings();
        string path = GetSettingsFilePath();

        if (!File.Exists(path))
            return settings;

        try
        {
            foreach (string rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                int sepIndex = line.IndexOf('=');
                if (sepIndex <= 0)
                    continue;

                string key = line[..sepIndex].Trim();
                string value = line[(sepIndex + 1)..].Trim();

                switch (key)
                {
                    case "DefaultOperationIndex":
                        if (int.TryParse(value, out int opIndex) && opIndex >= 0 && opIndex <= 2)
                            settings.DefaultOperationIndex = opIndex;
                        break;

                    case "DefaultShowInRubles":
                        if (bool.TryParse(value, out bool rubles))
                            settings.DefaultShowInRubles = rubles;
                        break;

                    case "ShowToolbarOnStart":
                        if (bool.TryParse(value, out bool toolbar))
                            settings.ShowToolbarOnStart = toolbar;
                        break;
                }
            }
        }
        catch (IOException)
        {
            // При ошибке чтения файла используем значения по умолчанию
        }
        catch (UnauthorizedAccessException)
        {
            // При отсутствии прав доступа используем значения по умолчанию
        }

        return settings;
    }

    public void Save()
    {
        string path = GetSettingsFilePath();
        string[] lines =
        [
            $"DefaultOperationIndex={DefaultOperationIndex}",
            $"DefaultShowInRubles={DefaultShowInRubles}",
            $"ShowToolbarOnStart={ShowToolbarOnStart}"
        ];

        File.WriteAllLines(path, lines);
    }
}

public partial class SettingsWindow : Window
{
    public AppSettings ResultSettings { get; private set; }

    public SettingsWindow() : this(new AppSettings())
    {
    }

    public SettingsWindow(AppSettings currentSettings)
    {
        InitializeComponent();

        ResultSettings = new AppSettings
        {
            DefaultOperationIndex = currentSettings.DefaultOperationIndex,
            DefaultShowInRubles = currentSettings.DefaultShowInRubles,
            ShowToolbarOnStart = currentSettings.ShowToolbarOnStart
        };

        DefaultOperationComboBox.SelectedIndex = Math.Clamp(ResultSettings.DefaultOperationIndex, 0, 2);
        DefaultRublesRadio.IsChecked = ResultSettings.DefaultShowInRubles;
        DefaultThousandsRadio.IsChecked = !ResultSettings.DefaultShowInRubles;
        ShowToolbarOnStartRadio.IsChecked = ResultSettings.ShowToolbarOnStart;
        HideToolbarOnStartRadio.IsChecked = !ResultSettings.ShowToolbarOnStart;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        ResultSettings = new AppSettings
        {
            DefaultOperationIndex = Math.Clamp(DefaultOperationComboBox.SelectedIndex, 0, 2),
            DefaultShowInRubles = DefaultRublesRadio.IsChecked == true,
            ShowToolbarOnStart = ShowToolbarOnStartRadio.IsChecked == true
        };

        Close(true);
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}