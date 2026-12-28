using _33Demo_MyORMAttributes;
using System.ComponentModel.DataAnnotations;
namespace _34Demo_POCO
{
    // Model - Buissness Entities
    [Table(TableName ="Employees")] //Emps
    public class Emp //POCO - Plain CLR Object
    {
		private int _EId;
		private string _EName;
		private string _EAddress;
        
        [Column(ColumnName ="Id",ColumnType ="int")]
        [Key]
        public int EId
        {
            get { return _EId; }
            set { _EId = value; }
        }

        [Column(ColumnName = "Name", ColumnType = "varchar(50)")]
        public string EName
        {
            get { return _EName; }
            set { _EName = value; }
        }

        [Column(ColumnName = "Address", ColumnType = "varchar(50)")]
        public string EAddress
		{
			get { return _EAddress; }
			set { _EAddress = value; }
		}

	}
}
