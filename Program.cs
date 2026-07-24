using APP_TO_DO.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios MVC y API
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Servicios del proyecto
builder.Services.AddScoped<RegistroUsuarioService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<RecordatorioService>();

var app = builder.Build();

// Configuración para errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Ruta principal de la aplicación
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Controladores de API
app.MapControllers();

app.Run();