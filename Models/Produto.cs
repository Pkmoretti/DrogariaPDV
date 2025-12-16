using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DrogariaPDV.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public string? EAN { get; set; }
        public string? Descricao { get; set; }
        public string? PrincipioAtivo { get; set; }

        public decimal PrecoFabrica { get; set; }  // custo
        public decimal PMC { get; set; }           // teto legal

        public string? CaminhoImagem { get; set; }
    }


}
