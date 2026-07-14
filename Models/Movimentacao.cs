using System;
using System.Collections.Generic;
using System.Text;

namespace Organizador_de_Finanças.Models
{

    public enum TipoMovimentacao
    {
        Receita,
        Despesa
    }

    public class Movimentacao
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public Categoria  Categoria { get; set; }
        public Conta Conta { get; set; }

        

    }
}
