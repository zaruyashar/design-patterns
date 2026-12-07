using DesignPatterns._01ChainOfResponsibility.Models;

namespace DesignPatterns._01ChainOfResponsibility.ChainOfResponsibility
{
    public abstract class Employee
    {
        protected Employee? NextApprover;

        public void SetNextApprover(Employee supervisor)
        {
            this.NextApprover = supervisor;
        }

        public abstract void ProcessRequest(MockTransactionGodEntityViewModel request);
    }
}
