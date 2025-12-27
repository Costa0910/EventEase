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
}