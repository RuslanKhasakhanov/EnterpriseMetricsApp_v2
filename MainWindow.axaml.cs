using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace EnterpriseMetricsApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        StatusText.Text = "Этап 4: меню и панель инструментов";
    }

    private void CalculateAction_Click(object? sender, RoutedEventArgs e) => ExecuteCalculation();

    private void ClearAction_Click(object? sender, RoutedEventArgs e) => ClearFields();

    private void ExitAction_Click(object? sender, RoutedEventArgs e) => Close();

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        bool nextVisible = !ToolBarPanel.IsVisible;
        ToolBarPanel.IsVisible = nextVisible;
        MenuToggleToolbarItem.Header = nextVisible ? "Скрыть панель инструментов" : "Показать панель инструментов";
        ToolHideBarButton.Content = nextVisible ? "Скрыть панель" : "Показать панель";
        StatusText.Text = nextVisible ? "Панель инструментов отображается." : "Панель инструментов скрыта.";
    }

    private void SettingsAction_Click(object? sender, RoutedEventArgs e)
    {
        StatusText.Text = "Параметры окна будут добавлены на этапе 5.";
    }

    private void AboutAction_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text = "Показатели работы предприятия (Вариант 21)\nAvalonia UI, .NET 10.0.";
        StatusText.Text = "Открыта справка о программе.";
    }

    private void ExecuteCalculation()
    {
        string companyName = CompanyNameInput.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(companyName))
        {
            SetError("Введите название предприятия.");
            return;
        }

        if (!int.TryParse(EmployeesCountInput.Text?.Trim(), out int employees) || employees <= 0)
        {
            SetError("Количество работников должно быть целым числом больше 0.");
            return;
        }

        string profitRaw = (AnnualProfitInput.Text ?? string.Empty).Trim().Replace(',', '.');
        if (!double.TryParse(profitRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double annualProfitK)
            || double.IsNaN(annualProfitK)
            || double.IsInfinity(annualProfitK))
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
        else
        {
            string scale = employees switch
            {
                < 100 => "малое предприятие",
                <= 250 => "среднее предприятие",
                _ => "крупное предприятие"
            };
            resultLine = $"Масштаб предприятия: {scale} ({employees} чел.)";
        }

        ResultText.Text = $"Предприятие: {companyName}\n{resultLine}";
        StatusText.Text = "Расчёт выполнен успешно.";
    }

    private void ClearFields()
    {
        CompanyNameInput.Text = string.Empty;
        EmployeesCountInput.Text = string.Empty;
        AnnualProfitInput.Text = string.Empty;
        ProfitPerEmployeeRadio.IsChecked = true;
        ShowInRublesCheckBox.IsChecked = false;
        ResultText.Text = "Ожидание расчёта...";
        StatusText.Text = "Поля очищены.";
    }

    private void SetError(string message)
    {
        ResultText.Text = "Ожидание расчёта...";
        StatusText.Text = $"Ошибка: {message}";
    }
}