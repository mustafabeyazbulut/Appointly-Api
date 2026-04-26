namespace Appointly.Shared.Results;

/// <summary>
/// Islem sonuclarini basarili ya da hatali olarak dondurmek icin kullanilan yapidir.
/// Controller'larda raw exception yerine bu tip dondurulur.
/// </summary>
public class Result
{
    /// <summary>Sonucun basarili olup olmadigini belirtir.</summary>
    public bool IsSuccess { get; }

    /// <summary>Sonucun basarisiz olup olmadigini belirtir.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Basarisiz olmasi durumunda olusan hata bilgisi.</summary>
    public Error Error { get; }

    /// <summary>Result nesnesi olusturur.</summary>
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("Basarili sonuc icin hata bos olmalidir.");
        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("Basarisiz sonuc icin hata bos olamaz.");

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>Basarili sonuc olustur.</summary>
    public static Result Success() => new(true, Error.None);

    /// <summary>Degerli basarili sonuc olustur.</summary>
    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);

    /// <summary>Hatali sonuc olustur.</summary>
    public static Result Failure(Error error) => new(false, error);

    /// <summary>Hatali degerli sonuc olustur.</summary>
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}

/// <summary>
/// Deger iceren islem sonucu.
/// </summary>
/// <typeparam name="TValue">Dondurulen deger turu.</typeparam>
public class Result<TValue> : Result
{
    private readonly TValue? _value;

    /// <summary>Sonuctan deger ulasimi.</summary>
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Basarisiz sonucun degeri okunamaz.");

    /// <summary>Degerli sonuc olustur.</summary>
    protected internal Result(TValue? value, bool isSuccess, Error error) : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>Degerden otomatik basarili sonuca donusum.</summary>
    public static implicit operator Result<TValue>(TValue value) => Success(value);
}
