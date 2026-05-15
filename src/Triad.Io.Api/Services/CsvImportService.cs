using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Triad.Io.Api.Infrastructure.Mongo;
using Triad.Io.Api.Services;
using Triad.Io.Domain.Crm;

namespace Triad.Io.Api.Services;

public sealed class CsvImportService(MongoContext _mongo, CrmContactService contactService)
{
    public async Task<CsvImportResult> ImportContactsAsync(string accountId, Stream csvStream, CancellationToken ct = default)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null,
            TrimOptions = TrimOptions.Trim
        };

        var contacts = new List<Contact>();
        var errors = new List<CsvImportError>();
        var row = 1;

        using var reader = new StreamReader(csvStream);
        using var csv = new CsvReader(reader, config);

        if (!await csv.ReadAsync()) return new CsvImportResult(0, errors);
        csv.ReadHeader();

        while (await csv.ReadAsync())
        {
            row++;
            try
            {
                var name = csv.GetField("Name") ?? "";
                if (string.IsNullOrWhiteSpace(name))
                {
                    errors.Add(new CsvImportError(row, "Name é obrigatório"));
                    continue;
                }

                var tagsRaw = csv.GetField("Tags") ?? "";
                var tags = tagsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                contacts.Add(new Contact
                {
                    AccountId = accountId,
                    Name = name,
                    Email = csv.GetField("Email") is { Length: > 0 } e ? e : null,
                    Phone = csv.GetField("Phone") is { Length: > 0 } p ? p : null,
                    CompanyId = csv.GetField("CompanyId") is { Length: > 0 } c ? c : null,
                    Tags = tags,
                    Type = ContactType.Person
                });
            }
            catch (Exception ex)
            {
                errors.Add(new CsvImportError(row, ex.Message));
            }
        }

        if (contacts.Count > 0)
            await contactService.CreateManyAsync(accountId, contacts, ct);

        return new CsvImportResult(contacts.Count, errors);
    }
}

public record CsvImportResult(int Imported, List<CsvImportError> Errors);
public record CsvImportError(int Row, string Reason);
