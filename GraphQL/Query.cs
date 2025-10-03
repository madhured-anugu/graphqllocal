using GraphQLApp.Data;
using GraphQLApp.Models;
using GraphQLApp.Services;
using Microsoft.EntityFrameworkCore;
using HotChocolate;

namespace GraphQLApp.GraphQL
{
    public class Query
    {
        /// <summary>
        /// Get the current application status
        /// </summary>
        [GraphQLName("status")]
        public async Task<AppStatus> GetStatus(
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService)
        {
            var dataSource = configuration.GetValue<string>("DataSource") ?? "sqlite";
            
            if (dataSource.ToLower() == "json")
            {
                return await jsonService.GetStatusAsync();
            }
            
            // Fallback for non-JSON data sources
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

        /// <summary>
        /// Get companion status
        /// </summary>
        [GraphQLName("companionStatus")]
        public async Task<string> GetCompanionStatus(
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService)
        {
            var status = await GetStatus(configuration, jsonService);
            return status.Companion;
        }

        /// <summary>
        /// Get current streaming status
        /// </summary>
        [GraphQLName("currentStreaming")]
        public async Task<string> GetCurrentStreaming(
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService)
        {
            var status = await GetStatus(configuration, jsonService);
            return status.CurrentStreaming;
        }

        /// <summary>
        /// Get BWO-24 status
        /// </summary>
        [GraphQLName("bwo24Status")]
        public async Task<string> GetBwo24Status(
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService)
        {
            var status = await GetStatus(configuration, jsonService);
            return status.Bwo24;
        }

        /// <summary>
        /// Get BWO-25 status
        /// </summary>
        [GraphQLName("bwo25Status")]
        public async Task<string> GetBwo25Status(
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService)
        {
            var status = await GetStatus(configuration, jsonService);
            return status.Bwo25;
        }
    }
}
