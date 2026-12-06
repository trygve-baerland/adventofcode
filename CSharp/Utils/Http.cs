using System.Net;

namespace AoC.Utils;

public static class AoCInput
{
    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var sessionFile = Path.Combine(
            Environment.GetFolderPath( Environment.SpecialFolder.UserProfile ), ".aoc-session" );
        var session = File.ReadAllText( sessionFile ).Trim();

        var cookies = new CookieContainer();
        cookies.Add( new Uri( "https://adventofcode.com" ), new Cookie( "session", session ) );

        var client = new HttpClient( new HttpClientHandler { CookieContainer = cookies } ) {
            BaseAddress = new Uri( "https://adventofcode.com/" )
        };
        return client;
    }

    public static string GetPuzzleData( int year, int day )
    {
        var path = Path.Combine( "input", $"{year}", $"day{day:D2}.txt" );
        if ( File.Exists( path ) )
            return File.ReadAllText( path );

        using var request = new HttpRequestMessage( HttpMethod.Get, $"{year}/day/{day}/input" );
        using var response = Http.Send( request );
        response.EnsureSuccessStatusCode();

        using var reader = new StreamReader( response.Content.ReadAsStream() );
        var text = reader.ReadToEnd();

        Directory.CreateDirectory( Path.GetDirectoryName( path )! );
        File.WriteAllText( path, text );
        return text;
    }
}
