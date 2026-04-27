using System.Windows;

namespace OpenCodeDemo.Views;

public partial class NewWorkflowDialog : Window
{
    public string WorkflowName => WorkflowNameTextBox.Text;
    public string WorkflowDescription => WorkflowDescriptionTextBox.Text;

    public NewWorkflowDialog()
    {
        InitializeComponent();
        WorkflowNameTextBox.Focus();
    }

    public void SetWorkflowName(string name) => WorkflowNameTextBox.Text = name;
    public void SetWorkflowDescription(string desc) => WorkflowDescriptionTextBox.Text = desc;

    public void SetError(string message)
    {
        ErrorTextBlock.Text = message;
        ErrorTextBlock.Visibility = Visibility.Visible;
    }

    public void ClearError()
    {
        ErrorTextBlock.Visibility = Visibility.Collapsed;
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(WorkflowNameTextBox.Text))
        {
            SetError("流程名称不能为空");
            return;
        }
        ClearError();
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
