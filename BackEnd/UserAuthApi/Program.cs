using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);


 //    <<<Database Setup>>>>
 //    <<This connects your app to the local MongoDB Community Edition>>
var mongoSettings = builder.Configuration.GetSection("MongoDatabaseSettings");
builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoSettings["ConnectionString"]));
builder.Services.AddScoped(sp =>
{
    var client = sp.GetRequiredService<MongoClient>();
    return client.GetDatabase(mongoSettings["DatabaseName"]);
});


//<<SUMMARY>>
//<<Authentication Setup>>

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"]
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers(); // Enable the use of Controller files.
builder.Services.AddOpenApi();

var app = builder.Build();

//<<<SUMMARY>>>
//?<<<The pipeline and Order MATTERS!>>>

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//These two Must be in this order: Check who they are -> then what they can do
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();



