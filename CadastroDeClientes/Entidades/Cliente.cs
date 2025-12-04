using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDeClientes.Entidades
{
    /// <summary>
    /// Modelo de danos da entidade cliente
    /// </summary>
    public class Cliente
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty; 
        public DateTime DataNascimento { get; set; }
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public DateTime DataHoraCadastro { get; set; } = DateTime.Now;

    }
}
