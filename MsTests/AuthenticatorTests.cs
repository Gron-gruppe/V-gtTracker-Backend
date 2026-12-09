using Backend_Classes.Repositories;
using Backend_Classes.Models;
using Backend_Classes.Interfaces;

namespace MsTests;

[TestClass]
public class AuthenticatorTests
{
    [TestMethod]
    [DataRow("jad@gmail.com","23")]
    public void Authenticate_succes(string email, string password)
    {
        IUserRepository repo = new UserRepository();
        Authenticator authenticator = new Authenticator(repo);
       
        bool result =authenticator.Authenticate(email, password);

        Assert.IsTrue(result);
    }
}
