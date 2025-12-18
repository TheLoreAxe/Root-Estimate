using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Root_Estimate.Models;

namespace Root_Estimate.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        [ObservableProperty]
        private ObservableObject _currentViewModel;

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            GoToDashboard();
        }

        public void GoToDashboard()
        {
            var dashboardVm = _serviceProvider.GetRequiredService<DashboardViewModel>();

            dashboardVm.RequestEdit += (quote) => GoToEditor(quote);
            dashboardVm.RequestNew += () => GoToEditor(new Quote());

            CurrentViewModel = dashboardVm;
        }

        public void GoToEditor(Quote quote)
        {
            var editorVm = _serviceProvider.GetRequiredService<QuoteViewModel>();

            editorVm.Initialize(quote);

            editorVm.RequestClose += () => GoToDashboard();

            CurrentViewModel = editorVm;
        }
    }
}