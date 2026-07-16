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
        private EstadoJogo _estado;

        public FormComida(EstadoJogo estadoRecebido)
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
            if (_estado.Dinheiro >= 10)
            {
                _estado.AtualizarPropriedades(energia: +10, fome: +20, dinheiro: -10.00);
                AtualizarDisplay();

            }
            else
            {
                MessageBox.Show("Não tens dinheiro suficiente para comprar Peixe!");
            }
        }
    }
}
