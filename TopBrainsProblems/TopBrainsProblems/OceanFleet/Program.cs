using System;
using System.Collections.Generic;


// ==================================================
// MODEL CLASS
// ==================================================
// This class represents a Vessel and stores its details.
public class Vessel
{
    // Vessel ID
    public string VesselId { get; set; }

    // Vessel name
    public string VesselName { get; set; }

    // Average speed of the vessel
    public double AverageSpeed { get; set; }

    // Type of vessel
    public string VesselType { get; set; }


    // --------------------------------------------------
    // No-argument constructor
    // --------------------------------------------------
    // Allows us to create a Vessel object without
    // providing values initially.
    public Vessel()
    {
    }


    // --------------------------------------------------
    // Parameterized constructor
    // --------------------------------------------------
    // Allows us to create a Vessel object by providing
    // all required values at the time of creation.
    public Vessel(
        string vesselId,
        string vesselName,
        double averageSpeed,
        string vesselType)
    {
        VesselId = vesselId;
        VesselName = vesselName;
        AverageSpeed = averageSpeed;
        VesselType = vesselType;
    }
}


// ==================================================
// UTILITY CLASS
// ==================================================
// This class contains operations related to vessels.
public class VesselUtil
{
    // Private list used to store all vessels
    private List<Vessel> vesselList =
        new List<Vessel>();


    // --------------------------------------------------
    // VesselList Property
    // --------------------------------------------------
    // Provides access to the vessel list.
    public List<Vessel> VesselList
    {
        get
        {
            return vesselList;
        }

        set
        {
            vesselList = value;
        }
    }


    // --------------------------------------------------
    // REQUIREMENT 1
    // AddVesselPerformance()
    // --------------------------------------------------
    // Adds a vessel to the vessel list.
    public void AddVesselPerformance(Vessel vessel)
    {
        vesselList.Add(vessel);
    }


    // --------------------------------------------------
    // REQUIREMENT 2
    // GetVesselById()
    // --------------------------------------------------
    // Searches for a vessel using its VesselId.
    //
    // If the vessel is found, return the Vessel object.
    // If it is not found, return null.
    public Vessel GetVesselById(string vesselId)
    {
        // Loop through all vessels
        foreach (Vessel vessel in vesselList)
        {
            // Check whether the ID matches
            if (vessel.VesselId == vesselId)
            {
                return vessel;
            }
        }

        // Vessel was not found
        return null;
    }


    // --------------------------------------------------
    // REQUIREMENT 3
    // GetHighPerformanceVessels()
    // --------------------------------------------------
    // Finds all vessels having the highest average speed.
    public List<Vessel> GetHighPerformanceVessels()
    {
        // List to store the highest-performance vessels
        List<Vessel> result =
            new List<Vessel>();


        // If there are no vessels, return an empty list
        if (vesselList.Count == 0)
        {
            return result;
        }


        // --------------------------------------------------
        // STEP 1: Find the maximum speed
        // --------------------------------------------------

        // Initially assume the first vessel has
        // the highest speed.
        double maxSpeed =
            vesselList[0].AverageSpeed;


        // Compare every vessel's speed
        foreach (Vessel vessel in vesselList)
        {
            if (vessel.AverageSpeed > maxSpeed)
            {
                maxSpeed = vessel.AverageSpeed;
            }
        }


        // --------------------------------------------------
        // STEP 2: Find all vessels with max speed
        // --------------------------------------------------

        foreach (Vessel vessel in vesselList)
        {
            // If the vessel has the maximum speed,
            // add it to the result list.
            if (vessel.AverageSpeed == maxSpeed)
            {
                result.Add(vessel);
            }
        }


        // Return all high-performance vessels
        return result;
    }
}


// ==================================================
// MAIN CLASS
// ==================================================
public class Program
{
    static void Main(string[] args)
    {
        // Create VesselUtil object
        VesselUtil vesselUtil =
            new VesselUtil();


        // --------------------------------------------------
        // ADD VESSELS
        // --------------------------------------------------
        // Using the parameterized constructor to create
        // and add Vessel objects.

        vesselUtil.AddVesselPerformance(
            new Vessel(
                "V001",
                "Sea King",
                25.5,
                "Cargo"
            )
        );

        vesselUtil.AddVesselPerformance(
            new Vessel(
                "V002",
                "Ocean Star",
                18.0,
                "Tanker"
            )
        );

        vesselUtil.AddVesselPerformance(
            new Vessel(
                "V003",
                "Wave Rider",
                22.3,
                "Cruise"
            )
        );


        // --------------------------------------------------
        // SEARCH VESSEL BY ID
        // --------------------------------------------------

        // Vessel ID that we want to search for
        string searchVesselId = "V001";


        // Call GetVesselById()
        Vessel result =
            vesselUtil.GetVesselById(searchVesselId);


        // Check whether a vessel was found
        if (result != null)
        {
            Console.WriteLine(
                $"{result.VesselId} | " +
                $"{result.VesselName} | " +
                $"{result.VesselType} | " +
                $"{result.AverageSpeed} knots"
            );
        }


        // --------------------------------------------------
        // FIND HIGH-PERFORMANCE VESSELS
        // --------------------------------------------------

        Console.WriteLine(
            "High performance vessels are"
        );


        // Get all vessels having the highest speed
        List<Vessel> highPerformanceVessels =
            vesselUtil.GetHighPerformanceVessels();


        // Display high-performance vessels
        foreach (Vessel vessel
                 in highPerformanceVessels)
        {
            Console.WriteLine(
                $"{vessel.VesselId} | " +
                $"{vessel.VesselName} | " +
                $"{vessel.VesselType} | " +
                $"{vessel.AverageSpeed} knots"
            );
        }
    }
}