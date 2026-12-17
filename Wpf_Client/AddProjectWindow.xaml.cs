using System;
using System.Windows;
using System.Net.Http;
using System.Net.Http.Json;

namespace Wpf_Client
{
    public partial class AddProjectWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7037/")
        };

        public AddProjectWindow()
        {
            InitializeComponent();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newProject = new Entities.Projects
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                var response = await _httpClient.PostAsJsonAsync("api/Project", newProject);
                response.EnsureSuccessStatusCode();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void txtDescription_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}