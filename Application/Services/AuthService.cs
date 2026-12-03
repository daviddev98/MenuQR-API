using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Domain.Entities;
using MenuQr.Api.Domain.Events;
using MenuQr.Api.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace MenuQr.Api.Application.Services;

public sealed class AuthService(
    IUserRepository users,
    IJwtTokenService jwtService,
    IPasswordHasher<User> passwordHasher,
    IDomainEventDispatcher events) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await users.GetByEmailAsync(normalizedEmail, ct) is not null)
        {
            throw new ConflictException("Ya existe una cuenta registrada con ese correo.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        var created = await users.CreateAsync(user, ct);
        await events.DispatchAsync(
            new UserRegisteredEvent(created.Id, created.Email, created.FullName, DateTimeOffset.UtcNow),
            ct);

        var (token, expiresAt) = jwtService.GenerateToken(created);
        return new AuthResponse(token, expiresAt, created.ToDto());
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByEmailAsync(request.Email, ct);
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        var (token, expiresAt) = jwtService.GenerateToken(user);
        return new AuthResponse(token, expiresAt, user.ToDto());
    }

    public async Task<UserProfileResponse> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("Usuario no encontrado.");
        return user.ToDto();
    }
}
