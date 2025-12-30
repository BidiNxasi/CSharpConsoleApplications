namespace CricketStatsAnalyzer
{
    public static class PlayerManagement
    {
        public static string[][] Read(string fileName)
        {
            if (File.Exists(fileName))
            {
                var rows = File.ReadLines(fileName).Skip(1); // Skip the header
                string[][] result = new string[rows.Count()][];
                int r = 0;
                foreach (var row in rows)
                {
                    result[r] = row.Split(';');
                    r++;
                }
                return result;
            }
            return null;
        } //Read

        // Save CSV Method
        public static bool Save(string filename, string[][] content)
        {
            try
            {
                File.WriteAllLines(filename, content.Select(row => string.Join(",", row)));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
