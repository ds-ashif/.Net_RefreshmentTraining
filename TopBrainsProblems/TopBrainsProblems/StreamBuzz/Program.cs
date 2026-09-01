using System;
using System.Collections.Generic;
using System.Linq;

// --------------------------------------------------
// CreatorStats class
// --------------------------------------------------
// Stores information about a content creator and
// their weekly likes.
public class CreatorStats
{
    // Name of the creator
    public string CreatorName { get; set; }

    // Array containing the likes received each week
    public double[] WeeklyLikes { get; set; }

    // Static list shared by all CreatorStats objects.
    // It stores all registered creators.
    public static List<CreatorStats> EngagementBoard =
        new List<CreatorStats>();
}


// --------------------------------------------------
// Program class
// --------------------------------------------------
public class Program
{
    // --------------------------------------------------
    // RegisterCreator()
    // --------------------------------------------------
    // Adds a creator record to the EngagementBoard.
    public void RegisterCreator(CreatorStats record)
    {
        CreatorStats.EngagementBoard.Add(record);
    }


    // --------------------------------------------------
    // GetTopPostCounts()
    // --------------------------------------------------
    // Finds how many posts each creator has that
    // meet or exceed the specified like threshold.
    //
    // Example:
    // Threshold = 1400
    //
    // Weekly likes = { 1500, 1600, 1200 }
    //
    // Top posts = 2
    // --------------------------------------------------
    public Dictionary<string, int> GetTopPostCounts(
        List<CreatorStats> records,
        double likeThreshold)
    {
        // Dictionary stores:
        // Creator Name -> Number of top-performing posts
        Dictionary<string, int> result =
            new Dictionary<string, int>();

        // Go through each creator
        foreach (CreatorStats creator in records)
        {
            // Count posts that meet the threshold
            int count = 0;

            // Check each week's likes
            foreach (double likes in creator.WeeklyLikes)
            {
                // If likes are greater than or equal to
                // the threshold, count this post.
                if (likes >= likeThreshold)
                {
                    count++;
                }
            }

            // Only add creators who have at least
            // one post meeting the threshold.
            if (count > 0)
            {
                result.Add(creator.CreatorName, count);
            }
        }

        // Return the final dictionary
        return result;
    }


    // --------------------------------------------------
    // CalculateAverageLikes()
    // --------------------------------------------------
    // Calculates the average likes across all creators
    // and all their weekly posts.
    // --------------------------------------------------
    public double CalculateAverageLikes()
    {
        // Stores total number of likes
        double total = 0;

        // Stores total number of posts
        int count = 0;

        // Go through all registered creators
        foreach (CreatorStats creator
                 in CreatorStats.EngagementBoard)
        {
            // Go through each creator's weekly likes
            foreach (double likes in creator.WeeklyLikes)
            {
                // Add likes to the total
                total += likes;

                // Increase the number of posts
                count++;
            }
        }

        // Avoid division by zero
        if (count == 0)
        {
            return 0;
        }

        // Calculate and return average
        return total / count;
    }


    // --------------------------------------------------
    // Main method
    // --------------------------------------------------
    public static void Main(string[] args)
    {
        // Create an object of Program
        // because RegisterCreator(),
        // GetTopPostCounts() and CalculateAverageLikes()
        // are instance methods.
        Program program = new Program();


        // --------------------------------------------------
        // CREATE CREATOR 1
        // --------------------------------------------------
        CreatorStats c1 = new CreatorStats
        {
            CreatorName = "Nicky",

            // Weekly likes for Nicky
            WeeklyLikes = new double[]
            {
                1500,
                1600,
                1800,
                2000
            }
        };


        // --------------------------------------------------
        // CREATE CREATOR 2
        // --------------------------------------------------
        CreatorStats c2 = new CreatorStats
        {
            CreatorName = "Roma",

            // Weekly likes for Roma
            WeeklyLikes = new double[]
            {
                800,
                1000,
                1300,
                1400
            }
        };


        // --------------------------------------------------
        // REGISTER CREATORS
        // --------------------------------------------------
        program.RegisterCreator(c1);
        program.RegisterCreator(c2);

        Console.WriteLine(
            "Creators registered successfully");

        Console.WriteLine();


        // --------------------------------------------------
        // FIND TOP POSTS
        // --------------------------------------------------

        // Set the minimum number of likes required
        // for a post to be considered a top post.
        double threshold = 1400;

        Console.WriteLine(
            "Top Posts (Threshold: 1400)");

        // Get the number of top-performing posts
        // for each creator.
        var topPosts =
            program.GetTopPostCounts(
                CreatorStats.EngagementBoard,
                threshold);


        // Check whether any top posts were found
        if (topPosts.Count == 0)
        {
            Console.WriteLine(
                "No top-performing posts this week");
        }
        else
        {
            // Display creator name and number
            // of top-performing posts.
            foreach (var item in topPosts)
            {
                Console.WriteLine(
                    item.Key + " - " + item.Value);
            }
        }


        Console.WriteLine();


        // --------------------------------------------------
        // CALCULATE AVERAGE LIKES
        // --------------------------------------------------

        double average =
            program.CalculateAverageLikes();

        Console.WriteLine(
            "Overall average weekly likes: "
            + average);


        Console.WriteLine();


        // --------------------------------------------------
        // LOGOUT MESSAGE
        // --------------------------------------------------

        Console.WriteLine(
            "Logging off - Keep Creating with StreamBuzz!");
    }
}