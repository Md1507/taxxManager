using Microsoft.EntityFrameworkCore;
using TaxManager.Data.Infrastructure;
using TaxManager.Data.Protection;
using TaxManager.Data.Audit;

namespace TaxManager.Data.Forecasting;

public sealed class ForecastStore(TaxManagerDbContext context)
{
    public async Task<IReadOnlyDictionary<Guid, DateTimeOffset>> ReadUpdatedDatesAsync(CancellationToken token = default)
    {
        // Rank only audit metadata in SQLite. Fetch and authenticate the selected payload
        // for each profile, rather than decrypting every historical draft on every list.
        var latest = context.Set<AuditEvent>().FromSqlRaw("""
            SELECT a.* FROM AuditEvents AS a
            INNER JOIN (
                SELECT events.Id, ROW_NUMBER() OVER (
                    PARTITION BY events.ProfileId ORDER BY events.TimestampUtc DESC, events.Id DESC) AS position
                FROM AuditEvents AS events
                INNER JOIN ForecastDocuments AS documents ON documents.Id = events.ProfileId
                WHERE events.Entity = 'ForecastDocument' AND events.Action <> 'Delete'
            ) AS ranked ON ranked.Id = a.Id AND ranked.position = 1
            """).AsNoTracking();
        var rows = await (from metadata in context.Set<DataProtectionMetadata>().AsNoTracking()
                          from audit in latest.DefaultIfEmpty()
                          select new { metadata, audit }).ToListAsync(token);
        if (rows.Count == 0) throw new DataProtectionException("Database protection metadata is missing.");
        context.ValidateProtectionMetadata(rows[0].metadata);
        var dates = new Dictionary<Guid, DateTimeOffset>();
        foreach (var row in rows)
        {
            var audit = row.audit;
            if (audit is null) continue;
            _ = context.ReadValidatedAudit(audit);
            if (!dates.TryGetValue(audit.ProfileId, out var current) || audit.TimestampUtc > current)
                dates[audit.ProfileId] = audit.TimestampUtc;
        }
        return dates;
    }

    public async Task RenameAsync(Guid id, int nameVersion, string? name, CancellationToken token = default)
    {
        name = name?.Trim();
        if (name is { Length: > 0 } && System.Globalization.StringInfo.ParseCombiningCharacters(name).Length > 100)
            throw new ArgumentException("Tên hồ sơ tối đa 100 ký tự.", nameof(name));
        context.ValidateProtection();
        var document = await context.Set<ForecastDocument>().SingleOrDefaultAsync(x => x.Id == id, token);
        if (document is null || document.NameVersion != nameVersion)
            throw new InvalidOperationException("Hồ sơ đã thay đổi hoặc đã bị xóa; hãy mở lại trước khi đổi tên.");
        document.DisplayName = string.IsNullOrEmpty(name) ? null : name;
        document.NameVersion = checked(nameVersion + 1);
        document.NameUpdatedAtUtc = context.Clock.GetUtcNow();
        try { await context.SaveChangesAsync(token); }
        catch (DbUpdateConcurrencyException ex)
        { throw new InvalidOperationException("Hồ sơ đã thay đổi; hãy mở lại trước khi đổi tên.", ex); }
    }
    public async Task<IReadOnlyList<ForecastDocument>> ListAsync(CancellationToken token = default)
    {
        // An untouched database has no sentinel until its first protected write.
        if (!await context.Set<DataProtectionMetadata>().AsNoTracking().AnyAsync(token) &&
            !await context.Set<AuditEvent>().AsNoTracking().AnyAsync(token) &&
            !await context.UserProfiles.AsNoTracking().AnyAsync(token) &&
            !await context.MonthlyIncomes.AsNoTracking().AnyAsync(token) &&
            !await context.Dependents.AsNoTracking().AnyAsync(token) &&
            !await context.DependentEligibilityPeriods.AsNoTracking().AnyAsync(token) &&
            !await context.CalculationHistory.AsNoTracking().AnyAsync(token) &&
            !await context.Set<ForecastDocument>().AsNoTracking().AnyAsync(token) &&
            !await context.Set<ForecastSnapshot>().AsNoTracking().AnyAsync(token) &&
            !(context.Database.GetAppliedMigrations().Any(m => m.EndsWith("_AddAnnualForecastResults", StringComparison.Ordinal)) &&
              await context.Set<AnnualCalculationRecord>().AsNoTracking().AnyAsync(token))) return [];
        context.ValidateProtection();
        return await context.Set<ForecastDocument>().AsNoTracking().OrderBy(x => x.Id).ToListAsync(token);
    }
    public async Task<Guid> CreateAsync(string payload, CancellationToken token = default)
        => await CreateNamedAsync(payload, null, token);

