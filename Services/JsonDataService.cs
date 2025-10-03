using Newtonsoft.Json;
using GraphQLApp.Models;

namespace GraphQLApp.Services
{
    public class JsonDataService
    {
        private readonly string _statusFile;

        public JsonDataService()
        {
            _statusFile = "data.json";
            
            // Initialize with sample data if file doesn't exist
            InitializeData();
        }

        private void InitializeData()
        {
            if (!File.Exists(_statusFile))
            {
                var status = new AppStatus
                {
                    Id = 1,
                    Companion = "active",
                    CurrentStreaming = "bwo-25",
                    Bwo24 = "active",
                    Bwo25 = "active",
                    LastUpdated = DateTime.UtcNow
                };
                SaveStatus(status);
            }
        }

        public async Task<AppStatus> GetStatusAsync()
        {
            if (!File.Exists(_statusFile))
            {
                return new AppStatus
                {
                    Id = 1,
                    Companion = "inactive",
                    CurrentStreaming = "",
                    Bwo24 = "inactive",
                    Bwo25 = "inactive",
                    LastUpdated = DateTime.UtcNow
                };
            }

            var json = await File.ReadAllTextAsync(_statusFile);
            return JsonConvert.DeserializeObject<AppStatus>(json) ?? new AppStatus { Id = 1 };
        }

        public async Task<AppStatus> UpdateStatusAsync(AppStatus status)
        {
            status.LastUpdated = DateTime.UtcNow;
            SaveStatus(status);
            return status;
        }

        public async Task<AppStatus> UpdateCompanionStatusAsync(string status)
        {
            var currentStatus = await GetStatusAsync();
            currentStatus.Companion = status;
            return await UpdateStatusAsync(currentStatus);
        }

        public async Task<AppStatus> UpdateCurrentStreamingAsync(string status)
        {
            var currentStatus = await GetStatusAsync();
            currentStatus.CurrentStreaming = status;
            return await UpdateStatusAsync(currentStatus);
        }

        public async Task<AppStatus> UpdateBwo24StatusAsync(string status)
        {
            var currentStatus = await GetStatusAsync();
            currentStatus.Bwo24 = status;
            return await UpdateStatusAsync(currentStatus);
        }

        public async Task<AppStatus> UpdateBwo25StatusAsync(string status)
        {
            var currentStatus = await GetStatusAsync();
            currentStatus.Bwo25 = status;
            return await UpdateStatusAsync(currentStatus);
        }

        private void SaveStatus(AppStatus status)
        {
            var json = JsonConvert.SerializeObject(status, Formatting.Indented);
            File.WriteAllText(_statusFile, json);
        }
    }
}
