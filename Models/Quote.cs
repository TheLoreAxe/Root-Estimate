using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Root_Estimate.Models
{
    public class Quote
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; } = DateTime.Now;

        public DateTime DateScheduled { get; set; } = new();


        public ObservableCollection<ServiceItem> Items { get; set; } = new();

        public decimal TotalCost => Items?.Sum(i => i.Cost) ?? 0;
    }
}
