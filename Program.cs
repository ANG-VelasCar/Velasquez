var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return "API Sistema de Gestion funcionando";
});

app.MapGet("/api/productos", () =>
{
    return Results.Ok(new[]
    {
        new
        {
            id = "18956784",
            nombre = "Mojito Clásico",
            precio = 8.50,
            ingredientes = "Ron blanco, Menta, Lima, Azúcar, Agua con gas",
            stock = 50
        },
        new
        {
            id = "59897845",
            nombre = "Margarita",
            precio = 9.00,
            ingredientes = "Tequila, Triple sec, Zumo de lima, Sal",
            stock = 35
        },
        new
        {
            id = "56895978",
            nombre = "Piña Colada",
            precio = 8.00,
            ingredientes = "Ron blanco, Crema de coco, Zumo de piña",
            stock = 40
        },
        new
        {
            id = "59788926",
            nombre = "Old Fashioned",
            precio = 11.00,
            ingredientes = "Bourbon, Angostura, Terrón de azúcar, Piel de naranja",
            stock = 20
        },
        new
        {
            id = "59785689",
            nombre = "Gin Tonic Premium",
            precio = 10.50,
            ingredientes = "Ginebra, Tónica, Baya de enebro, Rodaja de pepino",
            stock = 45
        },
        new
        {
            id = "48785936",
            nombre = "Pisco Sour",
            precio = 9.50,
            ingredientes = "Pisco, Zumo de limón, Jarabe de goma, Clara de huevo, Amargo de angostura",
            stock = 30
        },
        new
        {
            id = "15487859",
            nombre = "Daiquiri de Fresa",
            precio = 8.50,
            ingredientes = "Ron blanco, Fresas frescas, Zumo de lima, Jarabe simple",
            stock = 25
        },
        new
        {
            id = "45785926",
            nombre = "Cerveza Artesanal IPA",
            precio = 5.00,
            ingredientes = "Agua, Malta de cebada, Lúpulo, Levadura",
            stock = 100
        },
        new
        {
            id = "59782635",
            nombre = "Espresso Martini",
            precio = 10.00,
            ingredientes = "Vodka, Licor de café, Café espresso, Jarabe de azúcar",
            stock = 18
        },
        new
        {
            id = "15485926",
            nombre = "Sangría de la Casa",
            precio = 7.00,
            ingredientes = "Vino tinto, Fanta de naranja, Manzana, Melocotón, Canela",
            stock = 60
        }
    });
});

app.Run();