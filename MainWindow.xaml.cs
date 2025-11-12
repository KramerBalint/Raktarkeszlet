using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

namespace Raktarkeszlet
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> list = new List<string>();
        private const string SaveFileName = "raktar.txt";

        public MainWindow()
        {
            InitializeComponent();
            Listbox.Items.Clear();
            UpdateTotals();
        }

        private void Hozzaad_Click(object sender, RoutedEventArgs e)
        {
            var name = Nev.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("A termék neve nem lehet üres.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(Egysegar.Text?.Trim(), out var price) || price < 0)
            {
                MessageBox.Show("Érvénytelen egységár. Kérem számot adjon meg.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(Darabszam.Text?.Trim(), out var qty) || qty < 0)
            {
                MessageBox.Show("Érvénytelen darabszám. Kérem egész számot adjon meg.", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var safeName = name.Replace(";", ",");
            var csvLine = $"{safeName};{price.ToString()};{qty}";
            var display = $"{safeName} - {price:0.##} Ft - {qty} db";

            list.Add(csvLine);
            Listbox.Items.Add(display);

            Nev.Text = string.Empty;
            Egysegar.Text = string.Empty;
            Darabszam.Text = string.Empty;

            UpdateTotals();
        }

        private void Torol_Click(object sender, RoutedEventArgs e)
        {
            var idx = Listbox.SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show("Válasszon egy elemet a törléshez.", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (idx >= 0 && idx < list.Count)
            {
                list.RemoveAt(idx);
            }

            if (idx >= 0 && idx < Listbox.Items.Count)
            {
                Listbox.Items.RemoveAt(idx);
            }

            UpdateTotals();
        }

        private void Mentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                File.WriteAllLines(SaveFileName, list, Encoding.UTF8);
                MessageBox.Show($"Sikeres mentés!", "Ok", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a mentés közben: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Betolt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(SaveFileName))
                {
                    MessageBox.Show("A fájl nem található.", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var lines = File.ReadAllLines(SaveFileName, Encoding.UTF8);
                list.Clear();
                Listbox.Items.Clear();

                foreach (var raw in lines)
                {
                    if (string.IsNullOrWhiteSpace(raw))
                        continue;

                    var parts = raw.Split(';');
                    if (parts.Length >= 3 && int.TryParse(parts[2], out var qty))
                    {
                        var name = parts[0];
                        if (!decimal.TryParse(parts[1], out var price))
                            price = 0;
                        var display = $"{name} - {price:0.##} Ft - {qty} db";

                        list.Add(raw);
                        Listbox.Items.Add(display);
                    }
                    else
                    {
                        list.Add(raw);
                        Listbox.Items.Add(raw);
                    }
                }

                UpdateTotals();
                MessageBox.Show("Betöltés kész.", "Kész", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a betöltés közben: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateTotals()
        {
            var total = 0;
            foreach (var raw in list)
            {
                var parts = raw.Split(';');
                if (parts.Length >= 3 && int.TryParse(parts[2], out var q))
                    total += q;
            }

            Ossz.Content = $"Összes darabja: {total} db";
        }
    }
}