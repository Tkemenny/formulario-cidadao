using Formulario_Cidadao.Services;
using static Formulario_Cidadao.Services.CidadaoService;

var builder = WebApplication.CreateBuilder(args);

//Configurações de API e Controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

//Injeção de Dependência
//Quando o .Net pedir a Interface, entregue a classe
builder.Services.AddScoped<ICidadaoService, CidadaoService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

//mapeia o CidadaoController
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();







