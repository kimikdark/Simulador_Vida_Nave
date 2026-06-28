using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulador_Vida_Nave
{
    internal class EstadoJogo //Apenas o código do mesmo projeto pode aceder
    {
        public int Fome { get; set; } = 100; // As propriedades { get; set; }, vão permitir ler e alterar os valores
        public int Energia { get; set; } = 80;
        public int Felicidade { get; set; } = 50;
        public int Reputacao { get; set; } = 80;
        public int Vitalidade { get; set; } = 80;

        public double Dinheiro { get; set; } = 0.00;
    }
}
