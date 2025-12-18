using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Root_Estimate.Models;
using Root_Estimate.Services;

namespace Root_Estimate.ViewModels
{
    public partial class QuoteViewModel : ObservableObject
    {
        private readonly IQuoteService _quoteService;

        // Event to tell MainViewModel we are done
        public event Action? RequestClose;

        [ObservableProperty]
        private Quote _currentQuote;

        // Inputs for the "Add Item" mini-form
        [ObservableProperty]
        private string _newItemDescription = string.Empty;

        [ObservableProperty]
        private decimal _newItemCost;

        public QuoteViewModel(IQuoteService quoteService)
        {
            _quoteService = quoteService;
        }

        // Called by MainViewModel to pass data in
        public void Initialize(Quote quote)
        {
            CurrentQuote = quote;
        }

        [RelayCommand]
        private void AddItem()
        {
            if (string.IsNullOrWhiteSpace(NewItemDescription)) return;

            var item = new ServiceItem
            {
                Description = NewItemDescription,
                Cost = NewItemCost
            };

            // Add to the ObservableCollection (Updates UI immediately)
            CurrentQuote.Items.Add(item);

            // Clear inputs
            NewItemDescription = string.Empty;
            NewItemCost = 0;

            // Force UI to refresh the "TotalCost" (since it's a calculated property)
            OnPropertyChanged(nameof(CurrentQuote));
        }

        [RelayCommand]
        private void RemoveItem(ServiceItem item)
        {
            if (item != null)
            {
                CurrentQuote.Items.Remove(item);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            await _quoteService.SaveQuoteAsync(CurrentQuote);
            RequestClose?.Invoke();
        }

        [RelayCommand]
        private void Cancel()
        {
            RequestClose?.Invoke();
        }

        [RelayCommand]
        private void GeneratePdf()
        {
            System.Windows.MessageBox.Show($"Generating PDF for {CurrentQuote.CustomerName}...");
        }
    }
}