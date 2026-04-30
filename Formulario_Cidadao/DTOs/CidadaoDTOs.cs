namespace Formulario_Cidadao.DTOs
{
    // O que vai Receber do Front-end
    public record CidadaoRequest(
        string Nome,
        String Cpf,
        DateTime DataNascimento,
        string Nis,
        decimal RendaFamiliarTotal,
        int QtdMenbrosFamilia,
        string Cep
        );

    // O que vai Enviar para Front-end
    public record CidadaoResponse(
        Guid IdCidadao,
        string Mensagem,
        string StatusFinal
        );

}
