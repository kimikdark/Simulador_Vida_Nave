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
    public partial class FormDescansar : Form
    {
        private EstadoJogo _estado;
        public FormDescansar(EstadoJogo estadoRecebido)
        {
            InitializeComponent();
            _estado = estadoRecebido;
            AtualizarDisplay();
        }

        private void AtualizarDisplay()
        {
            lblDinheiro.Text = $"Dinheiro: {_estado.Dinheiro.ToString("C")}";
            pbEnergia.Value = _estado.Energia;
            pbFome.Value = _estado.Fome;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deseja mesmo desistir da missão?");
            Application.Exit();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Simulador_Sobrevivencia form = new Simulador_Sobrevivencia(_estado);
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: +30, fome: -20);
            AtualizarDisplay();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: +50, fome: -30);
            AtualizarDisplay();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: +15, fome: -15);
            AtualizarDisplay();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: +10, fome: -25);
            AtualizarDisplay();
        }
    }
}
