using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_JosmarFernandez_03csIA
{
    public partial class Form1 : Form
    {
        SoundPlayer sounds = new SoundPlayer(@"C:\Users\craft\Downloads\sounds\random_levelup.wav");
        SoundPlayer roto = new SoundPlayer(@"C:\Users\craft\Downloads\sounds\Random_break.wav");

        public Form1()
        {
            InitializeComponent();
        }

        private void ErrorFormato()
        {
            roto.Play();
            MessageBox.Show("Por favor, ingrese un número válido.");
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int filledCount = 0;
            if (!string.IsNullOrWhiteSpace(txtCelsius.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtFarenheit.Text)) filledCount++;
            if (!string.IsNullOrWhiteSpace(txtKelvin.Text)) filledCount++;

            if (filledCount == 0)
            {
                roto.Play();
                MessageBox.Show("Ingrese un valor en Celsius, Fahrenheit o Kelvin.");
                return;
            }
            else if (filledCount > 1)
            {
                roto.Play();
                MessageBox.Show("Ingrese solo un valor en uno de los cuadros.");
                return;
            }

            sounds.Play();

            if (!string.IsNullOrWhiteSpace(txtCelsius.Text))
            {
                if (float.TryParse(txtCelsius.Text, out float Ce))
                {
                    float Fa = (Ce * 9f / 5f) + 32;
                    float Ke = Ce + 273.15f;
                    txtFarenheit.Text = Math.Round(Fa, 2).ToString();
                    txtKelvin.Text = Math.Round(Ke, 2).ToString();
                }
                else
                {
                    ErrorFormato();
                }
            }
            else if (!string.IsNullOrWhiteSpace(txtFarenheit.Text))
            {
                if (float.TryParse(txtFarenheit.Text, out float Fa))
                {
                    float Ce = (Fa - 32) * 5f / 9f;
                    float Ke = Ce + 273.15f;
                    txtCelsius.Text = Math.Round(Ce, 2).ToString();
                    txtKelvin.Text = Math.Round(Ke, 2).ToString();
                }
                else
                {
                    ErrorFormato();
                }
            }
            else if (!string.IsNullOrWhiteSpace(txtKelvin.Text))
            {
                if (float.TryParse(txtKelvin.Text, out float Ke))
                {
                    float Ce = Ke - 273.15f;
                    float Fa = (Ce * 9f / 5f) + 32;
                    txtCelsius.Text = Math.Round(Ce, 2).ToString();
                    txtFarenheit.Text = Math.Round(Fa, 2).ToString();
                }
                else
                {
                    ErrorFormato();
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFarenheit.Clear();
            txtKelvin.Clear();
        }
    }
}

