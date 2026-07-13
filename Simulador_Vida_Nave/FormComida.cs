using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simulador_Vida_Nave
{
    public partial class FormComida : Form
    {
        EstadoJogo estado = new EstadoJogo();

        public FormComida()
        {
            InitializeComponent();

            lblDinheiro.Text = "Dinheiro: " + estado.Dinheiro.ToString("F2");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Simulador_Sobrevivencia frm_Form_Simulador_Sobrevivencia = new Simulador_Sobrevivencia();
            frm_Form_Simulador_Sobrevivencia.Show();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deseja mesmo desistir da missão?");
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (estado.Dinheiro >= 10)
            {
                estado.Dinheiro -= 10;      // Tira 10€ ao dinheiro
                estado.Fome += 20;          // Aumenta a fome (saciedade) em 20
                estado.Energia += 10;       // Dá um pouco de energia

            }
            else
            {
                MessageBox.Show("Não tens dinheiro suficiente para comprar Peixe!");
            }
        }
    }
}
