using ChaosKupidon.Server.Models;
using ChaosKupidon.Server.Services;
using Microsoft.AspNetCore.SignalR;

namespace ChaosKupidon.Server.Hubs;

public class CupidHub : Hub
{
    private readonly CupidService _cupidService;

    public CupidHub(CupidService cupidService)
    {
        _cupidService = cupidService;
    }

    // Called by client when registering
    public async Task InitSinglePerson(string username, string city, int age, string phoneNumber)
    {
        var person = new Person
        {
            ConnectionId = Context.ConnectionId,
            Username = username,
            City = city,
            Age = age,
            PhoneNumber = phoneNumber
        };

        var (success, error) = _cupidService.RegisterPerson(person);

        if (!success)
            await Clients.Caller.SendAsync("RegistrationFailed", error);
        else
            await Clients.Caller.SendAsync("RegistrationSuccess", username);
    }

    // Called by client after reading a letter
    public Task ConfirmReceived()
    {
        _cupidService.ConfirmReceived(Context.ConnectionId);
        return Task.CompletedTask;
    }

    // Called by client with "/block username"
    public async Task BlockUser(string requesterUsername, string targetUsername)
    {
        bool ok = _cupidService.BlockUser(requesterUsername, targetUsername);
        await Clients.Caller.SendAsync("BlockResult", targetUsername, ok);
    }

    // Clean up when client disconnects
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        _cupidService.RemovePerson(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
}