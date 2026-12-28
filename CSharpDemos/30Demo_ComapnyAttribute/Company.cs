namespace _30Demo_ComapnyAttribute
{
	[AttributeUsage(AttributeTargets.Class)]
    public class CompanyAttribute : Attribute
    {
		private string _CompanyName;

		public string CompanyName
		{
			get { return _CompanyName; }
			set { _CompanyName = value; }
		}
	}

    [AttributeUsage(AttributeTargets.Property)]
    public class DeveloperAttribute : Attribute
    {
		private string _DeveloperName;

		public string DeveloperName
		{
			get { return _DeveloperName; }
			set { _DeveloperName = value; }
		}

	}
}
