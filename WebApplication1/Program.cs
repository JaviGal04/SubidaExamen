var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Servicios
builder.Services.AddCors(options =>
{
	options.AddPolicy("PermitirApi", policy =>
	{
		policy.AllowAnyOrigin()   // Permite cualquier origen
			  .AllowAnyMethod()   // Permite GET, POST, PUT, DELETE, etc.
			  .AllowAnyHeader();  // Permite cualquier encabezado (Content-Type, etc.)
	});
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Configuración del Pipeline (EL ORDEN IMPORTA)
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
	app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseRouting(); // Primero Routing

app.UseCors("PermitirApi"); // Segundo CORS (Entre Routing y Authorization)

app.UseAuthorization(); // Tercero Authorization

app.MapControllers();

app.Run();