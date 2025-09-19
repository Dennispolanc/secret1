using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace SaludAp
{
    public partial class Window5 : Window
    {
        public ObservableCollection<Citas> Citas { get; set; } = new ObservableCollection<Citas>();

        public Window5()
        {
            InitializeComponent();
            CargarCitas(); // Llenamos la lista
            CitasList.ItemsSource = Citas; // La conectamos al ListView
        }

        private void CargarCitas()
        {
            Citas.Add(new Citas
            {
                Especialidad = "Cardiología",
                Doctor = "Dr. Carlos Mendoza",
                FechaHora = new DateTime(2025, 1, 14, 10, 0, 0),
                Consultorio = "Consultorio 205"
            });

            Citas.Add(new Citas
            {
                Especialidad = "Dermatología",
                Doctor = "Dra. María Pérez",
                FechaHora = new DateTime(2025, 1, 17, 14, 30, 0),
                Consultorio = "Consultorio 301"
            });
        }

        private void BtnReprogramar_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var cita = btn?.Tag as Citas;

            if (cita != null)
            {
                var ventana = new ReprogramarWindow(cita.FechaHora);
                bool? resultado = ventana.ShowDialog();

                if (resultado == true && ventana.NuevaFecha.HasValue)
                {
                    cita.FechaHora = ventana.NuevaFecha.Value;

                    // Refrescar el ListView para que se vea el cambio
                    CitasList.Items.Refresh();

                    MessageBox.Show("La cita ha sido reprogramada.");
                }
            }
        }
        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var cita = btn?.Tag as Citas;
            MessageBox.Show("Cancelar: " + cita?.Especialidad);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var cita = button?.Tag as Citas;

            if (cita != null)
            {
                var ventana = new ReprogramarWindow(cita.FechaHora);
                if (ventana.ShowDialog() == true)
                {
                    cita.FechaHora = ventana.NuevaFecha.Value;

                    // Refrescar ListView si es necesario
                    CitasList.Items.Refresh();

         }           MessageBox.Show("La cita ha sido reprogramada.");
                }   }
    }
}
