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
    public partial class FormTrabalho : Form
    {
        private EstadoJogo _estado;
        public FormTrabalho(EstadoJogo estadoRecebido)
        {
            InitializeComponent();
            _estado = estadoRecebido;
            AtualizarDisplay();
        }

        private void AtualizarDisplay()
        {
            lblDinheiro.Text = $"Dinheiro: {_estado.Dinheiro.ToString("C")}";
            pbEnergia.Value = _estado.Energia;
            pbVitalidade.Value = _estado.Vitalidade;
            pbRepuracao.Value = _estado.Reputacao;
            pbFelicidade.Value = _estado.Felicidade;
            pbFome.Value = _estado.Fome;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Simulador_Sobrevivencia form = new Simulador_Sobrevivencia(_estado);
            form.Show();
        }

        private void btnMinerar_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: -10, vitalidade: -25, dinheiro: 50.00);
            AtualizarDisplay();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: -10, reputacao: -15, dinheiro: 25.00);
            AtualizarDisplay();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: -15, felicidade: -10, dinheiro: 35.00);
            AtualizarDisplay();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: -10, fome: -5, dinheiro: 10.00);
            AtualizarDisplay();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deseja mesmo desistir da missão?");
            Application.Exit();
        }
    }
}
