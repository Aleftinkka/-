using System;

namespace WpfApp1.Models
{
    public class Issue
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string CreatedAt { get; set; } // Изменено с DateTime на string
        public int WorkerId { get; set; }
        public int? OperatorId { get; set; }
        public int IssueTypeId { get; set; }
        public int IssueStatusId { get; set; }
        public int? PartId { get; set; }
        public string WorkerName { get; set; }
        public string IssueTypeName { get; set; }
        public string IssueStatusName { get; set; }
        public string PartName { get; set; }
    }
}