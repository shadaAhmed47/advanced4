using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced4
{
    public class StudentManagement
    {
        public SortedDictionary<int,string> dic { get; set; } = new SortedDictionary<int, string>();
        

        public void AddStudent(int id, string name)
        {

            dic.Add(id,name);
        }
        public void SearchById(int id)
        {
            foreach(var item in dic)
            {
                if(item.Key==id)
                {
                    Console.WriteLine($"{item.Key} {item.Value}");
                    break;
                }
            }
        }
        public void DeleteStudent(int id)
        {
            dic.Remove(id);
            Console.WriteLine("Deleted Succrssfully");
        }
        public void ShowAllStudents()
        {
            foreach (var item in dic)
            {
                Console.WriteLine($"{item.Key} {item.Value}");
            }
        }
    }
}
