using System.ComponentModel.DataAnnotations.Schema;

namespace AuthDemo.Models
{
    public class Employee
    {
        public int Id { get; set; } // معرف فريد
        public string Name { get; set; } = default!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; } // الراتب
        public string Notes { get; set; } = default!;
    }
}
