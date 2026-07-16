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
            _estado = new EstadoJogo(); //Cria o estado
        }

        public Simulador_Sobrevivencia(EstadoJogo estadoRecebido)
        {
            InitializeComponent();
            _estado = estadoRecebido; //Recebe o estado do outro formulário
            AtualizarDisplay();
        }

        private void AtualizarDisplay()
        {
            lblDinheiro.Text = $"Dinheiro: {_estado.Dinheiro.ToString("C")}";
            pbFome.Value = _estado.Fome;
            pbEnergia.Value = _estado.Energia;                        
            pbFelicidade.Value = _estado.Felicidade;
            pbRepuracao.Value = _estado.Reputacao;
            pbVitalidade.Value = _estado.Vitalidade;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deseja mesmo desistir da missão?");
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormComida frm_Form_Comida = new FormComida(_estado);
            frm_Form_Comida.Show();
        }

        private void lbl_dinheiro_Click(object sender, EventArgs e)
        {
            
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
            FormLazer form = new FormLazer(_estado);
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormDescansar form = new FormDescansar(_estado);
            form.Show();
        }

        private void Simulador_Sobrevivencia_Load(object sender, EventArgs e)
        {

        }
    }
}
