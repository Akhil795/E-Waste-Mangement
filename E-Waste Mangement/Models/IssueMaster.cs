namespace E_Waste_Management.Models
{
    public class IssueMaster
    {
        public int Id { get; set; }

        public string? IssuedTo { get; set; }

        public int? EmployeeId { get; set; }

        public string? RequisitionFile { get; set; }

        public DateTime IssueDate { get; set; }

        public List<IssueDetail>? IssueDetails { get; set; }
    }
}
