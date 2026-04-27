namespace OpenCodeDemo.Services;

public interface IWorkflowDialogService
{
    (bool Result, string WorkflowName, string WorkflowDescription)? ShowNewWorkflowDialog(string suggestedName, string suggestedDescription);
}

public class WorkflowDialogService : IWorkflowDialogService
{
    public (bool Result, string WorkflowName, string WorkflowDescription)? ShowNewWorkflowDialog(string suggestedName, string suggestedDescription)
    {
        var dialog = new Views.NewWorkflowDialog();
        dialog.SetWorkflowName(suggestedName);
        dialog.SetWorkflowDescription(suggestedDescription);
        dialog.Owner = System.Windows.Window.GetWindow(System.Windows.Application.Current.MainWindow);

        while (dialog.ShowDialog() == true)
        {
            if (dialog.WorkflowName.Length == 0)
            {
                dialog.SetError("流程名称不能为空");
                continue;
            }
            break;
        }

        if (dialog.DialogResult != true) return null;
        return (true, dialog.WorkflowName, dialog.WorkflowDescription);
    }
}