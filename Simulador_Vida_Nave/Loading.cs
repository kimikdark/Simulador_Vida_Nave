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
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start(); //Inicio o timer.
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(1);
            
            if (progressBar1.Value == 100) 
            {
                timer1.Stop();
                this.Hide();
                Simulador_Sobrevivencia frm_Form_Simulador_Sobrevivencia = new Simulador_Sobrevivencia();
                frm_Form_Simulador_Sobrevivencia.Show();
            }
            else
            {
                label1.Text = progressBar1.Value.ToString() + "%";
            }
        }
    }
}
