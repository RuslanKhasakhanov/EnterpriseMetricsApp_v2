using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace EnterpriseMetricsApp;

public partial class MainWindow : Window
{
    private AppSettings _settings;
    private bool _isApplyingSettings;
    private int _selectedOperationIndex = 0;

    public MainWindow()
    {
        InitializeComponent();
        _settings = AppSettings.Load();
        ApplySettingsToWindow(_settings);
        HookAutoCalculate();
    }

    private void HookAutoCalculate()
    {
        CompanyNameInput.TextChanged += (_, _) => OnInputChanged();
        EmployeesCountInput.TextChanged += (_, _) => OnInputChanged();
        AnnualProfitInput.TextChanged += (_, _) => OnInputChanged();
    }

    private void OnInputChanged()
    {
        if (_isApplyingSettings)
            return;

        ExecuteCalculation(showErrors: false);
    }

    private void ApplySettingsToWindow(AppSettings settings)
    {
        _isApplyingSettings = true;
        try
        {
            SetOperationIndex(settings.DefaultOperationIndex);
            ToolBarPanel.IsVisible = settings.ShowToolbarOnStart;
            UpdateToolbarLabels();
        }
        finally
        {
            _isApplyingSettings = false;
        }
    }

    private void SetOperationIndex(int index)
    {
        _selectedOperationIndex = Math.Clamp(index, 0, 2);

        OperationLabel.Text = _selectedOperationIndex switch
        {
            0 => "Операция: Годовая прибыль на одного работника",
            1 => "Операция: Среднемесячная прибыль предприятия",
            _ => "Операция: Масштаб предприятия по числу сотрудников"
        };
    }

    private void OperationMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        if (sender == MenuOpProfitPerEmployee)
            SetOperationIndex(0);
        else if (sender == MenuOpMonthlyProfit)
            SetOperationIndex(1);
        else if (sender == MenuOpScale)
            SetOperationIndex(2);

        ExecuteCalculation(showErrors: false);
    }

    private void CalculateAction_Click(object? sender, RoutedEventArgs e) =>
        ExecuteCalculation(showErrors: true);

    private void ClearAction_Click(object? sender, RoutedEventArgs e) => ClearFields();

    private void ExitAction_Click(object? sender, RoutedEventArgs e) => Close();

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        bool nextVisible = !ToolBarPanel.IsVisible;
        ToolBarPanel.IsVisible = nextVisible;
        UpdateToolbarLabels();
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
            ExecuteCalculation(showErrors: false);
        }
    }

    private void AboutAction_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text =
            "Вариант 21: Показатели работы предприятия.\n" +
            "Операции: прибыль на работника, среднемесячная прибыль, масштаб предприятия.";
    }

    private void UpdateToolbarLabels()
    {
        bool isVisible = ToolBarPanel.IsVisible;
        MenuToggleToolbarItem.Header = isVisible
            ? "Скрыть панель инструментов"
            : "Показать панель инструментов";
        ToolHideBarButton.Content = isVisible ? "Скрыть панель" : "Показать панель";
    }

    private void ExecuteCalculation(bool showErrors)
    {
        string companyName = CompanyNameInput.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(companyName))
        {
            if (showErrors)
                SetError("Введите название предприятия.");
            return;
        }

        if (!int.TryParse(EmployeesCountInput.Text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int employees)
            || employees <= 0)
        {
            if (showErrors)
                SetError("Количество работников должно быть целым числом больше 0.");
            return;
        }

        string profitRaw = (AnnualProfitInput.Text ?? string.Empty).Trim().Replace(',', '.');
        if (!double.TryParse(profitRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double annualProfitK)
            || !double.IsFinite(annualProfitK))
        {
            if (showErrors)
                SetError("Годовая прибыль должна быть корректным числом (в тыс. руб.).");
            return;
        }

        string resultLine = _selectedOperationIndex switch
        {
            0 => $"Годовая прибыль на 1 работника: {annualProfitK / employees:N2} тыс. руб.",
            1 => $"Среднемесячная прибыль: {annualProfitK / 12.0:N2} тыс. руб.",
            2 => $"Масштаб предприятия: {GetEnterpriseScale(employees)} ({employees} чел.)",
            _ => string.Empty
        };

        if (string.IsNullOrEmpty(resultLine))
        {
            if (showErrors)
                SetError("Выберите операцию.");
            return;
        }

        ResultText.Text = $"Предприятие: {companyName}\n{resultLine}";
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
        _isApplyingSettings = true;
        try
        {
            CompanyNameInput.Text = string.Empty;
            EmployeesCountInput.Text = string.Empty;
            AnnualProfitInput.Text = string.Empty;
        }
        finally
        {
            _isApplyingSettings = false;
        }

        ApplySettingsToWindow(_settings);
        ResultText.Text = "Ожидание расчёта...";
    }

    private void SetError(string message)
    {
        ResultText.Text = $"Ошибка: {message}";
    }
}