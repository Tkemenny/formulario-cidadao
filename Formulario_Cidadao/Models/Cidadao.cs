using System;
using System.Linq; // Para a validação do CPF

namespace Formulario_Cidadao.Models
{

    public enum StatusCadastro
    {
        Pendente,
        Aprovado,
        Rejeitado
    }

    public record Endereco(string Cep, string Logradouro, string Bairro, string Cidade, string Uf);
    
    public class Cidadao
    {
        public Guid Id { get; init; }
        public string Nome { get; private set; }
        public string Cpf { get; private set; }
        public DateTime DataNascimento { get; private set; }        
        public string Nis { get; private set; }
        public decimal RendaFamiliarTotal { get; private set; }
        public int QtdMembrosFamilia { get; private set; }

        //Assegurar que nunca será nula, null!
        public Endereco EnderecoResidencial { get; private set; } = null!;

        public StatusCadastro Status { get; private set; }


        public Cidadao(string nome, string cpf, DateTime dataNascimento, string nis, 
            decimal rendaFamiliar, int qtdMembrosFamilia, Endereco endereco)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Preencha com seu Nome Completo");
            if (!ValidarCpf(cpf))
                throw new ArgumentException("CPF Inválido");
            if (DateTime.Now <= dataNascimento)
                throw new ArgumentException("Data de Nascimento Errada");
            if (qtdMembrosFamilia <= 0) 
                throw new ArgumentException("A família deve ter pelo menos 1 membro.");
            if (endereco == null) throw new ArgumentException("O endereço é Obrigatório");

            Id = Guid.NewGuid();
            Nome = nome;
            Cpf = LimparCpf(cpf);
            DataNascimento = dataNascimento;            
            Nis = nis;
            RendaFamiliarTotal = rendaFamiliar;
            QtdMembrosFamilia = qtdMembrosFamilia;
            Status = StatusCadastro.Pendente;
        }

        //Se passar por essas travas, ele é aprovado.
        public void AnaliseCadastro() 
        {
            if (Status != StatusCadastro.Pendente)
                throw new InvalidOperationException("Cadastro não está pendente");

            if (!Maioridade())
                throw new InvalidOperationException("Candidato menor que 18 Anos");

            decimal rendaPerCapita = RendaFamiliarTotal / QtdMembrosFamilia;

            // Critério fictício de programa social (ex: corte em R$ 218,00 per capita)
            if (rendaPerCapita > 218.00m)
            {
                Status = StatusCadastro.Rejeitado;
                throw new InvalidOperationException($"Renda per capita de R$ {rendaPerCapita:F2} excede o limite do programa social.");
            }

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

        // Salva apenas os números no banco
        private static string LimparCpf(string cpf) => new string(cpf.Where(char.IsDigit).ToArray());
        
        private bool ValidarCpf(string cpf)
        {
            cpf = LimparCpf(cpf);
            // Evita CPFs com tamanho errado ou números repetidos (111.111.111-11)
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1) return false;

            int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++) soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];
            int resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            string digito = resto.ToString();
            tempCpf = tempCpf + digito;
            soma = 0;

            for (int i = 0; i < 10; i++) soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];
            resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            digito = digito + resto.ToString();
            return cpf.EndsWith(digito);
        }



    }
    
}

