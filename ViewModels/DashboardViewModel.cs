using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Root_Estimate.Models;
using Root_Estimate.Services;

namespace Root_Estimate.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IQuoteService _quoteService;

        // Events that MainViewModel listens to
        public event Action<Quote>? RequestEdit;
        public event Action? RequestNew;

        public ObservableCollection<Quote> Quotes { get; } = new();

        public DashboardViewModel(IQuoteService quoteService)
        {
            _quoteService = quoteService;
            // Load data immediately when created
            LoadQuotesCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadQuotesAsync()
        {
            var data = await _quoteService.GetAllQuotesAsync();
            Quotes.Clear();
            foreach (var q in data) Quotes.Add(q);
        }

        [RelayCommand]
        private void CreateNew()
        {
            // Tell MainViewModel: "Hey, user wants a new quote!"
            RequestNew?.Invoke();
        }

        [RelayCommand]
        private void EditQuote(Quote quote)
        {
            if (quote != null)
            {
                // Tell MainViewModel: "Hey, user wants to edit THIS quote"
                RequestEdit?.Invoke(quote);
            }
        }
    }
}