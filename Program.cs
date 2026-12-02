var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(secenekler =>
{
    secenekler.AddPolicy("BenimKurallarim",
    kural=>
    {
        kural.AllowAnyOrigin()
             .AllowAnyMethod()
             .AllowAnyHeader();
    });
} );

builder.Services.AddControllers();

builder.Services.AddHttpClient(); 

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors("BenimKurallarim");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
