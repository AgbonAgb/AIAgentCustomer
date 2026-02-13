using AIAgentCustomer.Accounts;
using AIAgentCustomer.Data;
using AIAgentCustomer.Services.Interfaces;
using AIAgentCustomer.Services.Repository;
using AIAgentCustomer.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);



var conn = builder.Configuration.GetConnectionString("DefaultConn");
//Bind SQL
builder.Services.AddDbContext<ApplicationDbContext>(options=>options.UseSqlServer(conn));
// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddIdentity<UserRegistration, UserRoles>(otp =>
{
    otp.SignIn.RequireConfirmedAccount = true;
    // otp.SignIn.RequireConfirmedAccount = true;
    // otp.SignIn.RequireConfirmedEmail = true;
    otp.Password.RequireNonAlphanumeric = false;
    otp.Password.RequiredLength = 6;
    otp.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultEmailProvider;
    otp.Tokens.EmailConfirmationTokenProvider = TokenOptions.DefaultEmailProvider;
}

)//IdentityUser allow creation of uers
    .AddRoleManager<RoleManager<UserRoles>>()
    .AddUserManager<UserManager<UserRegistration>>()
    .AddSignInManager<SignInManager<UserRegistration>>()//this is to allow sign-n
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<ApplicationDbContext>();

//.AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.Services.AddDocSwagger();
//builder.Services.AddSwaggerGen(swagger =>
//{

//    // To Enable authorization using Swagger (JWT)    
//    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
//    {
//        Name = "Authorization",
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer",
//        BearerFormat = "JWT",
//        In = ParameterLocation.Header,
//        Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\"",
//    });
//    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
//                {
//                    {
//                          new OpenApiSecurityScheme
//                            {
//                                Reference = new OpenApiReference
//                                {
//                                    Type = ReferenceType.SecurityScheme,
//                                    Id = "Bearer"
//                                }
//                            },
//                            new string[] {}

//                    }
//                });
//    //var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.XML";
//    //var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//    //swagger.IncludeXmlComments(xmlPath);

//});
//builder.Services.AddDocSwagger();  // Swagger Configuration


//Inject Services
builder.Services.AddScoped<IUsers, UsersRepo>();
builder.Services.AddScoped<IPurchaseOrder, PurchaseOrderRepo>();
builder.Services.AddScoped<IProducts, ProductsRepo>();


//Inject Auto mapper
builder.Services.AddAutoMapper(typeof(Automapperhelper));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CRM"));
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CRM"));
}
// Configure the HTTP request pipeline.

//app.UseAuthorization();

app.MapControllers();


IServiceProvider serviceProvider = builder.Services.BuildServiceProvider();
CreateDafaultUserRoles(serviceProvider).Wait();
async Task CreateDafaultUserRoles(IServiceProvider serviceProvider)
{
    var RoleManager = serviceProvider.GetRequiredService<RoleManager<UserRoles>>();
    var UserManager = serviceProvider.GetRequiredService<UserManager<UserRegistration>>();

    //var user = new User() { Email = "admin@gmail.com", UserName = "admin" };

    var user = new UserRegistration
    {
        FirstName = "Godwin",
        LastName = "Agbon",
        Email = "agbonwinn1@yahoo.com",
        UserId ="US0001",
        NormalizedEmail = "AGBONWINN1@YAHOO.COM",
        UserName = "Godwin",
        NormalizedUserName = "GODWIN",
        Phone = "07034539975",        
        EmailConfirmed = true,
        PhoneNumberConfirmed = true,
        SecurityStamp = Guid.NewGuid().ToString("D"),
        //UserType = "Admin",
        UserRole = "Admin"//Qrcode officer
                          // LinkName ="None"

    };
    var result = await UserManager.CreateAsync(user, "Pa$$word123");
    IdentityResult result2;
    //Check if role exist, else create role and add user
    var roleCheck = await RoleManager.RoleExistsAsync(user.UserRole);
    var role = new UserRoles();
    role.Name = user.UserRole;// "Admin";
    if (!roleCheck)
    {
        //create the roles and seed them to the database  
        //await RoleManager.CreateAsync(role.RoleName);
        result2 = await RoleManager.CreateAsync(role);
    }
    await UserManager.AddToRoleAsync(user, user.UserRole);
}
app.Run();


