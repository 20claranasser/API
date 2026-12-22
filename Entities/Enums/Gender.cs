using System.Text.Json.Serialization;

namespace ClinicManagementSystem.Entities.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Gender
{
    Male = 1,
    Female
}
