using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChemApp;

public class SupabaseService
{
    private readonly HttpClient _http;

    private string? _accessToken;
    private string? _refreshToken;
    public bool IsAuthenticated => !string.IsNullOrEmpty(_accessToken);
    public string? CurrentUser { get; private set; }

    public SupabaseService()
    {
        _http = new HttpClient { BaseAddress = new Uri(SupabaseConfig.Url) };
        _http.DefaultRequestHeaders.Add("apikey", SupabaseConfig.AnonKey);
        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {SupabaseConfig.AnonKey}");
    }

    // ── Auth ─────────────────────────────────────────────────────────────

    public async Task<bool> SignInAsync(string email, string password)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/auth/v1/token?grant_type=password");
            request.Content = JsonContent.Create(new { email, password });
            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return false;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var accessToken = root.GetProperty("access_token").GetString();
            var refreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;
            if (string.IsNullOrEmpty(accessToken)) return false;

            SetSession(accessToken, refreshToken);
            await SecureStorage.SetAsync("access_token", accessToken);
            if (refreshToken != null) await SecureStorage.SetAsync("refresh_token", refreshToken);

            // Derive display username from email (strip @chemapp.local suffix)
            if (email.EndsWith("@chemapp.local"))
                CurrentUser = email[..email.IndexOf('@')];
            else
                CurrentUser = email;
            await SecureStorage.SetAsync("current_user", CurrentUser);

