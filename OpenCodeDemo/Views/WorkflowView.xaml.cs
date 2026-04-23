namespace OpenCodeDemo.Views;

public partial class WorkflowView : System.Windows.Controls.UserControl
{
    public WorkflowView()
    {
        InitializeComponent();
    }

    private void LogTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (sender is System.Windows.Controls.TextBox textBox)
        {
            textBox.ScrollToEnd();
        }
    }
}