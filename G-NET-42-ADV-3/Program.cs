using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Xml;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Ex01
            List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };
            Console.WriteLine($"count, {grades.Count}");

            Console.WriteLine($"First Element, {grades.First()}");

            Console.WriteLine($"Last Element, {grades.Last()}");

            // sort list
            grades.Sort();
            Console.WriteLine($"Sort {string.Join(",", grades)}");

            // find grades below 75
            Console.WriteLine($"first number abouve 90: {grades.First(g => g > 90)}");

            // find grades below 75
            List<int> below75 = grades.FindAll(g => g < 75);
            Console.WriteLine($"grades below 75: {string.Join(",", below75)}");

            // Remove grades below 75
            grades.RemoveAll(g => g < 75);
            Console.WriteLine($"grades after remove, {string.Join(",", grades)}");

            // Grades Equals 100
            Console.WriteLine($"grades quals 100,{grades.Any(g => g == 100)}");

            // list of string 
            List<string> newlist = grades.Select(g => "Grade " + g).ToList();
            Console.WriteLine(string.Join(",", newlist));
            #endregion
            #region Ex02
            SortedList<int, string> leaderboared = new();
            leaderboared.Add(500, "Ahmed");
            leaderboared.Add(200, "sara");
            leaderboared.Add(350, "Mona");

            // Print all Leaderboared
            Console.WriteLine(string.Join(",", leaderboared));
            // Access the first key and first value 
            Console.WriteLine($"First Key: {leaderboared.Keys[0]}, First Value: {leaderboared.Values[0]}");

            // if score 500 exists
            Console.WriteLine("if score 500 exists :" + leaderboared.ContainsKey(500));

            //Safely get the player with score 999
            if (leaderboared.TryGetValue(999, out string? val))
                Console.WriteLine(val);
            else
                Console.WriteLine("Not Found");

            // Remove the player with score 200 and print the updated list
            leaderboared.Remove(200);
            Console.WriteLine("After Removing " + string.Join(",", leaderboared));

            #endregion
            #region Ex03
            //Create a Collection with 4 contacts(name → phone number)
            //Add a new contact using [] syntax (add or update)
            Dictionary<string, int> contacts = new()
            {
                ["Ahmed"] = 25,
                ["Mohamed"] = 30,
                ["Salma"] = 30
            };
            contacts["boraey"] = 20;
            contacts.Add("Memo", 50);

            // Try adding a duplicate using .Add() — catch the exception and print the error
            //contacts.Add("Ahmed", 50); // throw error 
            bool tryadd = contacts.TryAdd("Ahmed", 50); // it will upadate value
            Console.WriteLine(tryadd);

            //Search for a contact that doesn’t exist
            bool hasKey = contacts.ContainsKey("Hamada");
            Console.WriteLine(hasKey);

            if (contacts.TryGetValue("Hamada", out int res))
            {
                Console.WriteLine(res);
            }
            else
            {
                Console.WriteLine("Not Found");
            }

            foreach (var contact in contacts.Keys)
            {
                Console.WriteLine(contact);
            }

            foreach (var value in contacts.Values)
            {
                Console.WriteLine(value);
            }

            #endregion
            #region Ex04
            //Use Collection to manage unique email addresses.


            //Create two sets: Set A = { 1, 2, 3, 4, 5 } and Set B = { 4,5,6,7,8}
            //Print the result of: , IntersectWith, ExceptWith
            //Use IsSubsetOf to check if { 1,2} is a subset of Set A

            HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // Count 
            Console.WriteLine(emails.Count); // 2 cuz 2 emails is duplicated

            //Create two sets: Set A = { 1, 2, 3, 4, 5 } and Set B = { 4,5,6,7,8}
            HashSet<int> SetA = [1, 2, 3, 4, 5 ];
            HashSet<int> SetB = [4, 5, 6, 7, 8];

            // UnionWith
            Console.WriteLine("UnionWith");
            HashSet<int> union = new HashSet<int>(SetA);
            union.UnionWith(SetB);
            Console.WriteLine(string.Join(", ", union));

            // IntersectWith
            Console.WriteLine("IntersectWith");
            HashSet<int> intersect = new HashSet<int>(SetA);
            intersect.IntersectWith(SetB);
            Console.WriteLine(string.Join(", ", intersect));

            // ExceptWith
            Console.WriteLine("ExceptWith");
            HashSet<int> except = new HashSet<int>(SetA);
            except.ExceptWith(SetB); 
            Console.WriteLine(string.Join(", ", except));
            #endregion
            #region Ex05
            Queue<string> printerQueue = new Queue<string>();

            printerQueue.Enqueue("Report.pdf");
            printerQueue.Enqueue("Invoice.pdf");
            printerQueue.Enqueue("Letter.docx");
            printerQueue.Enqueue("Resume.pdf");
            printerQueue.Enqueue("Photo.jpg");

            //Count 
            Console.WriteLine("PrinterCount: " + printerQueue.Count);

            //Use Peek to see which document will print next (without removing)
            Console.WriteLine("PrinterPeek: " + printerQueue.Peek());

            //Process the queue: Dequeue each document and print "Printing: [name]"
            while (printerQueue.Count > 0)
            {
                string document = printerQueue.Dequeue();
                Console.WriteLine("Printing: " + document);
            }

            bool doc = printerQueue.TryDequeue(out string result); // false

            if (doc) // it will print empty
                Console.WriteLine(result);
            else
                Console.WriteLine("Queue is empty");

            #endregion
            #region Ex06 
            
            Stack<string> browserHistory = new Stack<string>();

            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            // Count
            Console.WriteLine("Count: " + browserHistory.Count);
            
            
            // Peek
            Console.WriteLine("Peek : " + browserHistory.Peek());

            
            for (int i = 0; i < 3; i++)
            {
                string page = browserHistory.Pop();
                Console.WriteLine("Tab: " + page);
            }

            Console.WriteLine("Peek After Pop: " + browserHistory.Peek());

            bool history = browserHistory.TryPop(out string? pages);

            if (history)
                Console.WriteLine("Pop:" + result);
            else
                Console.WriteLine("History is Empty");
            #endregion
        }
    }
}