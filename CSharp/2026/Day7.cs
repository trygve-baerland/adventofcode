using System.Formats.Tar;
using System.Reflection.Metadata.Ecma335;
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
        Console.WriteLine(data);
        Console.WriteLine(data.LocationFor("SHOVEL"));
    }

    public void Part2()
    {
        var data = Data;
        //Console.WriteLine($"""BH is at {data.LocationFor("BH")}""");
        var ident = "SPT";
        Console.WriteLine($"""{ident} is in:""");
        Console.Write("\t");
        Console.WriteLine($"""{string.Join("\n\t", data.InstructionsWith(ident))}""");
        Console.WriteLine($"{ident} at {data.LocationFor(ident)}");
        Console.WriteLine(data.LocationFor("X"));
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
}

public struct LocationInstructions()
{
    private List<LocationInstruction> Instructions {get; set;} = new();
    private Dictionary<string, Node2D<long>> Locations {get; set;} = new();

    public IEnumerable<LocationInstruction> InstructionsWith(string ident) =>
        Instructions.Where(item => item.Ident == ident || item.Relation.Has(ident));

    public Node2D<long> LocationFor(string ident)
    {
        // Check if in cache:
        if (Locations.Keys.Contains(ident)) return Locations[ident];
        

        // Get all instructions targeting ident:
        var instructions = Instructions
        .Where(inst => inst.Ident == ident)
        .ToList();
        // If any relation is "at", we resolve that first:
        foreach(var inst in instructions)
        {
            if (inst.Relation.tpe == "at") return Resolve(inst);
        }
        foreach(var inst in instructions)
        {
            try
            {
                Console.WriteLine($"{inst.Ident} is {inst.Relation}");
                return Resolve(inst);
            }
            catch ( Exception )
            {
                continue;
            }
        }
        throw new Exception($"Unable to resolve '{ident}'");
    }

    public Node2D<long> Resolve(LocationInstruction inst)
    {
        Node2D<long> pos;
        var relation = inst.Relation;
        var ident = inst.Ident;
        switch ( relation.tpe )
        {
            case "at":
                pos = inst.Relation.coord;
                break;
            case "from":
                pos = LocationFor( relation.Ident1 ) + relation.from;
                break;
            case "between":
                var x1 = LocationFor( relation.Ident1 );
                var x2 = LocationFor( relation.Ident2 );
                pos = new Node2D<long>( (x1.X + x2.X) / 2, (x1.Y + x2.Y) / 2 );
                break;
            default:
                throw new Exception( $"Invalid relation type '{relation.tpe}'" );
        }
        Locations[ident] = pos;
        return pos;
    }

    public Node2D<long> ResolveReversed(string ident, LocationInstruction inst)
    {
        Node2D<long> pos;
        switch (inst.Relation.tpe)
        {
            case "from":
                pos = LocationFor(inst.Relation.Ident1) + (-inst.Relation.from);
                break;
            case "between":

                var x1 = LocationFor(inst.Ident);
                Node2D<long> x2;
                if (ident == inst.Relation.Ident1)
                {
                    x2 = LocationFor(inst.Relation.Ident2);
                } else if (ident == inst.Relation.Ident2)
                {
                    x2 = LocationFor(inst.Relation.Ident1);
                } else
                {
                    throw new Exception("HOW DID YOU GET HERE???");
                }
                pos = new Node2D<long>(2*x1.X - x2.X, 2*x1.Y - x2.Y);
                break;
            default:
                throw new Exception($"Invalid reverse instruction '{inst.Relation.tpe}'");
        }
        Locations[ident] = pos;
        return pos;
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