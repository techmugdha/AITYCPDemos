using _44Demo_Connected.DataAccessLayer;
using _44Demo_Connected.Models;
using System;

namespace _44Demo_Connected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CdacDbContext _dbContext = new CdacDbContext();

            int noOfRowsAffteced = 0;

            while (true)
            {
                Console.WriteLine("Enter your Database Operation Choice:");
                Console.WriteLine("1. Select 2. Select By ID, 3. Insert 4. Update, 5. Delete");
                Console.WriteLine("Enter Choice for StoredProcedures 6. Insert Dept, 7. Insert Emp, 8. GetEmp by Dept");

                int opChoice = Convert.ToInt32(Console.ReadLine());

                switch (opChoice)
                {
                    case 1:
                        var emps = _dbContext.GetAllEmps();
                        foreach (var e in emps)
                        {
                            Console.WriteLine($"Id: {e.Id}, Name: {e.Name}, Address: {e.Address}");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Enter id of the Employee to be searched: ");
                        int selectById = Convert.ToInt32(Console.ReadLine());

                        //var emp = _dbContext.GetAllEmps().Where(e=>e.Id == selectById);

                        Emp emp = _dbContext.GetEmpById(selectById);

                        Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        break;
                    case 3:
                        Emp empToBeInserted = new Emp();

                        Console.WriteLine("Enter new Id: ");
                        empToBeInserted.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter new Name: ");
                        empToBeInserted.Name = Console.ReadLine();
                        Console.WriteLine("Enter new Address: ");
                        empToBeInserted.Address = Console.ReadLine();

                        noOfRowsAffteced = _dbContext.AddEmp(empToBeInserted);

                        if (noOfRowsAffteced > 0)
                        {
                            Console.WriteLine("Record inserted successfully");
                        }
                        break;
                    case 4:
                        Emp empToBeUpdated = new Emp();

                        Console.WriteLine("Enter new Id to be updated: ");
                        empToBeUpdated.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter new Name to be updated: ");
                        empToBeUpdated.Name = Console.ReadLine();
                        Console.WriteLine("Enter new Address to be updated: ");
                        empToBeUpdated.Address = Console.ReadLine();

                        noOfRowsAffteced = _dbContext.EditEmp(empToBeUpdated, empToBeUpdated.Id);

                        if (noOfRowsAffteced > 0)
                        {
                            Console.WriteLine("Record updated successfully");
                        }
                        break;
                    case 5:
                        Console.WriteLine("Enter new Id to be deleted: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        noOfRowsAffteced = _dbContext.DeleteEmp(id);

                        if (noOfRowsAffteced > 0)
                        {
                            Console.WriteLine("Record deleted successfully");
                        }
                        break;
                    case 6:
                        //_dbContext.InsertDepartment("IT"); // deptId  = 1
                        //_dbContext.InsertDepartment("Sales"); // deptId  = 2
                        break;
                    case 7:
                        _dbContext.InsertEmployee("Timothy", 1);
                        _dbContext.InsertEmployee("Peter", 1);
                        _dbContext.InsertEmployee("Tina", 2);
                        _dbContext.InsertEmployee("Hugh", 1);
                        _dbContext.InsertEmployee("Jack", 2);
                        _dbContext.InsertEmployee("Tom", 1);
                        break;
                    case 8:
                        Console.WriteLine("Enter dept id: ");
                        int dId = Convert.ToInt32(Console.ReadLine());
                        _dbContext.GetEmployeeByDeptId(dId);
                        break;
                    default:
                        Console.WriteLine("Invalid Db Operation");
                        break;
                }

                Console.WriteLine("Do you want to continue? Y/N");
                string ynCh = Console.ReadLine().ToLower();
                if (ynCh == "n")
                {
                    break;
                }
            }
        }
    }
}
