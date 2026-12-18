namespace MiasoftNanus.PhoneBook.Domain.Agendas.Queries;

/// <summary>
/// Represents the fields that can order the list of agendas. The names are also the values that the API accepts.
/// </summary>
public enum AgendaSortField
{
    FullName,
    Code,
    DirectLine,
    Internal,
    Corporate,
    DirectAccess,
    Workstation,
    Location,
    Enabled,
    UserCreated
}
