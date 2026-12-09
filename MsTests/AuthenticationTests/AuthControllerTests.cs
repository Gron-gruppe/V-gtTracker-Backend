using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using VægtTracker___Backend.Controllers;

namespace MsTests;

[TestClass]
public class AuthControllerTests
{
    [TestMethod]
    [DataRow("jad@gmail.com","23", "YourSuperSecretKeyThatsAtleast32CharactersLong!", "https://localhost:5109", "https://localhost:5109")]
    public void Login_Succes(string email,string password,string jwtKey,string issuer, string audience)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = jwtKey,
                ["Jwt:Issuer"] = issuer,
                ["Jwt:Audience"] = audience
            })
            .Build();
        IUserRepository userRepository = new UserRepository();
        Authenticator authenticator = new Authenticator(userRepository);
        AuthController authController = new AuthController(configuration,userRepository,authenticator);

       var result = authController.Login(new LoginRequest { Email = email, Password = password });

        Assert.IsInstanceOfType<OkObjectResult>(result);
        
    }

    [TestMethod]
    [DataRow("jad@gmail.com", "wrong password", "YourSuperSecretKeyThatsAtleast32CharactersLong!", "https://localhost:5109", "https://localhost:5109")]
    public void Login_Failed(string email, string password, string jwtKey, string issuer, string audience)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = jwtKey,
                ["Jwt:Issuer"] = issuer,
                ["Jwt:Audience"] = audience
            })
            .Build();
        IUserRepository userRepository = new UserRepository();
        Authenticator authenticator = new Authenticator(userRepository);
        AuthController authController = new AuthController(configuration, userRepository, authenticator);

        var result = authController.Login(new LoginRequest { Email = email, Password = password });

        Assert.IsInstanceOfType<UnauthorizedObjectResult>(result);

    }
}
