using System.Collections;

namespace advanced4
{
    
    internal class Program
    {
       public static SortedDictionary<int, string> AddStudent(int n, string name)
       {
            SortedDictionary<int, string> dic = new SortedDictionary<int, string>();
            dic.Add(n, name);
            return dic;
       }
        static void Main(string[] args)
        {
            //int[] arr = {1,2,2,5,4,1,2,6,5,2,1,3};
            //Hashtable fre = new Hashtable();
            //foreach(int n in arr)
            //{
            //    if(fre.ContainsKey(n))
            //    {
            //        fre[n] = (int)fre[n] + 1;
            //    }
            //    else
            //    {
            //        fre[n] = 1;
            //    }
            //}
            //foreach (var n in fre)
            //{
            //    Console.WriteLine($"{n} {fre[n]}");
            //}

            //Hashtable hashtable = new Hashtable();
            //hashtable[1] = 10;
            //hashtable[2] = 15;
            //hashtable[3] = 20;
            //hashtable[4] = 1;
            //var max = 0;
            //DictionaryEntry dictionary = new();
            //foreach(DictionaryEntry num in hashtable)
            //{
            //    int value = (int)num.Value;
            //    if(value > max)
            //    {
            //        max=value;
            //        dictionary = num;
            //    }
            //}
            //Console.WriteLine(dictionary.Key);

            //string target = Console.ReadLine();
            //Hashtable hashtable = new Hashtable();
            //hashtable["key1"] = "apple";
            //hashtable["key2"] = "banana";
            //hashtable["key3"] = "apple";

            //DictionaryEntry output = new();

            //foreach (DictionaryEntry pair in hashtable)
            //{
            //    if ((string)pair.Value == target)
            //    {
            //        Console.WriteLine($"{pair.Key} : {pair.Value}");
            //    }
            //}

            // 4. 

            //int[] arr = { 1, 2, 2, 4, 5, 6 };
            //HashSet<int> set= new HashSet<int>();
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    set.Add(arr[i]);
            //}
            //if(arr.Length != set.Count)
            //{
            //    Console.WriteLine("duplicated");
            //}
            //else
            //{
            //    Console.WriteLine("Not Duplicated");
            //}

            //StudentManagement system= new StudentManagement();
            //system.AddStudent(5, "Ali");
            //system.AddStudent(2, "Rana");
            //system.AddStudent(4, "zein");
            //system.AddStudent(1, "Aya");
            //system.AddStudent(3, "lamia");
            //system.ShowAllStudents();
            //Console.WriteLine("Added Succrssfully");
            //system.SearchById(2);
            //system.DeleteStudent(2);
            //system.DeleteStudent(1);
            //system.ShowAllStudents();

            //EmployeeManagement system = new EmployeeManagement();
            //system.AddEmployee(5, "Ali");
            //system.AddEmployee(2, "Rana");
            //system.AddEmployee(4, "zein");
            //system.AddEmployee(1, "Aya");
            //system.AddEmployee(3, "lamia");
            //system.ShowAllEmployee();
            //Console.WriteLine("Added Succrssfully");
            //system.SearchById(2);
            //system.DeleteEmployee(2);
            //system.DeleteEmployee(1);
            //system.ShowAllEmployee();

            //int[] arr = { 10, 9, 5, 4, 6, 8, 3, 1 };
            //SortedSet<int> set= new SortedSet<int>(arr);
            //for (int i = 1; i < set.Count; i++)
            //{
            //    if(!set.Contains(i))
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //int[] arr = { 10, 9, 5, 9, 4, 4, 4, 2,1,2 };
            //HashSet<int> set = new HashSet<int>(arr);
            //foreach (int n in set)
            //{
            //    Console.Write($"{n} ");
            //}

            //Hashtable hashtable = new Hashtable();
            //hashtable[1] = 10;
            //hashtable[2] = 20;
            //hashtable[3] = 30;
            //hashtable[4] = 40;

            //Hashtable swapped = new Hashtable();
            //foreach (DictionaryEntry entry in hashtable)
            //{
            //    swapped[entry.Value]= entry.Key;
            //}
            //foreach (DictionaryEntry entry in swapped)
            //{
            //    Console.WriteLine($"{entry.Key} {entry.Value}");
            //}

            //HashSet<int> set1 = [1,2,4,5,6,9,3,7];
            //HashSet<int> set2 = [3,7,8,10];
            //set1.UnionWith(set2);
            //foreach(var item in set1)
            //{
            //    Console.Write($"{item} ");
            //}

            //Dictionary<string,int>dic= new Dictionary<string,int>();
            //dic["ant"] = 1;
            //dic["apple"] = 2;
            //dic["Flower"] = 3;
            //dic["art"] = 4;
            //char target = 'a';
            //int cnt = 0;
            //foreach (string s in dic.Keys)
            //{
            //    if (s[0]==target)
            //    {
            //        cnt++;
            //    }
            //}
            //Console.WriteLine(cnt);

            //SortedSet<int> set = [1, 2, 3,4,5,6,7,8,9,10];
            //List<int>list = new List<int>(); 
            //int target = 4,cnt=0;

            //foreach (int n in set)
            //{
            //    if(n>target)
            //    {
            //        cnt++;
            //        list.Add(n);
            //    }
            //}
            //Console.WriteLine(cnt);
            //foreach (int n in list)
            //{
            //    Console.WriteLine(n);
            //}


        }
    }
}
