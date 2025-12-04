using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CadastroDeClientes.Entidades;

namespace CadastroDeClientes.Servicos
{
    /// <summary>
    /// classe de servico para realizar operações com o client.
    /// <>summary
    public class ServicoCliente
    {
        public void ExportarDados( Cliente cliente)
        {
            //Abrindo um arquivo em modo de escrita
            var streamWriter = new StreamWriter("c:\\clientes.txt", true);

            //Escrever os dados do cliente no arquivo
            streamWriter.WriteLine(cliente.ID);
            streamWriter.WriteLine(cliente.DataNascimento);
            streamWriter.WriteLine(cliente.Nome);
            streamWriter.WriteLine(cliente.Email);
            streamWriter.WriteLine(cliente.Telefone);
            streamWriter.WriteLine(cliente.Cpf);
            streamWriter.WriteLine(cliente.DataHoraCadastro);
            streamWriter.WriteLine("...");

            //Fechando o arquivo
            streamWriter.Close();
        }
    }
}
