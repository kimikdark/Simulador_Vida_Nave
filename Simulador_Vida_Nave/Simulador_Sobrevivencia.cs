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
        private EstadoJogo _estado;
        public static int Dinheiro;

        public Simulador_Sobrevivencia()
        {
            InitializeComponent();
            _estado = new EstadoJogo();
            AtualizarDisplay();
        }

        public Simulador_Sobrevivencia(EstadoJogo estadoRecebido)
        {
            InitializeComponent();
            _estado = estadoRecebido;
            AtualizarDisplay();
        }

        private void AtualizarDisplay()
        {
            lblDinheiro.Text = $"Dinheiro: {_estado.Dinheiro.ToString("C")}";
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
            Dinheiro = int.Parse(lblDinheiro.Text);
            lblDinheiro.Text = Dinheiro.ToString() + "€";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormTrabalho form = new FormTrabalho(_estado);
            form.Show();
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
