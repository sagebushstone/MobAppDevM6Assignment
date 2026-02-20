namespace M6AssignmentBushstone
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new ContactPage());
        }
    }
}
