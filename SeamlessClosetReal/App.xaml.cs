namespace SeamlessClosetReal;

public partial class App : Application
{
    public App()
    {
        InitializeComponent(); // Wire up App.xaml
        MainPage = new NavigationPage(new MainPage());
    }
}

// Remove the duplicate App class in LoginWithUIfinal namespace unless you have a separate project.
// If you need to keep it, ensure there is an App.xaml file with a corresponding partial class definition.
// Otherwise, remove or comment out the following code:

/*
namespace LoginWithUIfinal
{
    public partial class App : Application
    {
        public App()
        {
            // Remove or comment out InitializeComponent();
            // InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var navigation = new NavigationPage(new MainPage());
            return new Window(navigation);
        }
    }
}
*/