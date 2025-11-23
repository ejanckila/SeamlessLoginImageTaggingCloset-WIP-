using System;

namespace SeamlessClosetReal
{
    // Placeholder so project compiles; replace with actual database stuff 
    public class Connection
    {
        public void query(string sql)
        {
            // Logs to desktop temporarily 
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var path = System.IO.Path.Combine(desktop, "external-log.txt");
            System.IO.File.AppendAllText(path, $"[{DateTime.Now}] {sql}{Environment.NewLine}");
        }

        public void closeConnection()
        {
           
        }
    }
}