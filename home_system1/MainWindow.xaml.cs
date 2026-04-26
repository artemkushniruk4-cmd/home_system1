using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;

namespace home_system1
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            SetupTimer();
            RefreshProcessList();
        }

        private void SetupTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Tick += (s, e) => RefreshProcessList();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Start();
        }

        private void RefreshProcessList()
        {
            var selectedIndex = dgvProcesses.SelectedIndex;

            // Отримуємо список процесів
            var processes = Process.GetProcesses()
                .Select(p => new
                {
                    Id = p.Id,
                    Name = p.ProcessName,
                    StartTime = GetStartTime(p),
                    Status = p.Responding ? "Працює" : "Завис",
                    Priority = GetPriority(p)
                })
                .OrderBy(p => p.Name)
                .ToList();

            dgvProcesses.ItemsSource = processes;
            dgvProcesses.SelectedIndex = selectedIndex;
        }

        private void cbInterval_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_timer == null) return;

            var selected = (ComboBoxItem)cbInterval.SelectedItem;
            if (selected.Tag == null) return;

            int interval = int.Parse(selected.Tag.ToString());

            if (interval == 0) _timer.Stop();
            else
            {
                _timer.Interval = TimeSpan.FromMilliseconds(interval);
                _timer.Start();
            }
        }

        private void btnKill_Click(object sender, RoutedEventArgs e)
        {
            if (dgvProcesses.SelectedItem != null)
            {
                try
                {
                    var selectedItem = dgvProcesses.SelectedItem;
                    var idProperty = selectedItem.GetType().GetProperty("Id");
                    int id = (int)idProperty.GetValue(selectedItem, null);

                    Process.GetProcessById(id).Kill();
                    RefreshProcessList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не вдалося завершити: {ex.Message}");
                }
            }
        }


        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Програми (*.exe)|*.exe" };
            if (ofd.ShowDialog() == true)
            {
                Process.Start(ofd.FileName);
            }
        }

        private string GetStartTime(Process p)
        {
            try { return p.StartTime.ToString("HH:mm:ss"); }
            catch { return "---"; }
        }

        private string GetPriority(Process p)
        {
            try { return p.PriorityClass.ToString(); }
            catch { return "N/A"; }
        }
    }
}
