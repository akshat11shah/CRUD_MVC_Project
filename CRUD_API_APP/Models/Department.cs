using System.ComponentModel.DataAnnotations;

namespace CRUD_API_APP.Models
{
    public class Department
    {
        public int Id { get; set; } 

        public string DeptName { get; set; } = string.Empty;

        public bool DeptIsActive { get; set; } 

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
