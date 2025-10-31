using ECoyagoExamen1P.View;

namespace ECoyagoExamen1P
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new LoginPage());
        }
    }
}