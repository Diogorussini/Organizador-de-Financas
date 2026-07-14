using System;
using System.Collections.Generic;
using System.Text;

namespace Organizador_de_Finanças.Models
{
    public enum TipoCategoria
    {
        Receita,
        Despesa

    }

    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public TipoCategoria Tipo { get; set; }
    }
}