            return true;
        }
        catch { return false; }
    }

    public async Task<(bool Success, string Message)> SignUpAsync(string email, string password)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/auth/v1/signup");
            request.Content = JsonContent.Create(new { email, password });
            var response = await _http.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return (true, "Account created. You can now sign in.");

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var msg = doc.RootElement.TryGetProperty("msg", out var m) ? m.GetString() : null;
            return (false, msg ?? "Sign up failed.");
        }
        catch { return (false, "Sign up failed."); }
    }

    public async Task<bool> RestoreSessionAsync()
    {
        try
        {
            CurrentUser = await SecureStorage.GetAsync("current_user");

            var refreshToken = await SecureStorage.GetAsync("refresh_token");
            if (!string.IsNullOrEmpty(refreshToken) && await RefreshTokenAsync(refreshToken))
                return true;

            var accessToken = await SecureStorage.GetAsync("access_token");
            if (!string.IsNullOrEmpty(accessToken))
            {
                SetSession(accessToken, null);
                return true;
            }
            return false;
        }
        catch { return false; }
    }

    private async Task<bool> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/auth/v1/token?grant_type=refresh_token");
            request.Content = JsonContent.Create(new { refresh_token = refreshToken });
            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return false;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var newAccess = root.GetProperty("access_token").GetString();
            var newRefresh = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;
            if (string.IsNullOrEmpty(newAccess)) return false;

            SetSession(newAccess, newRefresh);
            await SecureStorage.SetAsync("access_token", newAccess);
            if (newRefresh != null) await SecureStorage.SetAsync("refresh_token", newRefresh);
            return true;
        }
        catch { return false; }
    }

    public async Task SignOutAsync()
    {
        try { await _http.PostAsync("/auth/v1/logout", null); }
        catch { }
        finally
        {
            SecureStorage.Remove("access_token");
            SecureStorage.Remove("refresh_token");
            SecureStorage.Remove("current_user");
            CurrentUser = null;
            ClearSession();
        }
    }

    private void SetSession(string accessToken, string? refreshToken)
    {
        _accessToken = accessToken;
        _refreshToken = refreshToken;
        _http.DefaultRequestHeaders.Remove("Authorization");
        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
    }

    private void ClearSession()
    {
        _accessToken = null;
        _refreshToken = null;
        _http.DefaultRequestHeaders.Remove("Authorization");
        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {SupabaseConfig.AnonKey}");
    }

    public async Task<string?> InsertLogAsync(ChemicalLog log)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/rest/v1/chemical_logs");
            request.Headers.Add("Prefer", "return=representation");
            request.Content = JsonContent.Create(ToPayload(log));

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var arr = doc.RootElement;
            if (arr.ValueKind == JsonValueKind.Array && arr.GetArrayLength() > 0)
                return arr[0].GetProperty("id").GetString();

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateLogAsync(ChemicalLog log)
    {
        if (string.IsNullOrEmpty(log.RemoteId)) return false;
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, $"/rest/v1/chemical_logs?id=eq.{log.RemoteId}");
            request.Content = JsonContent.Create(ToPayload(log));

            var response = await _http.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<ChemicalLog>> GetLogsForCustomerAsync(string customerName)
    {
        try
        {
            var encoded = Uri.EscapeDataString(customerName);
            var response = await _http.GetAsync(
                $"/rest/v1/chemical_logs?name=eq.{encoded}&order=date.desc&select=*");
            if (!response.IsSuccessStatusCode) return new();

            var json = await response.Content.ReadAsStringAsync();
            var payloads = JsonSerializer.Deserialize<List<RemoteLogPayload>>(json) ?? new();

            return payloads.Select(p => new ChemicalLog
            {
                RemoteId = p.Id,
                Name = p.Name ?? string.Empty,
                Date = p.Date,
                Notes = p.Notes,
                Bleach = p.Bleach,
                Salt = p.Salt,
                Chlorine = p.Chlorine,
                ChlorineAdded = p.ChlorineAdded,
                PH = p.Ph,
                Renew = p.Renew,
                SpaUp = p.SpaUp,
                SpaDown = p.SpaDown,
                FoamDown = p.FoamDown,
                Clarify = p.Clarify,
                MetalGon = p.MetalGon,
                AddedWater = p.AddedWater,
                FilterAction = p.FilterAction,
                Technician = p.Technician,
                IsSynced = true
            }).ToList();
        }
        catch { return new(); }
    }

    private class RemoteLogPayload
    {
        [JsonPropertyName("id")] public string? Id { get; init; }
        [JsonPropertyName("name")] public string? Name { get; init; }
        [JsonPropertyName("date")] public DateTime Date { get; init; }
        [JsonPropertyName("notes")] public string? Notes { get; init; }
        [JsonPropertyName("bleach")] public double Bleach { get; init; }
        [JsonPropertyName("salt")] public double Salt { get; init; }
        [JsonPropertyName("chlorine")] public double Chlorine { get; init; }
        [JsonPropertyName("chlorine_added")] public double ChlorineAdded { get; init; }
        [JsonPropertyName("ph")] public double Ph { get; init; }
        [JsonPropertyName("renew")] public double Renew { get; init; }
        [JsonPropertyName("spa_up")] public double SpaUp { get; init; }
        [JsonPropertyName("spa_down")] public double SpaDown { get; init; }
        [JsonPropertyName("foam_down")] public bool FoamDown { get; init; }
        [JsonPropertyName("clarify")] public bool Clarify { get; init; }
        [JsonPropertyName("metal_gon")] public bool MetalGon { get; init; }
        [JsonPropertyName("added_water")] public bool AddedWater { get; init; }
        [JsonPropertyName("filter_action")] public string? FilterAction { get; init; }
        [JsonPropertyName("technician")] public string? Technician { get; init; }
    }

    public async Task SyncPendingLogsAsync(ChemicalLogDatabase logDatabase)
    {
        try
        {
            var pending = await logDatabase.GetUnsyncedLogsAsync();
            foreach (var log in pending)
            {
                var remoteId = await InsertLogAsync(log);
                if (remoteId != null)
                {
                    log.RemoteId = remoteId;
                    log.IsSynced = true;
                    await logDatabase.UpdateLogAsync(log);
                }
            }
        }
        catch { }
    }

    // ── Customers ────────────────────────────────────────────────────────

    public async Task<List<CustomerProfile>> GetCustomersAsync()
    {
        try
        {
            var response = await _http.GetAsync("/rest/v1/customers?select=*&order=name.asc");
            if (!response.IsSuccessStatusCode) return new();

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<CustomerPayload>>(json) ?? new();
            return list.Select(p => new CustomerProfile
            {
                Id = p.Id,
                Name = p.Name ?? string.Empty,
                Location = p.Location ?? string.Empty,
                ServicePlan = p.ServicePlan ?? string.Empty,
                Contact = p.Contact ?? string.Empty,
                Phone = p.Phone ?? string.Empty,
                Notes = p.Notes ?? string.Empty,
                DataSheet = p.DataSheet ?? DataSheetTypes.Chlorine
            }).ToList();
        }
        catch { return new(); }
    }

    public async Task<string?> InsertCustomerAsync(CustomerProfile customer)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/rest/v1/customers");
            request.Headers.Add("Prefer", "return=representation");
            request.Content = JsonContent.Create(ToCustomerPayload(customer));

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var arr = doc.RootElement;
            if (arr.ValueKind == JsonValueKind.Array && arr.GetArrayLength() > 0)
                return arr[0].GetProperty("id").GetString();

            return null;
        }
        catch { return null; }
    }

    public async Task<bool> UpdateCustomerAsync(CustomerProfile customer)
    {
        if (string.IsNullOrEmpty(customer.Id)) return false;
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, $"/rest/v1/customers?id=eq.{customer.Id}");
            request.Content = JsonContent.Create(ToCustomerPayload(customer));
            var response = await _http.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteCustomerAsync(string id)
    {
        try
        {
            var response = await _http.DeleteAsync($"/rest/v1/customers?id=eq.{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    private static CustomerPayload ToCustomerPayload(CustomerProfile c) => new()
    {
        Name = c.Name,
        Location = c.Location,
        ServicePlan = c.ServicePlan,
        Contact = c.Contact,
        Phone = c.Phone,
        Notes = c.Notes,
        DataSheet = c.DataSheet
    };

    private class CustomerPayload
    {
        [JsonPropertyName("id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Id { get; init; }
        [JsonPropertyName("name")] public string? Name { get; init; }
        [JsonPropertyName("location")] public string? Location { get; init; }
        [JsonPropertyName("service_plan")] public string? ServicePlan { get; init; }
        [JsonPropertyName("contact")] public string? Contact { get; init; }
        [JsonPropertyName("phone")] public string? Phone { get; init; }
        [JsonPropertyName("notes")] public string? Notes { get; init; }
        [JsonPropertyName("data_sheet")] public string? DataSheet { get; init; }
    }

    // ── Routes ───────────────────────────────────────────────────────────

    public async Task<string?> InsertRouteAsync(RouteModel route)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/rest/v1/routes");
            request.Headers.Add("Prefer", "return=representation");
            request.Content = JsonContent.Create(new { name = route.Name, day_of_week = route.DayOfWeek });

            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var arr = doc.RootElement;
            if (arr.ValueKind == JsonValueKind.Array && arr.GetArrayLength() > 0)
                return arr[0].GetProperty("id").GetString();

            return null;
        }
        catch { return null; }
    }

    public async Task<bool> UpdateRouteAsync(RouteModel route)
    {
        if (string.IsNullOrEmpty(route.RemoteId)) return false;
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, $"/rest/v1/routes?id=eq.{route.RemoteId}");
            request.Content = JsonContent.Create(new { name = route.Name, day_of_week = route.DayOfWeek });
            var response = await _http.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteRouteAsync(string remoteId)
    {
        try
        {
            var response = await _http.DeleteAsync($"/rest/v1/routes?id=eq.{remoteId}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task PushStopsToSupabaseAsync(string remoteRouteId, List<RouteStop> stops)
    {
        try
        {
            await _http.DeleteAsync($"/rest/v1/route_stops?route_id=eq.{remoteRouteId}");

            foreach (var stop in stops)
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "/rest/v1/route_stops");
                request.Content = JsonContent.Create(new
                {
                    route_id = remoteRouteId,
                    customer_name = stop.CustomerName,
                    position = stop.Position
                });
                await _http.SendAsync(request);
            }
        }
        catch { }
    }

    public async Task SyncRoutesFromSupabaseAsync(RouteDatabase routeDatabase)
    {
        try
        {
            var response = await _http.GetAsync(
                "/rest/v1/routes?select=*,route_stops(id,customer_name,position)&order=name.asc");
            if (!response.IsSuccessStatusCode) return;

            var json = await response.Content.ReadAsStringAsync();
            var supabaseRoutes = JsonSerializer.Deserialize<List<SupabaseRoutePayload>>(json) ?? new();

            var localRoutes = await routeDatabase.GetAllRoutesAsync();

            foreach (var sr in supabaseRoutes)
            {
                var local = localRoutes.FirstOrDefault(r => r.RemoteId == sr.Id);
                int localId;

                if (local == null)
                {
                    var newRoute = new RouteModel { Name = sr.Name ?? string.Empty, DayOfWeek = sr.DayOfWeek ?? string.Empty, RemoteId = sr.Id };
                    await routeDatabase.SaveRouteAsync(newRoute);
                    localId = newRoute.Id;
                }
                else
                {
                    local.Name = sr.Name ?? string.Empty;
                    local.DayOfWeek = sr.DayOfWeek ?? string.Empty;
                    await routeDatabase.UpdateRouteAsync(local);
                    localId = local.Id;
                }

                var stops = (sr.RouteStops ?? new()).Select(s => new RouteStop
                {
                    RouteId = localId,
                    CustomerName = s.CustomerName ?? string.Empty,
                    Position = s.Position,
                    RemoteId = s.Id,
                    RemoteRouteId = sr.Id
                }).ToList();

                await routeDatabase.ReplaceStopsForRouteAsync(localId, stops);
            }

            var supabaseIds = supabaseRoutes.Select(r => r.Id).ToHashSet();
            foreach (var lr in localRoutes)
            {
                if (lr.RemoteId != null && !supabaseIds.Contains(lr.RemoteId))
                    await routeDatabase.DeleteRouteAsync(lr);
            }
        }
        catch { }
    }

    private class SupabaseRoutePayload
    {
        [JsonPropertyName("id")] public string? Id { get; init; }
        [JsonPropertyName("name")] public string? Name { get; init; }
        [JsonPropertyName("day_of_week")] public string? DayOfWeek { get; init; }
        [JsonPropertyName("route_stops")] public List<SupabaseStopPayload>? RouteStops { get; init; }
    }

    private class SupabaseStopPayload
    {
        [JsonPropertyName("id")] public string? Id { get; init; }
        [JsonPropertyName("customer_name")] public string? CustomerName { get; init; }
        [JsonPropertyName("position")] public int Position { get; init; }
    }

    // ── Route Completions ─────────────────────────────────────────────────

    public async Task<string?> InsertRouteCompletionAsync(RouteCompletion completion)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "/rest/v1/route_completions");
            request.Headers.Add("Prefer", "return=representation");
            request.Content = JsonContent.Create(new
            {
                route_remote_id = completion.RouteRemoteId,
                completed_date = completion.CompletedDate.ToString("yyyy-MM-dd"),
                technician = completion.Technician,
                notes = completion.Notes
            });
            var response = await _http.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var arr = doc.RootElement;
            if (arr.ValueKind == JsonValueKind.Array && arr.GetArrayLength() > 0)
                return arr[0].GetProperty("id").GetString();

            return null;
        }
        catch { return null; }
    }

    public async Task<List<RouteCompletion>> GetRouteCompletionsAsync(string routeRemoteId)
    {
        try
        {
            var encoded = Uri.EscapeDataString(routeRemoteId);
            var response = await _http.GetAsync(
                $"/rest/v1/route_completions?route_remote_id=eq.{encoded}&order=completed_date.desc&select=*");
            if (!response.IsSuccessStatusCode) return new();

            var json = await response.Content.ReadAsStringAsync();
            var payloads = JsonSerializer.Deserialize<List<RemoteCompletionPayload>>(json) ?? new();

            return payloads.Select(p => new RouteCompletion
            {
                RemoteId = p.Id,
                RouteRemoteId = p.RouteRemoteId ?? string.Empty,
                CompletedDate = p.CompletedDate,
                Technician = p.Technician,
                Notes = p.Notes,
                IsSynced = true
            }).ToList();
        }
        catch { return new(); }
    }

    private class RemoteCompletionPayload
    {
        [JsonPropertyName("id")] public string? Id { get; init; }
        [JsonPropertyName("route_remote_id")] public string? RouteRemoteId { get; init; }
        [JsonPropertyName("completed_date")] public DateTime CompletedDate { get; init; }
        [JsonPropertyName("technician")] public string? Technician { get; init; }
        [JsonPropertyName("notes")] public string? Notes { get; init; }
    }

    // ── Chemical Logs ─────────────────────────────────────────────────────

    private static LogPayload ToPayload(ChemicalLog log) => new()
    {
        Name = log.Name,
        Date = log.Date,
        Notes = log.Notes,
        Bleach = log.Bleach,
        Salt = log.Salt,
        Chlorine = log.Chlorine,
        ChlorineAdded = log.ChlorineAdded,
        Ph = log.PH,
        Renew = log.Renew,
        SpaUp = log.SpaUp,
        SpaDown = log.SpaDown,
        FoamDown = log.FoamDown,
        Clarify = log.Clarify,
        MetalGon = log.MetalGon,
        AddedWater = log.AddedWater,
        FilterAction = log.FilterAction,
        Technician = log.Technician
    };

    private class LogPayload
    {
        [JsonPropertyName("name")] public string? Name { get; init; }
        [JsonPropertyName("date")] public DateTime Date { get; init; }
        [JsonPropertyName("notes")] public string? Notes { get; init; }
        [JsonPropertyName("bleach")] public double Bleach { get; init; }
        [JsonPropertyName("salt")] public double Salt { get; init; }
        [JsonPropertyName("chlorine")] public double Chlorine { get; init; }
        [JsonPropertyName("chlorine_added")] public double ChlorineAdded { get; init; }
        [JsonPropertyName("ph")] public double Ph { get; init; }
        [JsonPropertyName("renew")] public double Renew { get; init; }
        [JsonPropertyName("spa_up")] public double SpaUp { get; init; }
        [JsonPropertyName("spa_down")] public double SpaDown { get; init; }
        [JsonPropertyName("foam_down")] public bool FoamDown { get; init; }
        [JsonPropertyName("clarify")] public bool Clarify { get; init; }
        [JsonPropertyName("metal_gon")] public bool MetalGon { get; init; }
        [JsonPropertyName("added_water")] public bool AddedWater { get; init; }
        [JsonPropertyName("filter_action")] public string? FilterAction { get; init; }
        [JsonPropertyName("technician")] public string? Technician { get; init; }
    }
}
