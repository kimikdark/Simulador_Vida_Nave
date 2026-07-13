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
        }

        private void AtualizarDisplay()
        {
            lblDinheiro.Text = $"Dinheiro: {_estado.Dinheiro.ToString("C")}";
            pbEnergia.Text = $"Energia: {_estado.Energia}";
            pbVitalidade.Text = $"Vitalidade: {_estado.Vitalidade}";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Simulador_Sobrevivencia form = new Simulador_Sobrevivencia(_estado);
            form.Show();
        }

        private void btnMinerar_Click(object sender, EventArgs e)
        {
            _estado.AtualizarPropriedades(energia: -10, vitalidade: -5, dinheiro: 50.00);

            AtualizarDisplay();
        }
    }
}
