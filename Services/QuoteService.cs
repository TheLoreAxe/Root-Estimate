using Microsoft.EntityFrameworkCore;
using Root_Estimate.Data;
using Root_Estimate.Models;

namespace Root_Estimate.Services
{
    public class QuoteService : IQuoteService
    {
        private readonly AppDbContext _context;

        public QuoteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Quote>> GetAllQuotesAsync()
        {
            return await _context.Quotes
                .OrderByDescending(q => q.DateCreated)
                .ToListAsync();
        }

        public async Task<Quote> GetQuoteByIdAsync(int id)
        {
            var quote = await _context.Quotes
                .Include(q => q.Items)
                .FirstOrDefaultAsync(q => q.Id == id);

            return quote;
        }

        public async Task SaveQuoteAsync(Quote quote)
        {
            if (quote.Id == 0)
            {
                _context.Quotes.Add(quote);
            }
            else
            {
                _context.Quotes.Update(quote);
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteQuoteAsync(Quote quote)
        {
            if (quote != null)
            {
                _context.Quotes.Remove(quote);
                await _context.SaveChangesAsync();
            }
        }
    }
}