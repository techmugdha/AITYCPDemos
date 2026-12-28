using _33Demo_MyORMAttributes;
using System.Reflection;

namespace _35Demo_MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string appPath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\34Demo_POCO\bin\Debug\net9.0\34Demo_POCO.dll";

            string filePath = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\35Demo_MyORM\SqlQueries\query1.sql";

            Assembly asm = Assembly.LoadFrom(appPath);
            Type[] allTypes = asm.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];

                Attribute[] allAttributes = type.GetCustomAttributes().ToArray();

                string query = "CREATE TABLE";

                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute attr = allAttributes[j];
                    if (attr is TableAttribute)
                    {
                        TableAttribute table = attr as TableAttribute;
                        query = query + " " + table.TableName + "(";
                    }
                }

                //query = "CREATE TABLE Employees(";

                PropertyInfo[] allProperties = type.GetProperties();
                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];
                    Attribute[] attr = prop.GetCustomAttributes().ToArray();
                    
                    for (int k = 0; k < attr.Length; k++)
                    {
                        Attribute propAttr = attr[k];
                        if (propAttr is ColumnAttribute)
                        {
                            ColumnAttribute col = propAttr as ColumnAttribute;

                            //query = "CREATE TABLE Employees( Id int, Name varchar(5), Address varchar(5),";
                            query = query + col.ColumnName + " " + col.ColumnType + ",";

                        }

                    }

                }

                query = query.TrimEnd(',');
                query = query + ")";
                Console.WriteLine(query);

                File.WriteAllText(filePath, query);

                Console.WriteLine("done");
            }
        }
    }
}
