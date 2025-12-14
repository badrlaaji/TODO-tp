using TODO_tp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDistributedMemoryCache(); // ? Nécessaire pour les sessions
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // ? Durée de la session
    options.Cookie.HttpOnly = true; // ? Sécurité
    options.Cookie.IsEssential = true; // ? GDPR
    options.Cookie.Name = "MonApp.SessionID"; // ? Nom du cookie
});
builder.Services.AddControllersWithViews();
//Injection de Dependance

builder.Services.AddSession();
builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();

//Possibliter qu'une classe B peut utiliser l instace d'une classe A sans l instancier

var app = builder.Build();
//Middleware


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();//verifie la presence de cookie de session ID dans la requete
//Si exist --> recuperer la session
//Sinon cree une nouvelle session

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todo}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
