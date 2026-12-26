using System.Text;

namespace AoC.Utils;

public class DisjointSet<T> : IEquatable<DisjointSet<T>>
where
    T: IEquatable<T>
{
    public T Value {get; private set;}
    protected int rank;
    private DisjointSet<T> parent;

    public DisjointSet(T element)
    {
        Value = element;
        rank = 0;
        parent = this;
    }

    public DisjointSet<T> Find()
    {
        if (!Equals(parent))
        {
            parent = parent.Find(); 
        }
        return parent;
    }

    public void Union( DisjointSet<T> other )
    {
        var x = Find();
        var y = other.Find();

        if ( x.Equals(y) ) return;

        if ( x.rank > y.rank )
        {
            y.parent = x;
        }
        else
        {
            x.parent = y;
            if (x.rank == y.rank) y.rank++;
        }
    }

    public bool Equals( DisjointSet<T>? other )
    {
        if (other == null) return false;
        return Value.Equals(other.Value);
    }

    public override string ToString()
    {
        return Value.ToString()!;
    }
}
public class DisjointSetForest<T>
where T : IEquatable<T>
{
    private readonly DisjointSet<T>[] sets;

    public DisjointSetForest( IEnumerable<T> elements )
    {
        sets = elements.Select(el => new DisjointSet<T>(el)).ToArray();
    }

    public int Length => sets.Length;
    public override string ToString()
    {
        var sb = new StringBuilder();
        var groups = sets.GroupBy( s => s.Find() );
        foreach ( var g in groups )
        {
            sb.AppendLine( $"{g.Key.Value}: [{string.Join( ',', g.Select( el => el.Value ) )}]" );
        }
        return sb.ToString();
    }

    private DisjointSet<T> SetOf(T item) => sets.First(s => s.Value.Equals(item));
    public DisjointSet<T> Find(T item) => SetOf(item).Find();

    public void Union(T left, T right)
    {
        var sl = SetOf(left);
        var sr = SetOf(right);
        sl.Union(sr);
    }
}
