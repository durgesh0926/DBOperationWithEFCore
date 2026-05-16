using System.ComponentModel.DataAnnotations;

namespace DBOperationWithEFCoreApp.Data
{
    public class Designation
    {
        [Key]
        public int DesignationId { get; set; } //Primary Key
		public string DesignationName { get; set; }


        public ICollection<Employee> Employees { get; set; }
	}
}
