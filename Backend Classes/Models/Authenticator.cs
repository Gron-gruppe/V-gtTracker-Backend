using Backend_Classes.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Models;

public class Authenticator
{
    private IUserRepository _userRepository;
    
    public Authenticator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Authenticate(string email, string password)
    {
        User? user = _userRepository.GetAllUsers().FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            return false; // User not found
        }
        // Hash the provided password with the same salt used for the stored password
        return user.Password == _userRepository.hashPassword(password);
    }
}
