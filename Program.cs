using OsmSharp;
using OsmSharp.Complete;
using OsmSharp.IO.Xml;
using OsmSharp.Streams;

namespace RouteCreator;

public static class Program
{
    public static void WriteXML(string path, IEnumerable<OsmSharp.OsmGeo>? xml)
    {
        var target = new XmlOsmStreamTarget(File.OpenWrite(path));
        target.RegisterSource(xml);
        target.Pull();
        
    }
    public static void Main(string[] args)
    {
        using var fs = File.OpenRead(args.Length > 1 ? args[1] : "data/ireland-and-northern-ireland-260628.osm.pbf");
        OsmStreamSource Source = new PBFOsmStreamSource(fs);

        // var filtered = from osm in Source where
        //                     osm.Type == OsmSharp.OsmGeoType.Relation
        //                  && (osm.Tags?.Contains("route_master", "bus") ?? false)
        //                  && osm.Tags.Contains("operator", "Dublin Bus")
        //                 select osm;

        // var filtered = from osm in Source where
        //                     osm.Type == OsmGeoType.Way
        //                  && (osm.Tags?.Contains("highway", "motorway") ?? false)
        //                 select osm;

        // var filtered = from osm in Source where
        //                     osm.Type == OsmGeoType.Node
        //                  && ((Node)osm).
        //                 select osm;

        // var limited = filtered;
        // var data = limited.ToList().Cast<Node>();
        // int count = data.Count();
        
        // foreach(Node x in data)
        //     Console.WriteLine($"{x.Latitude}, {x.Longitude}, {string.Join(',' , x.Tags)}");

        // WriteXML("output.xml", data);
    }
    
}