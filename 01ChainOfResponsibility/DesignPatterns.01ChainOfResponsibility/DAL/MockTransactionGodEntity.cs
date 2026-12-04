using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DesignPatterns._01ChainOfResponsibility.DAL
{
    [Index(nameof(MockTransactionId), IsUnique = true)]
    public class MockTransactionGodEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MockTransactionId { get; set; }

        public string CustomerFullName { get; set; } = "";

        public decimal CustomerDesiredLoanAmount { get; set; }

        public string CaseEmployeeFullName { get; set; } = "";

        public string ProcessResultDescription { get; set; } = "";
    }
}
