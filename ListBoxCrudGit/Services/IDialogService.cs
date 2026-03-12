using System.Threading.Tasks;

namespace ListBoxCrudGit.Services;

public interface IDialogService
{
    Task<bool> ShowConfirmationDialogAsync(string message);
}