namespace Vikilaw.Application.Common;

/// <summary>
/// نتیجه‌ی یک عملیات Application بدون مقدار بازگشتی.
/// خطاها پیام‌های فارسی قابل نمایش به کاربر هستند.
/// </summary>
public sealed class Result
{
    private Result(bool succeeded, IReadOnlyList<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors;
    }

    public bool Succeeded { get; }

    public IReadOnlyList<string> Errors { get; }

    public static Result Success() => new(true, []);

    public static Result Failure(string error) => new(false, [error]);

    public static Result Failure(IEnumerable<string> errors) => new(false, errors.ToArray());
}

/// <summary>
/// نتیجه‌ی یک عملیات Application همراه با مقدار بازگشتی در حالت موفق.
/// </summary>
public sealed class Result<T>
{
    private Result(bool succeeded, T? value, IReadOnlyList<string> errors)
    {
        Succeeded = succeeded;
        Value = value;
        Errors = errors;
    }

    public bool Succeeded { get; }

    public T? Value { get; }

    public IReadOnlyList<string> Errors { get; }

    public static Result<T> Success(T value) => new(true, value, []);

    public static Result<T> Failure(string error) => new(false, default, [error]);

    public static Result<T> Failure(IEnumerable<string> errors) => new(false, default, errors.ToArray());
}
