using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using OpenCodeDemo.Steps.Models;
using WpfTextBox = System.Windows.Controls.TextBox;
using WpfButton = System.Windows.Controls.Button;
using WpfCheckBox = System.Windows.Controls.CheckBox;
using WpfStackPanel = System.Windows.Controls.StackPanel;
using WpfGrid = System.Windows.Controls.Grid;
using WpfTextBlock = System.Windows.Controls.TextBlock;
using WpfBinding = System.Windows.Data.Binding;
using Xceed.Wpf.Toolkit;

namespace OpenCodeDemo.Views;

public class DynamicPropertyPanel : ItemsControl
{
    public static readonly DependencyProperty ConfigProperty =
        DependencyProperty.Register(nameof(Config), typeof(object), typeof(DynamicPropertyPanel),
            new PropertyMetadata(null, OnConfigChanged));

    public object Config
    {
        get => GetValue(ConfigProperty);
        set => SetValue(ConfigProperty, value);
    }

    private static void OnConfigChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DynamicPropertyPanel panel)
        {
            panel.BuildPropertyEditors();
        }
    }

    private void BuildPropertyEditors()
    {
        Items.Clear();

        if (Config == null) return;

        var type = Config.GetType();
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.Name != "StepType" && p.Name != "GetStepOptionsCallback" && p.CanRead && p.CanWrite);

        foreach (var prop in properties)
        {
            var editor = CreatePropertyEditor(prop);
            if (editor != null)
            {
                Items.Add(editor);
            }
        }
    }

    private FrameworkElement? CreatePropertyEditor(PropertyInfo prop)
    {
        var displayName = GetDisplayName(prop);
        var browseAttr = prop.GetCustomAttribute<BrowsePathAttribute>();
        var stepOptionsAttr = prop.GetCustomAttribute<StepOptionsAttribute>();

        var panel = new WpfStackPanel { Margin = new Thickness(0, 0, 0, 10) };

        panel.Children.Add(new WpfTextBlock { Text = displayName, Margin = new Thickness(0, 0, 0, 5) });

        if (prop.PropertyType == typeof(string))
        {
            var configBase = Config as StepConfigBase;
            var staticOptions = stepOptionsAttr?.Options ?? new List<string>();
            var dynamicOptions = configBase?.GetStepOptionsCallback?.Invoke(prop.Name) ?? new List<string>();
            var allOptions = staticOptions.Count > 0 ? staticOptions : (dynamicOptions.Count > 0 ? dynamicOptions : null);

            if (allOptions != null && allOptions.Count > 0)
            {
                var comboBox = new System.Windows.Controls.ComboBox { MinHeight = 24 };
                foreach (var option in allOptions)
                {
                    comboBox.Items.Add(option);
                }
                comboBox.SetBinding(System.Windows.Controls.ComboBox.SelectedItemProperty, CreateBinding(prop));
                panel.Children.Add(comboBox);
            }
            else if (browseAttr != null)
            {
                var grid = new WpfGrid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var textBox = new WpfTextBox();
                textBox.SetBinding(System.Windows.Controls.TextBox.TextProperty, CreateBinding(prop));
                WpfGrid.SetColumn(textBox, 0);
                grid.Children.Add(textBox);

                var button = new WpfButton { Content = "浏览...", Width = 60, Margin = new Thickness(5, 0, 0, 0) };
                button.Click += (s, e) => OnBrowseClick(browseAttr.PathType);
                WpfGrid.SetColumn(button, 1);
                grid.Children.Add(button);

                panel.Children.Add(grid);
            }
            else
            {
                var textBox = new WpfTextBox { MinHeight = IsMultilineString(prop) ? 80 : 24 };
                textBox.SetBinding(System.Windows.Controls.TextBox.TextProperty, CreateBinding(prop));
                if (IsMultilineString(prop))
                {
                    textBox.TextWrapping = TextWrapping.Wrap;
                    textBox.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
                }
                panel.Children.Add(textBox);
            }
        }
        else if (prop.PropertyType == typeof(int))
        {
            var numericUpDown = new IntegerUpDown
            {
                Minimum = 0,
                Maximum = 999999,
                ShowButtonSpinner = false
            };
            numericUpDown.SetBinding(IntegerUpDown.ValueProperty, CreateNumericBinding(prop, 0));
            panel.Children.Add(numericUpDown);
        }
        else if (prop.PropertyType == typeof(double))
        {
            var numericUpDown = new DoubleUpDown
            {
                Minimum = 0,
                ShowButtonSpinner = false
            };
            numericUpDown.SetBinding(DoubleUpDown.ValueProperty, CreateNumericBinding(prop, 0.0));
            panel.Children.Add(numericUpDown);
        }
        else if (prop.PropertyType == typeof(bool))
        {
            var checkBox = new WpfCheckBox { Content = displayName };
            checkBox.SetBinding(System.Windows.Controls.CheckBox.IsCheckedProperty, CreateBoolBinding(prop));
            panel.Children.Clear();
            panel.Children.Add(checkBox);
        }
        else
        {
            var textBox = new WpfTextBox();
            textBox.SetBinding(System.Windows.Controls.TextBox.TextProperty, CreateBinding(prop));
            panel.Children.Add(textBox);
        }

        return panel;
    }

    private WpfBinding CreateBinding(PropertyInfo prop)
    {
        var binding = new WpfBinding(prop.Name)
        {
            Source = Config,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        };
        return binding;
    }

    private WpfBinding CreateNumericBinding(PropertyInfo prop, object defaultValue)
    {
        var binding = new WpfBinding(prop.Name)
        {
            Source = Config,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            TargetNullValue = defaultValue
        };
        return binding;
    }

    private WpfBinding CreateBoolBinding(PropertyInfo prop)
    {
        var binding = new WpfBinding(prop.Name)
        {
            Source = Config,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        };
        return binding;
    }

    private void OnBrowseClick(BrowsePathType browseType)
    {
        if (Config is not StepConfigBase) return;

        string? targetPropName = null;
        var type = Config.GetType();
        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var browseAttr = prop.GetCustomAttribute<BrowsePathAttribute>();
            if (browseAttr != null && browseAttr.PathType == browseType)
            {
                targetPropName = prop.Name;
                break;
            }
        }

        switch (browseType)
        {
            case BrowsePathType.OpenFile:
                ShowOpenFileDialog(null, targetPropName);
                break;
            case BrowsePathType.ImageFile:
                ShowOpenFileDialog("图像文件 (*.tif;*.tiff;*.cvraw)|*.tif;*.tiff;*.cvraw|所有文件 (*.*)|*.*", targetPropName);
                break;
            case BrowsePathType.SaveFile:
                ShowSaveFileDialog(null, targetPropName);
                break;
            case BrowsePathType.PositionFile:
                ShowSaveFileDialog("数据文件 (*.dat;*.csv)|*.dat;*.csv|所有文件 (*.*)|*.*", targetPropName);
                break;
        }
    }

    private void ShowOpenFileDialog(string? filter, string? targetPropName)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "选择文件",
            Filter = filter ?? "所有文件 (*.*)|*.*"
        };
        if (dialog.ShowDialog() == true)
        {
            SetPropertyValue(dialog.FileName, targetPropName);
        }
    }

    private void ShowSaveFileDialog(string? filter, string? targetPropName)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "选择输出路径",
            Filter = filter ?? "所有文件 (*.*)|*.*"
        };
        if (dialog.ShowDialog() == true)
        {
            SetPropertyValue(dialog.FileName, targetPropName);
        }
    }

    private void SetPropertyValue(string value, string? targetPropName = null)
    {
        if (Config == null) return;

        var type = Config.GetType();
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.Name != "StepType" && p.CanRead && p.CanWrite && p.PropertyType == typeof(string))
            .ToList();

        if (!string.IsNullOrEmpty(targetPropName))
        {
            var prop = properties.FirstOrDefault(p => p.Name == targetPropName);
            prop?.SetValue(Config, value);
        }
        else
        {
            var stringProp = properties.FirstOrDefault(p => p.Name.ToLower().Contains("path") || p.Name.ToLower().Contains("file"));
            stringProp ??= properties.FirstOrDefault();
            stringProp?.SetValue(Config, value);
        }
    }

    private string GetDisplayName(PropertyInfo prop)
    {
        var attr = prop.GetCustomAttribute<DisplayNameAttribute>();
        return attr?.DisplayName ?? prop.Name;
    }

    private bool IsMultilineString(PropertyInfo prop)
    {
        var name = prop.Name.ToLower();
        return name.Contains("content") || name.Contains("message") || name.Contains("json") || name.Contains("text");
    }
}
