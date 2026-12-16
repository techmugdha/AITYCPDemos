using _46Demo_EntityFramework.DAL;
using _46Demo_EntityFramework.Models;
using Microsoft.EntityFrameworkCore;

namespace _46Demo_EntityFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CdacDbContext _dbcontext = new CdacDbContext();
            // UI - Buissness Presentation Logic
            while (true) 
            {
                Console.WriteLine("Select db operations: 1. Select, 2. Insert, 3. Update, 4. Delete , 5. Select using stored Procedure");
                int opChoice = Convert.ToInt32(Console.ReadLine());
                switch (opChoice)
                {
                    case 1:
                        // select * from Emp
                        var allEmps = _dbcontext.emps.ToList();

                        foreach (var emp in allEmps)
                        {
                            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        }
                        break;
                    case 2:
                        Emp empToBeInserted = new Emp();

                        Console.WriteLine("Enter name: ");
                        empToBeInserted.Name = Console.ReadLine();
                        Console.WriteLine("Enter address: ");
                        empToBeInserted.Address = Console.ReadLine();

                        _dbcontext.emps.Add(empToBeInserted);
                        _dbcontext.SaveChanges();

                        break;
                        case 3:
                        Console.WriteLine("Enter id of emp to be updated: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        var empToBeEdited = _dbcontext.emps.Find(id);

                        Console.WriteLine("Enter name of emp to be updated: ");
                        empToBeEdited.Name = Console.ReadLine();

                        Console.WriteLine("Enter address of emp to be updated: ");
                        empToBeEdited.Address = Console.ReadLine();

                        _dbcontext.SaveChanges(true);
                        break;
                        case 4:
                        Console.WriteLine("Enter id of emp to be deleted: ");
                        int idToBeDeleted = Convert.ToInt32(Console.ReadLine());

                        var empToBeDeleted = _dbcontext.emps.Find(idToBeDeleted);
                        _dbcontext.emps.Remove(empToBeDeleted);

                        _dbcontext.SaveChanges();

                        break;
                    case 5:
                        var allEmpsData = _dbcontext.emps.FromSqlRaw("EXEC GetEmps").ToList();
                        foreach (var emp in allEmpsData)
                        {
                            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalide db operation choice");
                        break;
                }

                Console.WriteLine("Do you want to continue? y/N: ");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }
    }
}
