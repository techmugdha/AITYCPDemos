using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _46Demo_EntityFramework.Models
{
    // Buissness Entity : POCO
    [Table("Emp")] // TableName : Emps / Employees
    public class Emp
    {
        [Key]// Primary Key + identity(1,1)
        [Column("Id",TypeName = "int")]
        public int Id { get; set; }

        [Column("Name", TypeName = "varchar")]
        [StringLength(50)]
        public string? Name { get; set; }

        [Column("Address", TypeName = "varchar(50)")]
        public string? Address { get; set; }
    }
}
