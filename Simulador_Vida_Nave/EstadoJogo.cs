using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulador_Vida_Nave
{
    public class EstadoJogo
    {
        public int Fome { get; set; } = 100; // As propriedades { get; set; }, vão permitir ler e alterar os valores
        public int Energia { get; set; } = 80;
        public int Felicidade { get; set; } = 50;
        public int Reputacao { get; set; } = 80;
        public int Vitalidade { get; set; } = 80;

        public double Dinheiro { get; set; } = 0.00;

        public void AtualizarPropriedades(int fome = 0, int energia = 0, int felicidade = 0, int reputacao = 0, int vitalidade = 0, double dinheiro =0)
        {
            this.Fome += fome;
            this.Energia += energia;
            this.Felicidade += felicidade;
            this.Reputacao += reputacao;
            this.Vitalidade += vitalidade;
            this.Dinheiro += dinheiro;
        }
    }
}
