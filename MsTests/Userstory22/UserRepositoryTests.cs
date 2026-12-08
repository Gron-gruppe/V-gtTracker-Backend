using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Backend_Classes.Repositories;

namespace MsTests;

[DoNotParallelize]
[TestClass]
public class UserRepositorytests
{
    [TestMethod]
    [DataRow(0, "testname", "testemail", "testpassword")]
    public void CreateUser_Succes(int id, string name, string email, string password)
    {
        IUserRepository userRepository = new UserRepository();

        User newUser = userRepository.Create(new User(id, name, email, password));
        userRepository.Delete(newUser.Id);

        Assert.AreNotEqual(id, newUser.Id);
    }

    [TestMethod]
    [DataRow("testpassword")]
    public void HashPassword_Succes(string password) 
    {
        IUserRepository userRepository = new UserRepository();
        
        string hashedPassword = userRepository.hashPassword(password);

        Assert.AreNotEqual(hashedPassword, password);
     
    }

    [TestMethod]
    [DataRow(0, "testname", "testemail", "testpassword", "testemail2","testpassword2", "User with name already exists")]
    public void CreateUser_UsernameException(int id, string name, string email, string password, string email2, string password2,string expectedResult)
    {
        IUserRepository userRepository = new UserRepository();
        User user = userRepository.Create(new User(id,name, email, password));
        string result = "wrong result";

        try
        {
            userRepository.Create(new User(id, name, email2, password2));
        }
        catch (Exception ex) 
        { 
            result = ex.Message;
        }
        userRepository.Delete(user.Id);

        Assert.AreEqual(expectedResult, result); 
    }

    [TestMethod]
    [DataRow(0, "testname", "testemail", "testpassword","username2","testpassword2", "User with email already exists")]
    public void CreateUser_EmailException(int id, string name, string email, string password, string name2, string password2, string expectedResult)
    {
        IUserRepository userRepository = new UserRepository();
        User user = userRepository.Create(new User(id, name, email, password));
        string result = "wrong result";

        try
        {
            userRepository.Create(new User(id, name2, email, password2));
        }
        catch (Exception ex)
        {
            result = ex.Message;
        }
        userRepository.Delete(user.Id);

        Assert.AreEqual(expectedResult, result);
    }


    [TestMethod]
    [DataRow(0, "test", "test", "test")]
    public void DeleteUser_Succes(int id, string name, string email, string password)
    {
        IUserRepository userRepository = new UserRepository();
        User newUser = userRepository.Create(new User(id, name, email, password));

        bool deleted = userRepository.Delete(newUser.Id);

        Assert.IsTrue(deleted);

    }

    [TestMethod]
    [DataRow(0)]
    public void DeleteUser_WrongID_Fail(int id)
    {
        IUserRepository userRepository = new UserRepository();

        bool deleted = userRepository.Delete(id);


        Assert.IsFalse(deleted);
    }

    [TestMethod]
    [DataRow(0, "test", "test", "test", "changedName", "changedEmail", "changedPassword")]
    public void UpdateUser_Succes(int id, string name, string email, string password, string updatedName, string updatedEmail, string updatedPassword)
    {
        IUserRepository userRepository = new UserRepository();
        User user = userRepository.Create(new User(id, name, email, password));
        User updatedUser = new User(user.Id, updatedName, updatedEmail, updatedPassword);

        User newUser = userRepository.Update(updatedUser);
        userRepository.Delete(newUser.Id);

        Assert.AreEqual(newUser.Id, updatedUser.Id);
        Assert.AreEqual(newUser.Name, updatedUser.Name);
        Assert.AreEqual(newUser.Email, updatedUser.Email);
        Assert.AreEqual(newUser.Password, updatedUser.Password);
    }

    [TestMethod]
    [DataRow(0, "test", "test", "test", "User with id does not exist")]
    public void Update_NonExistingUser_Fail(int id, string name, string email, string password, string expectedMessage)
    {
        IUserRepository userRepository = new UserRepository();
        User nonExistingUser = new User(id, name, email, password);
        string result = "wrong result";

        try
        {
            userRepository.Update(nonExistingUser);
        }
        catch (Exception ex)
        {

            result = ex.Message;
        }

        Assert.AreEqual(expectedMessage, result);
    }

    [TestMethod]
    [DataRow(0, "test", "testemail", "test", "testemail2", "test2", "test2", "User with email already exists")]
    public void Update_UserWithEmailAlreadyExist_Fail(int id, string name, string email, string password, string name2, string email2, string password2, string expectedMessage)
    {
        IUserRepository userRepository = new UserRepository();
        User user = userRepository.Create(new User(id, name, email, password));
        User user2 = userRepository.Create(new User(id, name2, email2, password2));
        string result = "wrong result";



        try
        {
            userRepository.Update(new User(user2.Id, name2, email, password2));
        }
        catch (Exception ex)
        {

            result = ex.Message;
        }
        userRepository.Delete(user.Id);
        userRepository.Delete(user2.Id);

        Assert.AreEqual(expectedMessage, result);
    }

    [TestMethod]
    [DataRow(0, "test", "testemail", "test", "testemail2", "test2", "test2", "User with name already exists")]
    public void Update_UserWithNameAlreadyExist_Fail(int id, string name, string email, string password, string name2, string email2, string password2, string expectedMessage)
    {
        IUserRepository userRepository = new UserRepository();
        User user = userRepository.Create(new User(id, name, email, password));
        User user2 = userRepository.Create(new User(id, name2, email2, password2));
        string result = "wrong result";



        try
        {
            userRepository.Update(new User(user2.Id, name, email2, password2));
        }
        catch (Exception ex)
        {

            result = ex.Message;
        }
        userRepository.Delete(user.Id);
        userRepository.Delete(user2.Id);

        Assert.AreEqual(expectedMessage, result);
    }

    [TestMethod]
    [DataRow(0, "test", "test", "test")]
    public void GetUserByEmail_Succes(int id, string name, string email, string password)
    {
        IUserRepository userRepository = new UserRepository();
        User user = userRepository.Create(new User(id, name, email, password));

        User userByEmail = userRepository.GetUserByEmail(email);
        userRepository.Delete(user.Id);

        Assert.AreEqual(user.Id, userByEmail.Id);
    }


    [TestMethod]
    public void GetAll_Succes()
    {
        IUserRepository userRepository = new UserRepository();

        IEnumerable<User> users = userRepository.GetAllUsers();

        Assert.IsNotEmpty(users);
    }
}
