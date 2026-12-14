using System.Numerics;
namespace AoC.Utils;

public record struct Interval<T>( T A, T B )
where T : INumber<T>
{
    public bool Contains( T x ) => x >= A && x <= B;
    public bool Contains( Interval<T> other ) =>
        Contains( other.A ) && Contains( other.B );

    public IEnumerable<T> Values()
    {
        var x = A;
        while ( x <= B )
        {
            yield return x;
            x += T.One;
        }
    }

    public bool Intersects( Interval<T> other ) =>
        A <= other.B &&
        other.A <= B;

    public Interval<T>? Intersect( Interval<T> other )
    {
        if ( !Intersects( other ) ) return null;

        var a = A >= other.A ? A : other.A;
        var b = B <= other.B ? B : other.B;
        return new Interval<T>( a, b );
    }
    public Interval<T> Union( Interval<T> other ) =>
        new Interval<T>( T.Min( A, other.A ), T.Max( B, other.B ) );

    public T Length() => B - A;
    public T Count() => Length() + T.One;

    public T Dist( Interval<T> other )
    {
        if ( Intersects( other ) ) return T.Zero;
        var minB = B <= other.B ? B : other.B;
        var maxA = A >= other.A ? A : other.A;
        return maxA - minB;
    }

    public override string ToString() => $"[{A}, {B}]";

    public static Interval<T> operator +( Interval<T> lhs, T rhs ) =>
        new Interval<T>( lhs.A + rhs, lhs.B + rhs );
    public static Interval<T> operator +( T lhs, Interval<T> rhs ) => rhs + lhs;
    public static Interval<T> operator *( T lhs, Interval<T> rhs )
    {
        var a = lhs * rhs.A;
        var b = lhs * rhs.B;
        if ( lhs < T.Zero ) return new Interval<T>( b, a );
        return new Interval<T>( a, b );
    }
    public static Interval<T> operator -( T lhs, Interval<T> rhs ) =>
        new Interval<T>( lhs - rhs.B, lhs - rhs.A );
    public static Interval<T> operator -( Interval<T> lhs, T rhs ) =>
        new Interval<T>( lhs.A - rhs, lhs.B - rhs );
    public static bool operator <( T lhs, Interval<T> rhs ) => lhs < rhs.A;
    public static bool operator >( T lhs, Interval<T> rhs ) => lhs > rhs.B;
}

public record struct Rectangle<T>( Interval<T> X, Interval<T> Y )
where T : INumber<T>
{
    public override string ToString() => $"({X}, {Y})";

    public bool Overlaps( Rectangle<T> other ) =>
        X.Intersects( other.X ) && Y.Intersects( other.Y );
}
