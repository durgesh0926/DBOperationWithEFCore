namespace DBOperationWithEFCoreApp.Data
{
    public class SalaryDetail
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime CreatedOn { get; set; }
        public double Salary { get; set; }
        public ICollection<Employee> Employees { get; set; }
	}
}
