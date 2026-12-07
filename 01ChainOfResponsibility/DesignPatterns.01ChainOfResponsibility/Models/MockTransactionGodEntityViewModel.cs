using Microsoft.EntityFrameworkCore;

namespace DesignPatterns._01ChainOfResponsibility.Models
{
    public class MockTransactionGodEntityViewModel
    {
        public int MockTransactionId { get; set; }

        public string CustomerFullName { get; set; } = "";

        public decimal CustomerDesiredLoanAmount { get; set; }

        public string CaseEmployeeFullName { get; set; } = "";

        public string ProcessResultDescription { get; set; } = "";
    }
}
