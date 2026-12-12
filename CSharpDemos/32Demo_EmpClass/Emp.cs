using _30Demo_ComapnyAttribute;

namespace _32Demo_EmpClass
{
    [Obsolete]
    [Company(CompanyName = "Bonaventure Systems")]
    public class Emp
    {
        private string _Name;

        [Developer(DeveloperName = "Mugdha")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
    }
}
