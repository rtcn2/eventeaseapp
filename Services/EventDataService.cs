using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using EventEaseApp.Models;
using Microsoft.JSInterop;

namespace EventEaseApp.Services
{
    // Persist events to browser localStorage via JSInterop (suitable for Blazor WebAssembly)
    public class EventDataService
    {
        private const string StorageKey = "eventease_events";
        private readonly IJSRuntime _js;

        public EventDataService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task<List<Event>> LoadEventsAsync()
        {
            try
            {
                var json = await _js.InvokeAsync<string>("localStorage.getItem", StorageKey);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Event>();
                return JsonSerializer.Deserialize<List<Event>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Event>();
            }
            catch
            {
                return new List<Event>();
            }
        }

        public async Task SaveEventsAsync(List<Event> events)
        {
            var json = JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true });
            await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
        }
    }
}
