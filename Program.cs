using Microsoft.EntityFrameworkCore;
using apiTarefas.Data;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapPost("/tarefa", async (CreateTarefaRequest req ,AppDbContext context)=>
{
  
    if(string.IsNullOrWhiteSpace(req.Titulo))
    {
        return Results.BadRequest("O título da tarefa não pode estar vazio");
    }
    if(string.IsNullOrWhiteSpace(req.Descricao))
    {
        return Results.BadRequest("A descrição da tarefa não pode estar vazia");
    }
    if(string.IsNullOrWhiteSpace(req.Prioridade))
    {
        return Results.BadRequest("A prioridade da tarefa não pode estar vazia");
    }
      var reqPrioridade = req.Prioridade.ToLower();
if(reqPrioridade !="baixa"&& reqPrioridade != "media"&& reqPrioridade !="alta")
    {
        return Results.BadRequest("Opção invalida! Escolha entre baixa, media, alta");
    }
  var tarefa = new Tarefa
  {
      
      Titulo = req.Titulo,
      Descricao = req.Descricao,
      Prioridade = reqPrioridade,
      Concluida = false,
      DataCriacao = DateTime.Now
  };
     context.Tarefas.Add(tarefa);
     await context.SaveChangesAsync();
     return Results.Created($"/tarefas/{tarefa.Id}",tarefa);
});
app.MapGet("/tarefas/{id:int}", async (int id,AppDbContext context) =>
{

    if (id <= 0)
    {
        return Results.BadRequest("Id inválido. Informa um id válido maior que zero.");
    }
       var tarefa = await context.Tarefas.FindAsync(id);

    if(tarefa is null)
    {
        return Results.NotFound("Não existe uma tarefa com esse id");
    }
    return Results.Ok(tarefa);
});
app.MapGet("/tarefas",async (AppDbContext context)=>
{ 
    var tarefasOrdenadas = await context.Tarefas.OrderByDescending(t=>t.DataCriacao).ToListAsync();
    return Results.Ok(tarefasOrdenadas);
});
app.MapGet("/tarefas/pendentes",async (AppDbContext context)=>
{
    var tarefasAFinalizar = await context.Tarefas.Where(t=>t.Concluida==false)
    .OrderByDescending(t=>t.DataCriacao).ToListAsync();
    return Results.Ok(tarefasAFinalizar);
});
app.MapPut("/tarefas/{id:int}",async (int id,UpdateTarefaRequest req,AppDbContext context)=>
{
   if ( id <=0)
    {
        return Results.BadRequest("Id inválido.Informe um id válido maior que zero.");
    }
    var tarefa = await context.Tarefas.FindAsync(id);
   if(tarefa is null)
    {
        return Results.NotFound("Não existe uma tarefa com esse id");
    }
   if(string.IsNullOrWhiteSpace(req.Titulo))
    {
        return Results.BadRequest("O titulo da tarefa não pode estar vazio");
    }
   if (string.IsNullOrWhiteSpace(req.Descricao))
    {
        return Results.BadRequest("A descrição da tarefa não pode estar vazia");
    }
   if(string.IsNullOrWhiteSpace(req.Prioridade))
    {
        return Results.BadRequest("A prioridade da tarefa não pode estar vazia");
    } 
    var reqPrioridade = req.Prioridade.ToLower();
   if(reqPrioridade !="baixa"&& reqPrioridade != "media"&& reqPrioridade !="alta")
    {
        return Results.BadRequest("Opção invalida!Escolha entre baixa, media, alta");
    }
    tarefa.Titulo= req.Titulo;
    tarefa.Descricao= req.Descricao;
    tarefa.Prioridade= reqPrioridade;
    tarefa.Concluida= req.Concluida;
    
    await context.SaveChangesAsync();
    return Results.NoContent();
});
app.MapDelete("/tarefas/{id:int}",async (int id,AppDbContext context)=>
{
    if(id <= 0)
    {
        return Results.BadRequest("Id inválido.Informe um id válido maior que zero.");
    }
    var deletarTarefa = await context.Tarefas.FindAsync(id);
    if(deletarTarefa is null)
    {
        return Results.NotFound("Não existe uma tarefa com esse id");
    }
    context.Remove(deletarTarefa);
    await context.SaveChangesAsync();
    return Results.NoContent();
});
app.Run();
public class Tarefa
{
    public int Id{get;set;}
    public  string  Titulo{get;set;}="";
    public  string Descricao {get;set;}="";
    public string Prioridade {get;set;}="";
    public bool Concluida {get;set;}=false;    
    public DateTime DataCriacao {get;set;}
}
public record CreateTarefaRequest( string Titulo, string Descricao,string Prioridade);
public record UpdateTarefaRequest( string Titulo, string Descricao, string Prioridade, bool Concluida);

/*Próximo passo natural

Agora que o POST /tarefa está pronto, o “pacote CRUD júnior” pede:

GET /tarefas → listar todas

GET /tarefas/{id} → buscar uma tarefa específica

PUT /tarefas/{id} → atualizar

DELETE /tarefas/{id} → remover*/