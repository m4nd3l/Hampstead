namespace Hampstead.Core.Primitives;

public record struct UInt(uint value) {
    public uint value { get; private set; } = value;
    public bool Equals(UInt other) => value.Equals(other.value);
    
    public static implicit operator UInt(uint value) => new(value);
    public static implicit operator UInt(int value) => new((uint) value);
    
    public static implicit operator uint(UInt value) => value.value;
    public static implicit operator int(UInt value) => checked((int) value.value);
    
    public static UInt operator +(UInt a, UInt b) => new(checked(a.value + b.value));
    public static UInt operator -(UInt a, UInt b) => new(checked(a.value - b.value));
    public static UInt operator *(UInt a, UInt b) => new(checked(a.value * b.value));
    public static UInt operator /(UInt a, UInt b) => new(a.value / b.value);
    public static UInt operator %(UInt a, UInt b) => new(a.value % b.value);
    
    public void operator +=(UInt a) => value = checked(value + a.value);
    public void operator -=(UInt a) => value = checked(value - a.value);
    public void operator *=(UInt a) => value = checked(value * a.value);
    public void operator /=(UInt a) => value /= a.value;
    public void operator %=(UInt a) => value %= a.value;
}
