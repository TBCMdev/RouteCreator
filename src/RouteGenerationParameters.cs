using Itinero;
using Itinero.Profiles;

namespace RouteCreator.src;

/// <summary>
/// A Router Point, with a given deviation leverage.
/// </summary>
/// <param name="Point">The POI</param>
/// <param name="Deviation">The radius in meters for which any route entering the circle is considered a valid 'visit' of the given router point.</param>
public record RouterRegion(RouterPoint Point, double Deviation = 500)
{
    public RouterPoint Point {get; set;} = Point;
    public double      Deviation {get; set;} = Deviation;
}

public enum EvaluatePriority
{
    NONE,
    CONSIDER,
    MUST
}

/// <summary>
/// Parameters used to influence the decision making of a RouteGenerator.
/// </summary>
public record RouteGenerationParameters
{
    /// <summary>
    /// The respective start and end of the route.
    /// </summary>
    public required RouterRegion       Source,
                                       Destination;
    /// <summary>
    /// The mode of transport the generator will make a route for.
    /// </summary>
    public required IProfileInstance   Profile;
    /// <summary>
    /// The intermediate nodes that the route must go through.
    /// Note that all nodes in this list will be given designated stops. These are not generated bus stops.
    /// </summary>
    public          List<RouterRegion> Intermediates = [];
    /// <summary>
    /// Intermediate nodes that the route must avoid. They do not have to be present in <see cref="Intermediates"/>.
    /// </summary>
    public          List<RouterRegion> AvoidedIntermediates = [];
    /// <summary>
    /// The restraint on the minimum and maximum distance in meters between consecutive generated bus stops.
    /// </summary>
    public          double             MinStopDistance = 100,
                                       MaxStopDistance = -1;
    /// <summary>
    /// The maximum number of stops the route can have. This includes the non generated intermediate stops.
    /// If the number of intermediate stops is larger than this field, the functionality of the generator
    /// is equivalent to having: <code>Express = true</code>
    /// </summary>
    public          int                MaxStopCount = -1;
    /// <summary>
    /// Dictates whether the RouteGenerator will generate bus stops in between designated intermediate stops.
    /// If false, the route is treated as an express route, it only stops at necessary intervals.
    /// </summary>
    public          bool               Express = true;
    /// <summary>
    /// The maximum route distance. If a route exceeds this value, the route is discarded.
    /// </summary>
    public          double             MaxRouteDistance = double.MaxValue;
    /// <summary>
    /// The road / 'highway' types (such as motorway / primary) to be ignored by the generator.
    /// </summary>
    public          List<string>       IgnoredRoadTypes = [];
    /// <summary>
    /// The traffic avoidance priority. If None, traffic is not considered. Otherwise,
    /// a traffic database must be provided.
    /// </summary>
    public          EvaluatePriority   TrafficAvoidancePriority = EvaluatePriority.NONE;
    /// <summary>
    /// The priority of avoiding sharp turns, better for less nimble buses.
    /// </summary>
    public          EvaluatePriority   AvoidSharpTurns          = EvaluatePriority.NONE;
    /// <summary>
    /// If true, avoids turns to the opposite direction of the driver if possible.
    /// In a right handed driving country, this would avoid left turns.
    /// </summary>
    public          bool               AvoidFurtherTurns        = false;
}