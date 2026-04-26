using ElectronicLibrary.ViewModels;

namespace ElectronicLibrary.Services;

public interface INavigationService
{
    BaseViewModel CurrentPage { get; }
    event EventHandler? CurrentPageChanged;
    void NavigateToCatalog();
    void NavigateToLogin();
    void NavigateToRegister();
    void NavigateToBookDetails(int bookId);
    void NavigateToReader(int bookId);
}
