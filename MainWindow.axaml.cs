using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace EnterpriseMetricsApp;

public partial class MainWindow : Window
{
    private AppSettings _settings;

    public MainWindow()
    {
        InitializeComponent();
        _settings = AppSettings.Load();
        ApplySettingsToWindow(_settings);
        StatusText.Text = "Этап 6: иконка приложения и оформление";
    }

    private void ApplySettingsToWindow(AppSettings settings)
    {
        ProfitPerEmployeeRadio.IsChecked = settings.DefaultOperationIndex == 0;
        MonthlyProfitRadio.IsChecked = settings.DefaultOperationIndex == 1;
        EnterpriseScaleRadio.IsChecked = settings.DefaultOperationIndex == 2;

        ShowInRublesCheckBox.IsChecked = settings.DefaultShowInRubles;
        ToolBarPanel.IsVisible = settings.ShowToolbarOnStart;
        UpdateToolbarLabels();
    }

    private void CalculateAction_Click(object? sender, RoutedEventArgs e) => ExecuteCalculation();

    private void ClearAction_Click(object? sender, RoutedEventArgs e) => ClearFields();

    private void ExitAction_Click(object? sender, RoutedEventArgs e) => Close();

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        bool nextVisible = !ToolBarPanel.IsVisible;
        ToolBarPanel.IsVisible = nextVisible;
        UpdateToolbarLabels();
        StatusText.Text = nextVisible ? "Панель инструментов отображается." : "Панель инструментов скрыта.";
    }

    private async void SettingsAction_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new SettingsWindow(_settings);
        bool? saved = await dialog.ShowDialog<bool?>(this);

        if (saved == true)
        {
            _settings = dialog.ResultSettings;
            _settings.Save();
            ApplySettingsToWindow(_settings);
            ResultText.Text = $"Настройки сохранены в файл: {AppSettings.GetSettingsFilePath()}";
            StatusText.Text = "Настройки применены и сохранены.";
        }
        else
        {
            StatusText.Text = "Изменение настроек отменено.";
        }
    }

    private void AboutAction_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text =
            "Вариант 21: Показатели работы предприятия.\n" +
            "Операции: прибыль на работника, среднемесячная прибыль, масштаб предприятия; перевод в рубли.";
        StatusText.Text = "Открыта справка о программе.";
    }

    private void UpdateToolbarLabels()
    {
        bool isVisible = ToolBarPanel.IsVisible;
        MenuToggleToolbarItem.Header = isVisible
            ? "Скрыть панель инструментов"
            : "Показать панель инструментов";
        ToolHideBarButton.Content = isVisible ? "Скрыть панель" : "Показать панель";
    }

    private void ExecuteCalculation()
    {
        string companyName = CompanyNameInput.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(companyName))
        {
            SetError("Введите название предприятия.");
            return;
        }

        if (!int.TryParse(EmployeesCountInput.Text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int employees)
            || employees <= 0)
        {
            SetError("Количество работников должно быть целым числом больше 0.");
            return;
        }

        string profitRaw = (AnnualProfitInput.Text ?? string.Empty).Trim().Replace(',', '.');
        if (!double.TryParse(profitRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double annualProfitK)
            || !double.IsFinite(annualProfitK))
        {
            SetError("Годовая прибыль должна быть корректным числом (в тыс. руб.).");
            return;
        }

        bool inRubles = ShowInRublesCheckBox.IsChecked == true;
        double multiplier = inRubles ? 1000.0 : 1.0;
        string unit = inRubles ? "руб." : "тыс. руб.";
        double profit = annualProfitK * multiplier;

        string resultLine;
        if (ProfitPerEmployeeRadio.IsChecked == true)
        {
            double perEmployee = profit / employees;
            resultLine = $"Годовая прибыль на 1 работника: {perEmployee:N2} {unit}";
        }
        else if (MonthlyProfitRadio.IsChecked == true)
        {
            double monthly = profit / 12.0;
            resultLine = $"Среднемесячная прибыль: {monthly:N2} {unit}";
        }
        else if (EnterpriseScaleRadio.IsChecked == true)
        {
            string scale = GetEnterpriseScale(employees);
            resultLine = $"Масштаб предприятия: {scale} ({employees} чел.)";
        }
        else
        {
            SetError("Выберите операцию.");
            return;
        }

        ResultText.Text = $"Предприятие: {companyName}\n{resultLine}";
        StatusText.Text = "Расчёт выполнен успешно.";
    }

    private static string GetEnterpriseScale(int employeesCount)
    {
        if (employeesCount <= 15)
            return "Микропредприятие (до 15 работников включительно)";
        if (employeesCount <= 100)
            return "Малое предприятие (от 16 до 100 работников)";
        if (employeesCount <= 250)
            return "Среднее предприятие (от 101 до 250 работников)";

        return "Крупное предприятие (более 250 работников)";
    }

    private void ClearFields()
    {
        CompanyNameInput.Text = string.Empty;
        EmployeesCountInput.Text = string.Empty;
        AnnualProfitInput.Text = string.Empty;

        ApplySettingsToWindow(_settings);
        ResultText.Text = "Ожидание расчёта...";
        StatusText.Text = "Поля очищены.";
    }

    private void SetError(string message)
    {
        ResultText.Text = "Ожидание расчёта...";
        StatusText.Text = $"Ошибка: {message}";
    }
}