using System.Windows;

namespace Wpf_Client
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void addProject_Click(object sender, RoutedEventArgs e)
        {
            AddProjectWindow addWindow = new AddProjectWindow();
            addWindow.ShowDialog();
        }

        private void getProject_Click(object sender, RoutedEventArgs e)
        {
            ProjectsListWindow listWindow = new ProjectsListWindow();
            listWindow.ShowDialog();
        }
    }
}