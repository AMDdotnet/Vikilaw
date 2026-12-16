using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Vikilaw.Infrastructure.Persistence.Converters;

public class UtcDateTimeOffsetConverter()
    : ValueConverter<DateTimeOffset, DateTimeOffset>(
        v => v.ToUniversalTime(),
        v => v);

public class NullableUtcDateTimeOffsetConverter()
    : ValueConverter<DateTimeOffset?, DateTimeOffset?>(
        v => v.HasValue ? v.Value.ToUniversalTime() : v,
        v => v);