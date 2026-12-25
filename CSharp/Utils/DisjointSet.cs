using System.Text;

namespace AoC.Utils;

public class DisjointSetForest<T>
where T : IEquatable<T>
{
    private readonly T[] items;
    private readonly int[] parent;
    private readonly int[] rank;

    public DisjointSetForest( IEnumerable<T> elements )
    {
        items = elements.ToArray();
        parent = Enumerable.Range( 0, items.Length ).ToArray();
        rank = Enumerable.Range( 0, items.Length ).Select( _ => 0 ).ToArray();
    }

    public int Length => items.Length;
    public override string ToString()
    {
        var sb = new StringBuilder();
        var groups = Enumerable.Range( 0, Length ).GroupBy( Find );
        foreach ( var g in groups )
        {
            sb.AppendLine( $"{Value( g.Key )}: [{string.Join( ',', g.Select( i => Value( i ) ) )}]" );
        }
        return sb.ToString();
    }

    public IEnumerable<T> GroupOf( T item )
    {
        var rootId = Find( item );
        return Enumerable.Range( 0, Length ).Where( i => Find( i ) == rootId ).Select( i => Value( i ) );
    }
    public int IndexOf( T item ) => items.IndexOf( item );

    public T Value( int index ) => items[index];
    public int Find( T item ) => Find( IndexOf( item ) );
    public int Find( int i )
    {
        if ( i != parent[i] )
        {
            parent[i] = Find( parent[i] );
        }
        return parent[i];
    }

    public void Union( T ti, T tj )
    {
        Union( IndexOf( ti ), IndexOf( tj ) );
    }
    public void Union( int i, int j )
    {
        int i_id = Find( i );
        int j_id = Find( j );

        if ( i_id == j_id ) return;

        if ( rank[i_id] > rank[j_id] )
        {
            parent[j_id] = i_id;
        }
        else
        {
            parent[i_id] = j_id;
            if ( rank[i_id] == rank[j_id] )
            {
                rank[j_id]++;
            }
        }
    }
}