    public async Task<Guid> CreateNamedAsync(string payload, string? name, CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        name = name?.Trim();
        if (name is { Length: > 0 } && System.Globalization.StringInfo.ParseCombiningCharacters(name).Length > 100)
            throw new ArgumentException("Tên hồ sơ tối đa 100 ký tự.", nameof(name));
        var document = new ForecastDocument { Payload = payload };
        if (!string.IsNullOrEmpty(name))
        {
            document.DisplayName = name;
            document.NameVersion = 1;
            document.NameUpdatedAtUtc = context.Clock.GetUtcNow();
        }
        context.Set<ForecastDocument>().Add(document);
        context.Set<ForecastSnapshot>().Add(new ForecastSnapshot { DocumentId = document.Id, Revision = 1, Payload = payload });
        await context.SaveChangesAsync(token);
        // SQLite assigns the permanent number in an AFTER INSERT trigger.
        // Refresh tracked values before another operation uses this context.
        await context.Entry(document).ReloadAsync(token);
        return document.Id;
    }

    public async Task<ForecastDocument?> ReadAsync(Guid id, CancellationToken token = default)
    {
        context.ValidateProtection();
        return await context.Set<ForecastDocument>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, token);
    }

    public async Task UpdateAsync(Guid id, int revision, string payload, CancellationToken token = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        context.ValidateProtection();
        var document = await context.Set<ForecastDocument>().SingleOrDefaultAsync(x => x.Id == id, token);
        if (document is null || document.Revision != revision)
            throw new InvalidOperationException("Hồ sơ đã thay đổi hoặc đã bị xóa; hãy mở lại trước khi lưu.");
        document.Payload = payload;
        document.Revision = checked(revision + 1);
        context.Set<ForecastSnapshot>().Add(new ForecastSnapshot { DocumentId = id, Revision = document.Revision, Payload = payload });
        try { await context.SaveChangesAsync(token); }
        catch (DbUpdateConcurrencyException ex)
        { throw new InvalidOperationException("Hồ sơ đã thay đổi; hãy mở lại trước khi lưu.", ex); }
    }

    public async Task<IReadOnlyList<ForecastSnapshot>> HistoryAsync(Guid id, CancellationToken token = default)
    {
        context.ValidateProtection();
        return await context.Set<ForecastSnapshot>().AsNoTracking().Where(x => x.DocumentId == id).OrderBy(x => x.Revision).ToListAsync(token);
    }

    public async Task DeleteAsync(Guid id, int revision, CancellationToken token = default)
    {
        context.ValidateProtection();
        var document = await context.Set<ForecastDocument>().SingleOrDefaultAsync(x => x.Id == id, token);
        if (document is null || document.Revision != revision)
            throw new InvalidOperationException("Hồ sơ đã thay đổi hoặc đã bị xóa; hãy mở lại trước khi xóa.");
        context.Remove(document);
        try { await context.SaveChangesAsync(token); }
        catch (DbUpdateConcurrencyException ex)
        { throw new InvalidOperationException("Hồ sơ đã thay đổi; hãy mở lại trước khi xóa.", ex); }
    }
}
