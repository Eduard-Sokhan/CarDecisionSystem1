using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CarDecisionSystem.Controllers;
using CarDecisionSystem.Data.Repositories;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Views
{
    public partial class MainWindow : Window
    {
        private readonly CarController controller;

        public MainWindow()
        {
            InitializeComponent();

            controller = new CarController(new MySqlCarRepository());

            LoadData();
        }

        private void LoadData()
        {
            CarsGrid.ItemsSource = controller.GetCars();
            CriteriaGrid.ItemsSource = controller.GetCriteria();
        }

        private void AddCar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                controller.AddCar(
                    NameBox.Text,
                    PriceBox.Text,
                    FuelBox.Text,
                    PowerBox.Text,
                    ComfortBox.Text,
                    ReliabilityBox.Text
                );

                LoadData();
                ClearInputs();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            var criteria = CriteriaGrid.ItemsSource as List<Criterion>;

            if (criteria == null)
            {
                MessageBox.Show("Немає критеріїв");
                return;
            }

            var method = (MethodBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            var result = controller.Calculate(criteria, method);

            MessageBox.Show(result);
        }

        private void ClearInputs()
        {
            NameBox.Text = "";
            PriceBox.Text = "";
            FuelBox.Text = "";
            PowerBox.Text = "";
            ComfortBox.Text = "";
            ReliabilityBox.Text = "";
        }
    }
}