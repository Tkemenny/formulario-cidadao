using Formulario_Cidadao.Models;
using Formulario_Cidadao.DTOs;


namespace Formulario_Cidadao.Services
{
    public interface ICidadaoService
    {
        Task<CidadaoResponse> ProcessarCadastroAsync(CidadaoRequest request);
    }

    //Injetar o ICidadaoRepository e o IViaCepService
    public class CidadaoService : ICidadaoService
    {

        //Busca ViaCep
        //Mock de endereço fictício temporário
        public async Task<CidadaoResponse> ProcessarCadastroAsync(CidadaoRequest request)
        {
            var enderecoFicticio = new Endereco(request.Cep, "Rua", "Bairro", "Cidade", "Uf");

            var cidadao = new Cidadao(
                request.Nome,
                request.Cpf,
                request.DataNascimento,
                request.Nis,
                request.RendaFamiliarTotal,
                request.QtdMenbrosFamilia,
                enderecoFicticio
            );

            //Executar Regra de Negócio
            cidadao.AnaliseCadastro();

            //repository.SalvarAsync(cidadao)

            //Retorno do DTO de resposta
            return new CidadaoResponse(
                cidadao.Id,
                "Cadastro Analisado e APROVADO no programa social!",
                cidadao.Status.ToString()
            );

        }



    }

        
        

    
}
