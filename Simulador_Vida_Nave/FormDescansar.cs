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
        public FormDescansar()
        {
            InitializeComponent();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Deseja mesmo desistir da missão?");
            Application.Exit();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Simulador_Sobrevivencia frm_Form_Simulador_Sobrevivencia = new Simulador_Sobrevivencia();
            frm_Form_Simulador_Sobrevivencia.Show();
        }
    }
}
