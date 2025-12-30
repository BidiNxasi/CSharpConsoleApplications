using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_2
{
    static class FileManagement 
    {
        public static string[][] Read(string filename) 
        {
            try
            {
                
                return File.ReadAllLines(filename)
                           .Skip(1) // Skip header
                           .Where(line => !string.IsNullOrWhiteSpace(line))
                           .Select(line => line.Split(';'))
                           .ToArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
                return new string[0][];
            }
        }

        public static bool Save(string filename, string[][] content) 
        {
            try
            {
                
                File.WriteAllLines(filename, content.Select(line => string.Join("\t", line)));
                return true; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
                return false;
            }
        }
    }
}
