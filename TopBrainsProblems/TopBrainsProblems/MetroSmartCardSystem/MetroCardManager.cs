using MetroSmartCardSystem;
using System;
using System.Collections.Generic;
using System.Linq;


public class MetroCardManager : IMetroOperations
{
    private Dictionary<int, Commuter> commuters;

    private Dictionary<int, Station> stations;

    private Dictionary<int, Journey> activeJourneys;

    private Dictionary<int, List<double>> fareHistory;

    private Dictionary<int, Dictionary<string, int>> routeFrequency;

    private Dictionary<int, Dictionary<long, double>> dailyFare;

    private List<JourneyRecord> completedJourneys;

    private double baseFare;
    private double perKmRate;
    private double maxDailyCap;

    public MetroCardManager(
    List<Station> stationList,
    double baseFare,
    double perKmRate,
    double maxDailyCap)
    {
        commuters = new Dictionary<int, Commuter>();

        stations = stationList.ToDictionary(
            s => s.StationId,
            s => s);

        activeJourneys = new Dictionary<int, Journey>();

        fareHistory = new Dictionary<int, List<double>>();

        routeFrequency = new Dictionary<int, Dictionary<string, int>>();

        dailyFare = new Dictionary<int, Dictionary<long, double>>();

        completedJourneys = new List<JourneyRecord>();

        this.baseFare = baseFare;
        this.perKmRate = perKmRate;
        this.maxDailyCap = maxDailyCap;
    }

    private double GetDiscountMultiplier(string type)
    {
        switch (type.ToUpper())
        {
            case "SENIOR":
                return 0.50;

            case "STUDENT":
                return 0.75;

            case "CHILD":
                return 0.25;

            default:
                return 1.0;
        }
    }

    private long GetDateKey(long epochTime)
    {
        DateTimeOffset date =
            DateTimeOffset.FromUnixTimeMilliseconds(epochTime);

        return long.Parse(date.ToString("yyyyMMdd"));
    }

    private double CalculateDistance(Station s1, Station s2)
    {
        double lat1 = Math.PI * s1.Latitude / 180.0;
        double lon1 = Math.PI * s1.Longitude / 180.0;

        double lat2 = Math.PI * s2.Latitude / 180.0;
        double lon2 = Math.PI * s2.Longitude / 180.0;

        double dLat = lat2 - lat1;
        double dLon = lon2 - lon1;

        double a =
            Math.Pow(Math.Sin(dLat / 2), 2)
            + Math.Cos(lat1)
            * Math.Cos(lat2)
            * Math.Pow(Math.Sin(dLon / 2), 2);

        double c = 2 * Math.Asin(Math.Sqrt(a));

        double r = 6371;

        return r * c;
    }

    public void IssueCard(int cardNumber,
                      string commuterName,
                      string commuterType)
    {
        if (commuters.ContainsKey(cardNumber))
            return;

        TravelSummary summary = new TravelSummary
        {
            LastEntryStation = 0,
            LastExitStation = 0,
            LastEntryTime = 0,
            LastExitTime = 0,
            TotalFarePaid = 0,
            TotalTrips = 0,
            AverageFarePerTrip = 0
        };

        Commuter commuter = new Commuter
        {
            CardNumber = cardNumber,
            CommuterName = commuterName,
            CommuterType = commuterType,
            TravelSummary = summary
        };

        commuters.Add(cardNumber, commuter);

        fareHistory[cardNumber] = new List<double>();

        routeFrequency[cardNumber] = new Dictionary<string, int>();

        dailyFare[cardNumber] = new Dictionary<long, double>();
    }


    //