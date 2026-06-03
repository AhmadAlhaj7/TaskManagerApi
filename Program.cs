var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/tasks", (TaskService taskService) =>
{
    return taskService.GetAll();
    });

app.MapPost("/tasks", (TaskService taskService, string title) =>
{
    var task = taskService.Add(title);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPut("/tasks/{id}/complete", (int id, TaskService taskService) =>
{
    var success = taskService.Complete(id);

    if (!success)
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});
app.Run();

