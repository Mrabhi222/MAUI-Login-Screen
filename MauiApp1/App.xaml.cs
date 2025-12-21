using MauiApp1.Login;

namespace MauiApp1
{
    public partial class App : Application
    {
        // Constructor is primarily for initialization specific to the App instance itself.
        public App()
        {
            InitializeComponent();
            // Remove the MainPage assignment from here.
            // MainPage = new LoginScreen(); // <-- Remove this line
        }

        // CreateWindow defines the initial window and its content (the starting page).
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // This is the correct place to set your initial screen.
            return new Window(new LoginScreen());
        }
    }
}