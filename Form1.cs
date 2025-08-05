using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double numero1, numero2;

            if (!double.TryParse(textBox1.Text, out numero1) || !double.TryParse(textBox2.Text, out numero2))
            {
                MessageBox.Show("Por favor, ingrese números válidos.");
                return;
            }

            double resultado = 0; 
            string operacion = comboBox1.SelectedItem.ToString();

            switch (operacion)
            {
                case "Suma":
                    resultado = numero1 + numero2;
                    break;
                case "Resta":
                    resultado = numero1 - numero2;
                    break;
                case "Multiplicacion":
                    resultado = numero1 * numero2;
                    break;
                case "Division":
                    if (numero2 == 0)
                    {
                        MessageBox.Show("No se puede dividir por cero");
                        return;
                    }
                    resultado = numero1 / numero2;
                    break;
                default:
                    MessageBox.Show("Operacion no validada");
                    return;
            }
            MessageBox.Show("El resultado es: " + resultado);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
