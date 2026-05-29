namespace ChaosKupidon.Server.Models;

public class Person
{
    public string ConnectionId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Age { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsWaitingForConfirmation { get; set; } = false;
    public HashSet<string> BlockedUsernames { get; set; } = new();
}