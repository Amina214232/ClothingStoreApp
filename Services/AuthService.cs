using System;
using ClotchingStoreApp.Data;
using ClotchingStoreApp.Models;

namespace ClotchingStoreApp.Services;

public class AuthService
{
    private readonly UserRepository _userRepo;
    private int _failedAttempts;
    private DateTime? _blockedUntil;

    public AuthService(UserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public User Login(string login, string password)
    {
        if (_blockedUntil.HasValue && DateTime.Now < _blockedUntil.Value)
            throw new InvalidOperationException($"Вход временно заблокирован до {_blockedUntil.Value:HH:mm:ss}.");

        var user = _userRepo.FindByLogin(login);
        if (user == null || !PasswordHasher.Verify(password, user.PasswordSalt, user.PasswordHash))
        {
            RegisterFailure(login, "Неверный логин или пароль");
            throw new InvalidOperationException("Неверный логин или пароль.");
        }

        if (!user.IsActive)
        {
            RegisterFailure(login, "Учётная запись отключена");
            throw new InvalidOperationException("Учётная запись отключена.");
        }

        _failedAttempts = 0;
        _blockedUntil = null;
        _userRepo.AddLoginAttempt(login, true, "Успешный вход");
        return user;
    }

    private void RegisterFailure(string login, string message)
    {
        _failedAttempts++;
        _userRepo.AddLoginAttempt(login, false, message);
        if (_failedAttempts >= 3)
        {
            _blockedUntil = DateTime.Now.AddSeconds(30);
            _failedAttempts = 0;
        }
    }
}