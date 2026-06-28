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
        public FormTrabalho()
        {
            InitializeComponent();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Simulador_Sobrevivencia frm_Form_Simulador_Sobrevivencia = new Simulador_Sobrevivencia();
            frm_Form_Simulador_Sobrevivencia.Show();
        }
    }
}
