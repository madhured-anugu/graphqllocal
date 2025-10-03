using GraphQLApp.Data;
using GraphQLApp.Models;
using GraphQLApp.Services;
using Microsoft.EntityFrameworkCore;
using HotChocolate.Subscriptions;
using HotChocolate;

namespace GraphQLApp.GraphQL
{
    public class Mutation
    {
        /// <summary>
        /// Update the complete application status
        /// </summary>
        [GraphQLName("updateStatus")]
        public async Task<AppStatus> UpdateStatus(
            UpdateStatusInput input,
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService,
            [Service] ITopicEventSender eventSender)
        {
            var status = new AppStatus
            {
                Id = 1,
                Companion = input.Companion,
                CurrentStreaming = input.CurrentStreaming,
                Bwo24 = input.Bwo24,
                Bwo25 = input.Bwo25,
                LastUpdated = DateTime.UtcNow
            };

            var dataSource = configuration.GetValue<string>("DataSource") ?? "sqlite";
            
            if (dataSource.ToLower() == "json")
            {
                status = await jsonService.UpdateStatusAsync(status);
            }
            else
            {
                // For non-JSON data sources, return the status as-is for now
                // This could be expanded to handle SQLite if needed
            }

            // Publish single subscription event - all UI apps listen to this
            await eventSender.SendAsync(nameof(Subscription.OnStatusChanged), status);

            return status;
        }

        /// <summary>
        /// Update companion status
        /// </summary>
        [GraphQLName("updateCompanionStatus")]
        public async Task<AppStatus> UpdateCompanionStatus(
            string status,
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService,
            [Service] ITopicEventSender eventSender)
        {
            var dataSource = configuration.GetValue<string>("DataSource") ?? "sqlite";
            AppStatus appStatus;

            if (dataSource.ToLower() == "json")
            {
                appStatus = await jsonService.UpdateCompanionStatusAsync(status);
            }
            else
            {
                // For non-JSON, create a default status
                appStatus = new AppStatus 
                { 
                    Id = 1, 
                    Companion = status,
                    CurrentStreaming = "",
                    Bwo24 = "inactive",
                    Bwo25 = "inactive",
                    LastUpdated = DateTime.UtcNow 
                };
            }

            // Publish single subscription event
            await eventSender.SendAsync(nameof(Subscription.OnStatusChanged), appStatus);

            return appStatus;
        }

        /// <summary>
        /// Update current streaming status
        /// </summary>
        [GraphQLName("updateCurrentStreaming")]
        public async Task<AppStatus> UpdateCurrentStreaming(
            string status,
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService,
            [Service] ITopicEventSender eventSender)
        {
            var dataSource = configuration.GetValue<string>("DataSource") ?? "sqlite";
            AppStatus appStatus;

            if (dataSource.ToLower() == "json")
            {
                appStatus = await jsonService.UpdateCurrentStreamingAsync(status);
            }
            else
            {
                appStatus = new AppStatus 
                { 
                    Id = 1, 
                    Companion = "inactive",
                    CurrentStreaming = status,
                    Bwo24 = "inactive",
                    Bwo25 = "inactive",
                    LastUpdated = DateTime.UtcNow 
                };
            }

            // Publish single subscription event
            await eventSender.SendAsync(nameof(Subscription.OnStatusChanged), appStatus);

            return appStatus;
        }

        /// <summary>
        /// Update BWO-24 status
        /// </summary>
        [GraphQLName("updateBwo24Status")]
        public async Task<AppStatus> UpdateBwo24Status(
            string status,
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService,
            [Service] ITopicEventSender eventSender)
        {
            var dataSource = configuration.GetValue<string>("DataSource") ?? "sqlite";
            AppStatus appStatus;

            if (dataSource.ToLower() == "json")
            {
                appStatus = await jsonService.UpdateBwo24StatusAsync(status);
            }
            else
            {
                appStatus = new AppStatus 
                { 
                    Id = 1, 
                    Companion = "inactive",
                    CurrentStreaming = "",
                    Bwo24 = status,
                    Bwo25 = "inactive",
                    LastUpdated = DateTime.UtcNow 
                };
            }

            // Publish single subscription event
            await eventSender.SendAsync(nameof(Subscription.OnStatusChanged), appStatus);

            return appStatus;
        }

        /// <summary>
        /// Update BWO-25 status
        /// </summary>
        [GraphQLName("updateBwo25Status")]
        public async Task<AppStatus> UpdateBwo25Status(
            string status,
            [Service] IConfiguration configuration,
            [Service] JsonDataService jsonService,
            [Service] ITopicEventSender eventSender)
        {
            var dataSource = configuration.GetValue<string>("DataSource") ?? "sqlite";
            AppStatus appStatus;

            if (dataSource.ToLower() == "json")
            {
                appStatus = await jsonService.UpdateBwo25StatusAsync(status);
            }
            else
            {
                appStatus = new AppStatus 
                { 
                    Id = 1, 
                    Companion = "inactive",
                    CurrentStreaming = "",
                    Bwo24 = "inactive",
                    Bwo25 = status,
                    LastUpdated = DateTime.UtcNow 
                };
            }

            // Publish single subscription event
            await eventSender.SendAsync(nameof(Subscription.OnStatusChanged), appStatus);

            return appStatus;
        }
    }

    // Input types for mutations
    public record UpdateStatusInput(
        string Companion,
        string CurrentStreaming,
        string Bwo24,
        string Bwo25
    );
}
