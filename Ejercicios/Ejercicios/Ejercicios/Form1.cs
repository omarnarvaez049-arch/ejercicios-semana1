using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicios
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void conv_Click(object sender, EventArgs e)
        {
            double celsius, fahrenheit;
            if (!string.IsNullOrWhiteSpace(Celsius.Text) && double.TryParse(Celsius.Text, out celsius))
            {
                fahrenheit = (celsius * 9 / 5) + 32;
                fahren.Text = fahrenheit.ToString("F2");
            }     
            else if (!string.IsNullOrWhiteSpace(fahren.Text) && double.TryParse(fahren.Text, out fahrenheit))
            {
                celsius = (fahrenheit - 32) * 5 / 9;
                Celsius.Text = celsius.ToString("F2");
            }
            else
            {
                MessageBox.Show("Ingresa un número válido en alguno de los cuadros.");
            }
        }

        int contador = 0;
        private void contclic_Click(object sender, EventArgs e)
        {
       
            contador++;
            cont.Text = $"Has hecho {contador} clic(s).";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double peso, altura, masa;

            if (double.TryParse(Pes.Text, out peso) && double.TryParse(altu.Text, out altura) && altura > 0)
            {
                masa = peso / (altura * altura);
                string categoria;

                if (masa < 16)
                    categoria = "Delgadez extrema";
                else if (masa < 18.5)
                    categoria = "Delgadez moderada";
                else if (masa < 25)
                    categoria = "Peso normal";
                else if (masa < 30)
                    categoria = "Sobrepeso";
                else if (masa < 35)
                    categoria = "Obesidad Grado 1";
                else if (masa < 40)
                    categoria = "Obesidad Grado 2";
                else
                    categoria = "Obesidad Grado 3";

                cat.Text = $"Tu masa es {masa:F2}, categoria: {categoria}";
            }
            else
            {
                MessageBox.Show("Ingrese valores válidos");
            }
        }


        private int intentos;
        private void btIniciar_Click(object sender, EventArgs e)
        {
            string usuario = ctUsuario.Text.Trim();
            string clave = ctClave.Text;

            if (usuario.Equals("admin", StringComparison.OrdinalIgnoreCase) && clave == "admin123")
            {
                MessageBox.Show($"Bienvenido, {usuario}.");
                intentos = 0;
                return;
            }

            intentos++;

            if (intentos >= 3)
            {
                MessageBox.Show("Has agotado tus 3 intentos.");
                Close();
                return;
            }

            MessageBox.Show($"Usuario o contraseña incorrectos. Intentelo nuevamente.");
        }

        private void cont_Click(object sender, EventArgs e)
        {

        }

        private void Celsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void alt_Click(object sender, EventArgs e)
        {

        }

        private void altu_TextChanged(object sender, EventArgs e)
        {

        }

        private void ctClave_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}
