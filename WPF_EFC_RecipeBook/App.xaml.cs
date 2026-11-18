using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using System;

namespace WPF_EFC_RecipeBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AppDomain.CurrentDomain.SetData("DataDirectory", Directory.GetCurrentDirectory());
        }
    }
}