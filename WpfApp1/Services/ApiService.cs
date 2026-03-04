using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5220/api/";

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<List<Issue>> GetNewIssues(DateTime lastCheck)
        {
            try
            {
                string dateParam = lastCheck.ToString("yyyy-MM-ddTHH:mm:ss");
                var response = await _httpClient.GetAsync($"Issue/new?since={dateParam}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<Issue>>();
                }
                return new List<Issue>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка GetNewIssues: {ex.Message}");
                return new List<Issue>();
            }
        }

        public async Task<List<Issue>> GetAllIssues()
        {
            try
            {
                var response = await _httpClient.GetAsync("Issue");
                if (response.IsSuccessStatusCode)
                {
                    var issues = await response.Content.ReadFromJsonAsync<List<Issue>>();
                    return issues ?? new List<Issue>();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"GetAllIssues вернул статус: {response.StatusCode}");
                    return new List<Issue>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка GetAllIssues: {ex.Message}");
                return new List<Issue>();
            }
        }

        public async Task<List<DailyNorm>> GetDailyNorms(DateTime date)
        {
            try
            {
                string dateParam = date.ToString("yyyy-MM-dd");
                var response = await _httpClient.GetAsync($"DailyNorm?date={dateParam}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<DailyNorm>>();
                }
                return new List<DailyNorm>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка GetDailyNorms: {ex.Message}");
                return new List<DailyNorm>();
            }
        }

        public async Task<Operator> OperatorLoginAsync(string login, string password)
        {
            try
            {
                var request = new { login, password };
                var response = await _httpClient.PostAsJsonAsync("Auth/operator-login", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Operator>();
                }
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка OperatorLoginAsync: {ex.Message}");
                return null;
            }
        }
    }
}