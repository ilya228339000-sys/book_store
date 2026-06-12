using BookstoreApp.Forms;

namespace BookstoreApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new RoleSelectForm());
    }
}
