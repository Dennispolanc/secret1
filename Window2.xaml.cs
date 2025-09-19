using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SaludAp
{
    /// <summary>
    /// Lógica de interacción para Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtnombre.Text;
            int telefono;
            telefono = int.Parse(txttelefono.Text);
            string direccion = txtdireccion.Text;
            txtcontraseña.PasswordChar = '*';
            txtcomfirmar.PasswordChar = '*';

            bool valido = true;
            if (valido)
            {
                MessageBox.Show("Registro Exitoso");
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Error en el Registro");
            }
            Window3 window3 = new Window3();
            window3.Show();

            this.Hide();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow VentanaAnterior = new MainWindow();
            VentanaAnterior.Show();
            this.Close();
        }
    }
}
