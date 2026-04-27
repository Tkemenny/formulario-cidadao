using static Formulario_Cidadao.Models.Cidadao;
using Microsoft.AspNetCore.Mvc;
using Formulario_Cidadao.Models;

var builder = WebApplication.CreateBuilder(args);

//Injeções de Dependência
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}



app.MapPost("/api/cidadaos/analisar", ([FromBody] CidadaoRequest dto) =>
{
    try
    {
        var cidadao = new Cidadao(dto.Nome, dto.Cpf, dto.DataNascimento);

        cidadao.AnaliseCadastro();

        //A resposta que o servidor vai devolver
        return Results.Ok(new
        {
            Mensagem = "Cadastro analisado com sucesso!",
            IdCidadao = cidadao.Id,
            StatusFinal = cidadao.Status.ToString()
        });
    }

    //Erro 400 (Bad Request - Data Errada ou Dados em Branco)
    catch (ArgumentException ex)
    {        
        return Results.BadRequest(new {Erro = ex.Message });
    }
    //Erro 422 (Unprocessable Entity - Os dados vieram certo, mas era menor de 18Anos)
    catch (InvalidOperationException ex)
    {
        return Results.UnprocessableEntity(new { Erro = ex.Message });
    
    }
    //Erro 500 (Internal Server Erro - Erro na comunicação com o Servidor)
    catch (Exception ex)
    {
        return Results.Problem(" Ocorreu um erro interno ao processar a solicitação");    

    }

});

app.Run();

public record CidadaoRequest(string Nome, string Cpf, DateTime DataNascimento);








