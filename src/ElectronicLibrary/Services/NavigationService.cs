using ElectronicLibrary.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicLibrary.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private BaseViewModel _currentPage;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _currentPage = _serviceProvider.GetRequiredService<CatalogViewModel>();
    }

    public event EventHandler? CurrentPageChanged;

    public BaseViewModel CurrentPage => _currentPage;

    public void NavigateToCatalog() => SetPage(_serviceProvider.GetRequiredService<CatalogViewModel>());
    public void NavigateToLogin() => SetPage(_serviceProvider.GetRequiredService<LoginViewModel>());
    public void NavigateToRegister() => SetPage(_serviceProvider.GetRequiredService<RegisterViewModel>());

    public async void NavigateToBookDetails(int bookId)
    {
        var viewModel = _serviceProvider.GetRequiredService<BookDetailsViewModel>();
        SetPage(viewModel);
        await viewModel.LoadAsync(bookId);
    }

    public async void NavigateToReader(int bookId)
    {
        var viewModel = _serviceProvider.GetRequiredService<ReaderViewModel>();
        SetPage(viewModel);
        await viewModel.LoadAsync(bookId);
    }

    private void SetPage(BaseViewModel page)
    {
        _currentPage = page;
        CurrentPageChanged?.Invoke(this, EventArgs.Empty);
    }
}
