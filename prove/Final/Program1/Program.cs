using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video(
            "How to Build a Gaming PC",
            "TechWorld",
            720
        );

        video1.AddComment(new Comment("Alex", "Very helpful tutorial!"));
        video1.AddComment(new Comment("Sam", "I finally understand PC parts."));
        video1.AddComment(new Comment("Jordan", "Great explanation!"));

        Video video2 = new Video(
            "Easy Homemade Pizza",
            "Cooking Corner",
            540
        );

        video2.AddComment(new Comment("Emily", "This looks delicious!"));
        video2.AddComment(new Comment("Chris", "I tried this recipe."));
        video2.AddComment(new Comment("Taylor", "My family loved it!"));

        Video video3 = new Video(
            "Beginner Drawing Tips",
            "Art Studio",
            600
        );

        video3.AddComment(new Comment("Morgan", "I learned so much."));
        video3.AddComment(new Comment("Jamie", "Please make more videos!"));
        video3.AddComment(new Comment("Riley", "These tips really helped."));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine("============================");
            Console.WriteLine(video.GetDisplayText());
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine(comment.GetDisplayText());
            }

            Console.WriteLine();
        }
    }
}