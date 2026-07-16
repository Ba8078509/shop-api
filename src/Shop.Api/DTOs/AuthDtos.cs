namespace Shop.Api.DTOs;

// record — короткий immutable класс для данных запроса/ответа
public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, string Email, string Role);
public record MeResponse(string Email, string Role);