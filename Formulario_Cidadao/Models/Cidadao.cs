using System;

namespace Formulario_Cidadao.Models
{

    public enum StatusCadastro
    {
        Pendente,
        Aprovado,
        Rejeitado
    }

    public class Cidadao
    {
        public Guid Id { get; init; }
        public string Nome { get; private set; }
        public string Cpf { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public StatusCadastro Status { get; private set; }

        public Cidadao(string nome, string cpf, DateTime dataNascimento)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Preencha com seu Nome");
            if (string.IsNullOrEmpty(cpf))
                throw new ArgumentException("Preencha com seu CPF");
            if (DateTime.Now <= dataNascimento)
                throw new ArgumentException("Data de Nascimento Errada");

            Id = Guid.NewGuid();
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Status = StatusCadastro.Pendente;
        }

        //Se passar por essas travas, ele é aprovado.
        public void AnaliseCadastro() 
        {
            if (Status != StatusCadastro.Pendente)
                throw new InvalidOperationException("Cadastro não está pendente");

            if (!Maioridade())
                throw new InvalidOperationException("Candidato menor que 18 Anos");

            Status = StatusCadastro.Aprovado;
        }

        //Lógica da contagem regressiva do calendário para saber a Maioridade
        private bool Maioridade() 
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - DataNascimento.Year;

            if (DataNascimento.Date > hoje.AddYears(-idade))
            {
                idade--;            
            }
            return idade >= 18;
        }         
                        

    }
    
}
