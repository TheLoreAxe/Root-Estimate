using Root_Estimate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Root_Estimate.Services
{
    public interface IQuoteService
    {
        Task<List<Quote>> GetAllQuotesAsync();

        Task<Quote> GetQuoteByIdAsync(int id);

        Task SaveQuoteAsync(Quote quote);

        // For Deleting
        Task DeleteQuoteAsync(Quote quote);
    }
}
