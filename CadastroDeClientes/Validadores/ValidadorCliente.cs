using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CadastroDeClientes.Entidades;
using FluentValidation;

namespace CadastroDeClientes.Validadores
{
    /// <summary>
    /// Classe para validação dos dados da entidade Cliente
    /// </summary>
    public class ValidadorCliente : AbstractValidator<Cliente>
    {
        /// <summary>
        /// construtor para criar as regras de validação
        /// </summary>
        public ValidadorCliente()
        {
            RuleFor(C => C.Nome)
            .NotEmpty().WithMessage("o nome do cliente é obrigatorio.")
            .MinimumLength(6).WithMessage("O nome deve ter pelo menos 6 caracteres");
            RuleFor(C => C.DataNascimento)
             .NotNull().WithMessage("A data de nascimenot é obrigatoria")
             .Must(data => data < DateTime.Now).WithMessage(" A data deve ser menor do que a data atual.");
            RuleFor(C => C.Telefone)
                .NotEmpty().WithMessage("O telefone do Clente é obrigatorio")
                .Matches("^[0-9]{11}$").WithMessage("O telefone deve ter exatamente 11 numeros. Ex: 21970077182");
            RuleFor(C => C.Cpf)
                .NotEmpty().WithMessage("O Cpf do Clente é obrigatorio ")
                .Matches("^[0-9]{11}$").WithMessage("O Cpf deve ter exatamente 11 numeros. Ex: 16910020707");
            RuleFor(C => C.Email)
                .NotEmpty().WithMessage("O Email do Clente é obrigatorio ")
                .EmailAddress().WithMessage("O Email do cliente deve conter um endereço valido");

        }
    }
}
