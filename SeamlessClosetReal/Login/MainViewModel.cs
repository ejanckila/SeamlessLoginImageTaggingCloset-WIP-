using System;
using System.IO;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Xaml;
using SeamlessClosetReal;

namespace SeamlessClosetReal.ViewModels
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {
        // Internal File Helper
        static class SimpleFile
        {
            public static string PathTo(string fileName)
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                return System.IO.Path.Combine(desktop, fileName);
            }

            public static void Write(string fileName, string text)
            {
                var path = PathTo(fileName);
                File.AppendAllText(path, text + "\n");
            }

            public static string[] Read(string fileName)
            {
                var path = PathTo(fileName);
                return File.Exists(path) ? File.ReadAllLines(path) : Array.Empty<string>();
            }
        }

        // External file for timestamps and logs
        const string ExternalFile = "external-log.txt";

        public Label ResultLabel { get; set; }

        // Add these fields for the panels
        public StackLayout ForgotPanel { get; set; }
        public StackLayout RegisterPanel { get; set; }
        public StackLayout LoginPanel { get; set; }
        public StackLayout MenuPanel { get; set; }

        public Entry ForgotNewPass { get; set; }
        public Entry ForgotEmail { get; set; }
        public Entry LoginUser { get; set; }
        public Entry RegPhone { get; set; }
        public Entry RegUser { get; set; }
        public Entry RegPass { get; set; }
        public Entry RegDOB { get; set; }
        public Entry RegEmail { get; set; }

        public MainPage()
        {
            InitializeComponent(); 
            ResultLabel = this.FindByName<Label>("ResultLabel");
            ForgotPanel = this.FindByName<StackLayout>("ForgotPanel");
            RegisterPanel = this.FindByName<StackLayout>("RegisterPanel");
            LoginPanel = this.FindByName<StackLayout>("LoginPanel");
            MenuPanel = this.FindByName<StackLayout>("MenuPanel");
            ForgotNewPass = this.FindByName<Entry>("ForgotNewPass");
            ForgotEmail = this.FindByName<Entry>("ForgotEmail");
            LoginUser = this.FindByName<Entry>("LoginUser");
            RegPhone = this.FindByName<Entry>("RegPhone");
            RegUser = this.FindByName<Entry>("RegUser");
            RegPass = this.FindByName<Entry>("RegPass");
            RegDOB = this.FindByName<Entry>("RegDOB");
            RegEmail = this.FindByName<Entry>("RegEmail");
            SimpleFile.Write(ExternalFile, "=== App Started " + DateTime.Now + " ===");
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }


        // Registration: logs all fields
        private void RegisterUser(object sender, EventArgs e)
        {
            string username = RegUser.Text?.Trim() ?? "UnknownUser";
            string password = RegPass.Text?.Trim() ?? "NoPassword";
            string dob = RegDOB.Text?.Trim() ?? "UnknownDOB";
            string email = RegEmail.Text?.Trim() ?? "NoEmail";
            string phone = RegPhone.Text?.Trim() ?? "NoPhone";

            // Generate a random user ID between 1000 and 9999
            Random rnd = new Random();
            int randomID = rnd.Next(1000, 10000);

            // Write all info including ID to the external file
            SimpleFile.Write(ExternalFile, $"[REGISTER] {DateTime.Now} - ID: {randomID}, Username: {username}, Password: {password}, DOB: {dob}, Email: {email}, Phone: {phone}");

            Connection c = new Connection();
            c.query($"INSERT INTO Closet (userID, username, passwordHash, email) VALUES ('{randomID}', '{username}', '{password}', '{email}');");
            c.closeConnection();

            // Display confirmation with ID
            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = $"Registration submitted for {username} with ID {randomID}!";
        }



        // Login attempt
        private void DoLogin(object sender, EventArgs e)
        {
            string username = LoginUser.Text?.Trim() ?? "UnknownUser";

            SimpleFile.Write(ExternalFile, $"[LOGIN] {DateTime.Now} - Username: {username}");

            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = $"Login attempted for {username}!";
        }

        // Forgot password
        private void DoForgot(object sender, EventArgs e)
        {
            string email = ForgotEmail.Text?.Trim() ?? "NoEmail";
            string newPassword = ForgotNewPass.Text?.Trim() ?? "NoPassword";

            // Log the password change
            SimpleFile.Write(ExternalFile, $"[FORGOT] {DateTime.Now} - Email: {email}, New Password: {newPassword}");

            Connection c = new Connection();
            c.query($"UPDATE Closet SET passwordHash = '{newPassword}' WHERE email = '{email}';");
            c.closeConnection();

            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = $"Password updated for {email}!";
        }

        // Show log file path
        private void ShowLogPath(object sender, EventArgs e)
        {
            string fullPath = SimpleFile.PathTo(ExternalFile);
            ResultLabel.TextColor = Colors.DarkOrange;
            ResultLabel.Text = "Log file path:\n" + fullPath;
        }

        // Panel Navigation

        private void ShowRegister(object sender, EventArgs e)
        {
            MenuPanel.IsVisible = false;
            RegisterPanel.IsVisible = true;
            LoginPanel.IsVisible = false;
            ForgotPanel.IsVisible = false;
            ResultLabel.Text = string.Empty;
        }

        private void ShowLogin(object sender, EventArgs e)
        {
            MenuPanel.IsVisible = false;
            LoginPanel.IsVisible = true;
            RegisterPanel.IsVisible = false;
            ForgotPanel.IsVisible = false;
            ResultLabel.Text = string.Empty;
        }

        private void ShowForgot(object sender, EventArgs e)
        {
            MenuPanel.IsVisible = false;
            ForgotPanel.IsVisible = true;
            RegisterPanel.IsVisible = false;
            LoginPanel.IsVisible = false;
            ResultLabel.Text = string.Empty;
        }

        private void BackToMenu(object sender, EventArgs e)
        {
            MenuPanel.IsVisible = true;
            RegisterPanel.IsVisible = false;
            LoginPanel.IsVisible = false;
            ForgotPanel.IsVisible = false;
            ResultLabel.Text = string.Empty;
        }
    }
}
