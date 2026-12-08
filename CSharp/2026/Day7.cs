using System.Text;
using AoC.Utils;
using Sprache;
namespace AoC.Y2026;

public sealed class Day7 : IPuzzle
{
    private static readonly string Example = @"A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B";

    private static readonly LocationInstructions TestData = LocationInstructions.FromString(Example);
    private static readonly LocationInstructions Data = LocationInstructions.FromString(AoCInput.GetPuzzleData(2026, 7));

    public void Part1()
    {
        var data = Data;
        Console.WriteLine(data.LocationFor("SHOVEL"));
    }

    public void Part2()
    {
        var data = Data;
        var ident = "X";
        while(data.Sweep())
        {
            if (data.HasLocation(ident))
            {
                Console.WriteLine($"{ident}: {data.Locations[ident]}");
                break;
            }
        }
    }
}

public record struct LocationRelation(string tpe, Node2D<long> coord, Tangent2D<long> from, string Ident1, string Ident2)
{
    public override string ToString()
    {
        switch (tpe)
        {
            case "at":
                return $"at {coord}";
            case "from":
                return $"{from} from {Ident1}";
            case "between":
                return $"between {Ident1} and {Ident2}";
            default:
                throw new Exception($"Unexpected relation type '{tpe}'");
        }
    }

    public bool Has(string ident) => ident == Ident1 || ident == Ident2;
}
public record struct LocationInstruction(string Ident, LocationRelation Relation)
{
    public override string ToString()
    {
        var sb = new StringBuilder();
        sb.Append($"{Ident} is ");
        sb.Append($"{Relation}");
        return sb.ToString();
    }

    public IEnumerable<string> NeighborsFrom(string ident)
    {
        switch (Relation.tpe)
        {
            case "from":
                if (Ident == ident) yield return Relation.Ident1;
                if (Relation.Ident1 == ident) yield return Ident;
                break;
            case "between":
                if (Ident == ident)
                {
                    yield return Relation.Ident1;
                    yield return Relation.Ident2;
                } else
                {
                    yield return Ident;
                }
                break;
        }
    }
}

public record struct DFSState(string ident, LocationInstruction inst)
{
    public IEnumerable<DFSState> Next(IEnumerable<LocationInstruction> instructions)
    {
        var id1 = ident;
        return inst.NeighborsFrom(ident)
        .Select(id2 => instructions
            .Where(in2 => in2.Ident == id2)
            .Select(in2 => new DFSState(id2, in2))
        ).Flatten();
    }

    public Node2D<long> Resolve(Dictionary<string, Node2D<long>> locations)
    {
        if (locations.Keys.Contains(ident)) return locations[ident];
        
        Node2D<long> pos;
        switch (inst.Relation.tpe)
        {
            case "at":
                pos = inst.Relation.coord;
                break;
            case "from":
                pos = locations[inst.Relation.Ident1] + inst.Relation.from;
                break;
            case "between":
                var x1 = locations[inst.Relation.Ident1];
                var x2 = locations[inst.Relation.Ident2];
                pos = new Node2D<long>( (x1.X + x2.X) / 2, (x1.Y + x2.Y) / 2 );
               break;
            default:
                throw new Exception( $"Invalid relation type '{inst.Relation.tpe}'" );
        }
        locations[ident] = pos;
        return pos;
    }
};

public class DFSLocationVisited : IGraphVisitedSet<DFSState>
{
    private HashSet<string> Explored {get; set;} = new();

    public bool Contains( DFSState state ) => Explored.Contains(state.ident);
    public bool Contains( string ident) => Explored.Contains(ident);
    public bool Add( DFSState state) => Explored.Add(state.ident);
}

public struct LocationInstructions()
{
    private List<LocationInstruction> Instructions {get; set;} = new();
    public Dictionary<string, Node2D<long>> Locations {get; private set;} = new();

    private void SetLocation(string ident, Node2D<long> pos)
    {
        Console.WriteLine($"Set {ident} to {pos}");
        Locations[ident] = pos;
    }

    public IEnumerable<LocationInstruction> InstructionsWith(string ident) =>
        Instructions.Where(item => item.Ident == ident || item.Relation.Has(ident));

