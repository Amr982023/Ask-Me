namespace AskMe.Application.DTOs.Request;

public record BlockIpRequest(string IpAddress, string? Reason);
