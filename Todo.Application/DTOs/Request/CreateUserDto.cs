namespace Todo.Application.DTOs.Request;

public record CreateUserDto(string Email, string FullName, string Password); // validation attributes can be added here as needed, e.g., [Required], [EmailAddress], etc.
