using GraphQLApp.Models;
using HotChocolate.Subscriptions;

namespace GraphQLApp.GraphQL
{
    public class Subscription
    {
        /// <summary>
        /// Single subscription for all status changes - UI apps listen to this and update themselves accordingly
        /// </summary>
        [Subscribe]
        public AppStatus OnStatusChanged([EventMessage] AppStatus status) => status;
    }
}
