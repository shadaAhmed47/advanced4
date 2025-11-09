using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced4
{
    internal class EmployeeManagement
    {
        private SortedList<int,string> list=new SortedList<int,string>();
        public void AddEmployee(int id, string name)
        {

            list.Add(id, name);
        }
        public void SearchById(int id)
        {
            foreach (var item in list)
            {
                if (item.Key == id)
                {
                    Console.WriteLine($"{item.Key} {item.Value}");
                    break;
                }
            }
        }
        public void DeleteEmployee(int id)
        {
            list.Remove(id);
            Console.WriteLine("Deleted Succrssfully");
        }
        public void ShowAllEmployee()
        {
            foreach (var item in list)
            {
                Console.WriteLine($"{item.Key} {item.Value}");
            }
        }
    }
}
