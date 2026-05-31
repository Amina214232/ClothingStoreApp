using System;
using System.Windows.Forms;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Forms;

namespace ClotchingStoreApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        DatabaseInitializer.Initialize();
        DatabaseInitializer.CreateDefaultAdmin();
        Application.Run(new LoginForm());
    }
}