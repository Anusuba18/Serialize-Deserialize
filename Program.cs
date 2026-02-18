using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
namespace Serialize_Deserialize
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student { Id = 204, Name = "Anu" };
            string json = JsonSerializer.Serialize(s);
            File.WriteAllText(@"D:\File Handling\student.json", json);
            string jsonData = File.ReadAllText(@"D:\File Handling\student.json");
            Student obj = JsonSerializer.Deserialize<Student>(jsonData);
            Console.WriteLine(obj.Id);
            Console.WriteLine(obj.Name);
        }
    }
}
