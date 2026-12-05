using System.Text.Json.Serialization;

namespace SeatHub.Api.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EventStatus
    {
        Draft,
        PendingApproval,
        Published,
        OnSale,
        SoldOut,
        Completed,
        Cancelled,

    }
}
