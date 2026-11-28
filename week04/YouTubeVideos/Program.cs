using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video();

        video1._title = "Learning C#";
        video1._author = "Daniel";
        video1._length = 600;

        Comment comment1 = new Comment();

        comment1._name = "Mary";
        comment1._text = "Great explanation!";

        video1._comments.Add(comment1);

        Comment comment2 = new Comment();

        comment2._name = "Peter";
        comment2._text = "Very helpful!";

        video1._comments.Add(comment2);


        Comment comment3 = new Comment();

        comment3._name = "Emma";
        comment3._text = "Thanks for sharing.";

        video1._comments.Add(comment3);

        Video video2 = new Video();

        video2._title = "Exploring Brazil";
        video2._author = "Sarah";
        video2._length = 480;

        Comment comment4 = new Comment();
        comment4._name = "James";
        comment4._text = "Beautiful places!";
        video2._comments.Add(comment4);

        Comment comment5 = new Comment();
        comment5._name = "Anna";
        comment5._text = "I would love to visit.";
        video2._comments.Add(comment5);

        Comment comment6 = new Comment();
        comment6._name = "Lucas";
        comment6._text = "Amazing video!";
        video2._comments.Add(comment6);

        Video video3 = new Video();

        video3._title = "Easy Cooking Recipes";
        video3._author = "Emily";
        video3._length = 720;

        Comment comment7 = new Comment();
        comment7._name = "David";
        comment7._text = "Delicious recipe!";
        video3._comments.Add(comment7);

        Comment comment8 = new Comment();
        comment8._name = "Sophia";
        comment8._text = "I will try this.";
        video3._comments.Add(comment8);

        Comment comment9 = new Comment();
        comment9._name = "Oliver";
        comment9._text = "Thanks for the tips.";
        video3._comments.Add(comment9);


        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video._title}");
            Console.WriteLine($"Author: {video._author}");
            Console.WriteLine($"Length: {video._length} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video._comments)
            {
                Console.WriteLine($"{comment._name}: {comment._text}");
            }

            Console.WriteLine();
        }
    }
}