using ChaosKupidon.Server.Models;
using Microsoft.AspNetCore.SignalR;
using System.Security.Cryptography;
using ChaosKupidon.Server.Hubs;

namespace ChaosKupidon.Server.Services;

public class CupidService
{
    private readonly List<Person> _people = new();
    private readonly IHubContext<CupidHub> _hubContext;
    private readonly Timer _timer;
    private readonly Lock _lock = new();

    private static readonly string[] LoveMessages =
    [
        "Radujem se našem susretu!",
        "Zelim da se upoznamo.",
        "Nisam zainteresovan/a za upoznavanje."
    ];

    public CupidService(IHubContext<CupidHub> hubContext)
    {
        _hubContext = hubContext;
        // fires every 60s, starts after 60s
        // for TESTING shorter interval
        _timer = new Timer(SendLetters, null, TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(20));
    }

    public (bool success, string error) RegisterPerson(Person person)
    {
        lock (_lock)
        {
            if (_people.Any(p => p.Username == person.Username))
                return (false, $"Username '{person.Username}' is already taken.");

            _people.Add(person);
            return (true, string.Empty);
        }
    }

    public void RemovePerson(string connectionId)
    {
        lock (_lock)
        {
            _people.RemoveAll(p => p.ConnectionId == connectionId);
        }
    }

    public bool BlockUser(string requesterUsername, string targetUsername)
    {
        lock (_lock)
        {
            var person = _people.FirstOrDefault(p => p.Username == requesterUsername);
            if (person == null) return false;
            person.BlockedUsernames.Add(targetUsername);
            return true;
        }
    }

    public bool ConfirmReceived(string connectionId)
    {
        lock (_lock)
        {
            var person = _people.FirstOrDefault(p => p.ConnectionId == connectionId);
            if (person == null) return false;
            person.IsWaitingForConfirmation = false;
            return true;
        }
    }

    private void SendLetters(object? state)
    {
        lock (_lock)
        {
            foreach (var recipient in _people)
            {
                // skip if still waiting for confirmation of previous letter
                if (recipient.IsWaitingForConfirmation) continue;

                var best = FindBestMatch(recipient);
                if (best == null) continue;

                var message = LoveMessages[RandomNumberGenerator.GetInt32(LoveMessages.Length)];
                bool isRejection = message == "Nisam zainteresovan/a za upoznavanje.";

                recipient.IsWaitingForConfirmation = true;

                _ = _hubContext.Clients.Client(recipient.ConnectionId).SendAsync(
                    "ReceiveLetter",
                    best.Username,
                    best.City,
                    best.Age,
                    isRejection ? null : best.PhoneNumber, // hide phone on rejection
                    message
                );
            }
        }
    }

    private Person? FindBestMatch(Person recipient)
    {
        var candidates = _people
            .Where(p =>
                p.Username != recipient.Username &&
                !recipient.BlockedUsernames.Contains(p.Username))
            .ToList();

        if (candidates.Count == 0) return null;

        Person? best = null;
        int bestScore = -1;

        foreach (var candidate in candidates)
        {
            int score = 0;

            if (candidate.City.Equals(recipient.City, StringComparison.OrdinalIgnoreCase))
                score += 30;

            if (Math.Abs(candidate.Age - recipient.Age) <= 2)
                score += 20;

            // RNGCryptoServiceProvider replacement (.NET 6+)
            score += RandomNumberGenerator.GetInt32(0, 101);

            if (score > bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }

        return best;
    }
}