using System;

namespace WpfApp1.Models
{
    public class DailyNorm
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int WorkerId { get; set; }
        public int PartId { get; set; }
        public int NormQuantity { get; set; }
        public int CompletedQuantity { get; set; }
        public string WorkerName { get; set; }
        public string PartName { get; set; }
        public double ProgressPercentage => NormQuantity > 0 ? (CompletedQuantity * 100.0 / NormQuantity) : 0;
    }
}