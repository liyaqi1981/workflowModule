using System.Windows;
using System.Windows.Controls;
using OpenCodeDemo.Steps.Models;

namespace OpenCodeDemo.Views;

public class ConfigTemplateSelector : DataTemplateSelector
{
    public override DataTemplate? SelectTemplate(object? item, DependencyObject container)
    {
        if (item == null) return null;

        var stepType = item switch
        {
            DelayStepConfig => "Delay",
            MessageBoxStepConfig => "MessageBox",
            ReadFileStepConfig => "ReadFile",
            WriteFileStepConfig => "WriteFile",
            CvFindDotsStepConfig => "CvFindDots",
            _ => null
        };

        if (stepType == null) return null;

        var templateName = $"{stepType}ConfigTemplate";
        return System.Windows.Application.Current.TryFindResource(templateName) as DataTemplate;
    }
}
