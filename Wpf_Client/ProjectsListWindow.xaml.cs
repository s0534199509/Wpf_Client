using Entities;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Wpf_Client
{
    public partial class ProjectsListWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7037/")
        };

        public ProjectsListWindow()
        {
            InitializeComponent();
            Loaded += ProjectsListWindow_Loaded;
        }

        private async void ProjectsListWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var projects = await _httpClient.GetFromJsonAsync<List<Projects>>("api/Project");
                dgProjects.ItemsSource = projects;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}