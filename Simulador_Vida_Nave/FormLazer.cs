using System;
using System.Windows.Forms;

namespace Simulador_Vida_Nave
{
    public partial class FormLazer : Form
    {
        private EstadoJogo _estado;
        public FormLazer(EstadoJogo estadoRecebido)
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
            _estado.AtualizarPropriedades(felicidade: +25, vitalidade: +15);
            AtualizarDisplay();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(felicidade: +20, vitalidade: +5, fome: -10);
            AtualizarDisplay();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(felicidade: +15, reputacao: +10, fome: -5);
            AtualizarDisplay();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(felicidade: +10, fome: +5);
            AtualizarDisplay();
        }

        private void btnExercicio_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(felicidade: +25, reputacao: +15, fome: -15, energia: -10, vitalidade: +25);
            AtualizarDisplay();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(felicidade: +5);
            AtualizarDisplay();
        }
    }
}
