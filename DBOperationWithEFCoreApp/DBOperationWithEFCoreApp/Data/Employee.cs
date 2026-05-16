using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DBOperationWithEFCoreApp.Data
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; } //Primary Key
		public string EmpName { get; set; }
        public string EmpCodee { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int DesignationId { get; set; }
        public Designation Designation { get; set; }
		public SalaryDetail SalaryDetailS { get; set; }
	}
}
