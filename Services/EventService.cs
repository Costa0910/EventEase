using EventEase.Models;

namespace EventEase.Services;

using System.Net.Http.Json;

public class EventService(LocalStorageService storage, HttpClient http)
{
    private const string Key = "eventease_events";

    public async Task<List<EventModel>> GetEventsAsync()
    {
        // 1. Try LocalStorage first
        var events = await storage.GetItemAsync<List<EventModel>>(Key);

        // 2. If empty, seed from JSON
        if (events == null || !events.Any())
        {
            events = await http.GetFromJsonAsync<List<EventModel>>("sample-data/events.json");
            await storage.SetItemAsync(Key, events);
        }
        
        return events ?? [];
    }

    public async Task<EventModel?> GetEventByIdAsync(int id)
    {
        var events = await GetEventsAsync();
        return events.FirstOrDefault(e => e.Id == id);
    }
    
    // Create or Update an event
    public async Task SaveEventAsync(EventModel evt)
    {
        var events = await GetEventsAsync();

        if (evt.Id == 0)
        {
            var newId = events.Count != 0 ? events.Max(e => e.Id) + 1 : 1;
            evt.Id = newId;
            events.Add(evt);
        }
        else
        {
            // Update: Find and replace
            var existing = events.FirstOrDefault(e => e.Id == evt.Id);
            if (existing != null)
            {
                events.Remove(existing);
                events.Add(evt);
            }
        }

        await storage.SetItemAsync(Key, events);
    }

    // Delete an event
    public async Task DeleteEventAsync(int id)
    {
        var events = await GetEventsAsync();
        var evt = events.FirstOrDefault(e => e.Id == id);
        if (evt != null)
        {
            events.Remove(evt);
            await storage.SetItemAsync(Key, events);
        }
    }
}