    public bool Sweep()
    {
        bool changed = false;
        foreach(var instruction in Instructions)
        {
            var ident = instruction.Ident;
            var rel = instruction.Relation;
            switch (rel.tpe)
            {
                case "at":
                    if (!HasLocation(ident))
                    {
                        changed = true;
                        SetLocation(ident, rel.coord);
                    }
                    break;
                case "from":
                    if (HasLocations(ident, rel.Ident1) == 1)
                    {
                        if (!HasLocation(ident))
                        {
                            changed = true;
                            SetLocation(ident, Locations[rel.Ident1] + rel.from);
                        }
                        if (!HasLocation(rel.Ident1))
                        {
                            changed = true;
                            SetLocation(rel.Ident1, Locations[ident] + (-rel.from));
                        }
                    }
                    break;
                case "between":
                    if (HasLocations(ident, rel.Ident1, rel.Ident2) == 2)
                    {
                        if (!HasLocation(ident))
                        {
                            changed = true;
                            var x1 = Locations[rel.Ident1];
                            var x2 = Locations[rel.Ident2];
                            SetLocation(ident, new Node2D<long>((x1.X + x2.X)/2, (x1.Y + x2.Y)/2));
                        }
                        if (!HasLocation(rel.Ident1))
                        {
                            changed = true;
                            var x1 = Locations[ident];
                            var x2 = Locations[rel.Ident2];
                            SetLocation(rel.Ident1, new Node2D<long>(2*x1.X - x2.X, 2*x1.Y - x2.Y));
                        }
                        if (!HasLocation(rel.Ident2))
                        {
                            changed = true;
                            var x1 = Locations[ident];
                            var x2 = Locations[rel.Ident1];
                            SetLocation(rel.Ident2, new Node2D<long>(2*x1.X - x2.X, 2*x1.Y - x2.Y));
                        }
                    }
                    if (HasLocations(ident, rel.Ident1, rel.Ident2) == 1)
                    {
                        // In this case we need to check if there's a similar line we can use
                        // to reduce a free variable
                    }
                    break;
            }
        }
        return changed;
    }

    public bool HasLocation(string ident) => Locations.Keys.Contains(ident);
    public int HasLocations(params string[] idents)
    {
        int count = 0;
        foreach(var ident in idents)
        {
            if (HasLocation(ident)) count += 1;
        }
        return count;
    }
    public Node2D<long> LocationFor(string ident)
    {
        var explored = new DFSLocationVisited();
        var source = new DFSState(ident, InstructionsWith(ident).First());

        var instructions = Instructions;
        var locs = new Dictionary<string, Node2D<long>>();
        var dfs = Graph.DFS(
            source,
            node => {
                var nexts = node.Next(instructions);
                return nexts;
            },
            explored
        );
        foreach(var node in dfs)
        {
            node.Resolve(locs);
            if (node.ident == ident) return locs[ident];
        }
        throw new Exception($"Unable to resolve '{ident}'");
    }

    public static LocationInstructions FromString(string s)
    {   
        return new LocationInstructions {
            Instructions = [.. Helpers.LocationInstructions.Parse(s)]
        };
    }

    public override string ToString()
    {
        return string.Join('\n', Instructions);
    }
}
static partial class Helpers
{
    public static readonly Parser<int> Placeholder =
        Parse.Number.Select(int.Parse);

    public static readonly Parser<string> LocationName =
        Parse.Letter.AtLeastOnce().Select(chrs => string.Concat(chrs));

    public static readonly Parser<LocationRelation> AtCoordinate =
        Parse.String("at ")
        .Then(_ => Long.Select(x => x))
        .Then(x => Parse.Char(',').Select(_ => x))
        .Then(x => Long.Select(y => {
            var result = new LocationRelation("at", new Node2D<long>(x,y), new Tangent2D<long>(0,0), "", "");
            return result;  
        } ));

    public static readonly Parser<LocationRelation> FromOtherCoordinate =
        Parse.Chars(['+', '-'])
        .Then(s => Long.Select(x => s == '-' ? -x : x))
        .Then(x => Parse.Char(',').Select(_ => x))
        .Then(x => Parse.Chars(['+', '-'])
            .Then(s => Long.Select(y => s == '-' ? -y : y))
            .Select(y => new Tangent2D<long>(x,y) )
        ).Then(t => Parse.String(" from ").Select(_ => t))
        .Then(t => LocationName.Select(ident => {
            var result = new LocationRelation("from", new Node2D<long>(), t, ident, "");
            return result;
        }));

    public static readonly Parser<LocationRelation> BetweenOtherCoordinates =
        Parse.String("between ")
        .Then(_ => LocationName.Select(i1 => i1))
        .Then(i1 => Parse.String(" and ").Select(_ => i1))
        .Then(i1 => LocationName.Select(i2 => 
            new LocationRelation("between", new Node2D<long>(0,0), new Tangent2D<long>(0,0), i1, i2)
        ));

    public static readonly Parser<LocationInstruction> LocationInstruction =
        LocationName.Then(ident => Parse.String(" is ").Select(_ => ident))
        .Then(ident => AtCoordinate
            .Or(FromOtherCoordinate)
            .Or(BetweenOtherCoordinates)
            .Select(rel => (ident, rel)))
        .Select(item => new LocationInstruction(item.ident, item.rel));

    public static readonly Parser<IEnumerable<LocationInstruction>> LocationInstructions =
        LocationInstruction.DelimitedBy(Parse.LineEnd);
}