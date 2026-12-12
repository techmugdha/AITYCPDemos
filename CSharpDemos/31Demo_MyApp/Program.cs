using _30Demo_ComapnyAttribute;
using System.Reflection;

namespace _31Demo_MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string appPath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\32Demo_EmpClass\bin\Debug\net9.0\32Demo_EmpClass.dll";

            Assembly asm = Assembly.LoadFrom(appPath);
            Type[] allTypes = asm.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];
                //Console.WriteLine(type.Name);

                string companyname = "";
                string developername = "";
                bool isObselete = false;


               Attribute[] allAttributes = type.GetCustomAttributes().ToArray();
                
                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute attr = allAttributes[j];
                    if (attr is ObsoleteAttribute)
                    {
                        isObselete = true;
                    }
                    if (attr is CompanyAttribute)
                    {
                        CompanyAttribute comp = attr as CompanyAttribute;
                        companyname = comp.CompanyName;
                    }

                }


                PropertyInfo[] allProperties = type.GetProperties();

                for (int j = 0; j < allProperties.Length; j++) 
                {
                    PropertyInfo currentProperty = allProperties[j];

                    Attribute[] propAttr  = currentProperty.GetCustomAttributes().ToArray();
                    for (int k = 0; k < propAttr.Length; k++)
                    {
                        Attribute attr = propAttr[k];
                        if (attr is DeveloperAttribute)
                        {
                            DeveloperAttribute developer= attr as DeveloperAttribute;
                            developername = developer.DeveloperName;
                        }
                    }
                }


                Console.WriteLine($"Class= {type.FullName} is Obsolete = {isObselete} belongs to {companyname} Company and developed by {developername} developer");
            }
        }
    }

   
}
