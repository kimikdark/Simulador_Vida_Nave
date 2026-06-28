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
    public partial class Simulador_Sobrevivencia : Form
    {
        public static int Dinheiro;

        public Simulador_Sobrevivencia()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deseja mesmo desistir da missão?");
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormComida frm_Form_Comida = new FormComida();
            frm_Form_Comida.Show();
        }

        private void lbl_dinheiro_Click(object sender, EventArgs e)
        {
            Dinheiro = int.Parse(lbl_dinheiro.Text);
            lbl_dinheiro.Text = Dinheiro.ToString() + "€";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormTrabalho frm_form2 = new FormTrabalho();
            frm_form2.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLazer frm_formLazer = new FormLazer();
            frm_formLazer.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormDescansar frm_formDescansar = new FormDescansar();
            frm_formDescansar.Show();
        }

        private void Simulador_Sobrevivencia_Load(object sender, EventArgs e)
        {

        }
    }
}

// Como transmitir entre Forms:   https://www.youtube.com/watch?v=X_DQC9swPlo