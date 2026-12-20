using System.Runtime.InteropServices;

namespace InteropGenerator.Runtime;

// TODO: rename to Pointer<T>

// workaround for C# not supporting pointer types as generic arguments
[StructLayout(LayoutKind.Sequential, Size = 0x8)]
public readonly unsafe struct Ptr<T> : IEquatable<Ptr<T>>, IComparable<Ptr<T>> where T : unmanaged {
    public T* Value { get; }

    private Ptr(T* p) {
        Value = p;
    }

    public bool IsNull => Value is null;

    public TNew* Cast<TNew>() where TNew : unmanaged => (TNew*)Value;

    public static implicit operator T*(Ptr<T> p) => p.Value;
    public static implicit operator Ptr<T>(T* p) => new(p);

    public bool Equals(Ptr<T> other) => Value == other.Value;
    public override bool Equals(object? obj) => obj is Ptr<T> other && Equals(other);
    public override int GetHashCode() => ((nint)Value).GetHashCode();
    public static bool operator ==(Ptr<T> left, Ptr<T> right) => left.Value == right.Value;
    public static bool operator !=(Ptr<T> left, Ptr<T> right) => left.Value != right.Value;

    public int CompareTo(Ptr<T> other) => ((nint)Value).CompareTo((nint)other.Value);
    public static bool operator <(Ptr<T> left, Ptr<T> right) => left.Value < right.Value;
    public static bool operator >(Ptr<T> left, Ptr<T> right) => left.Value > right.Value;
    public static bool operator <=(Ptr<T> left, Ptr<T> right) => left.Value <= right.Value;
    public static bool operator >=(Ptr<T> left, Ptr<T> right) => left.Value >= right.Value;
}
