using System;
using System.Windows.Forms;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace log_in02
{
    public partial class Form1 : Form
    {
        // Variable para contar los intentos
        private int intentos = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Opcional: aseguramos que el botón tenga el texto correcto
            button1.Text = "Iniciar sesión 🐈";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text; // Usuario ❤️
            string clave = textBox2.Text;   // Contraseña 🦢

            if (usuario == "admin" && clave == "admin123")
            {
                MessageBox.Show("Bienvenido al sistema 😺");
                intentos = 0; // Reinicia los intentos si es exitoso
            }
            else
            {
                intentos++;
                if (intentos >= 3)
                {
                    MessageBox.Show("Has superado el número de intentos permitidos ❌");
                    button1.Enabled = false; // Deshabilita el botón
                }
                else
                {
                    MessageBox.Show("Error en usuario o contraseña ⚠️");
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Aquí no necesitas código por ahora
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Aquí tampoco, pero lo dejo en caso de que quieras validar algo
        }
    }
}
