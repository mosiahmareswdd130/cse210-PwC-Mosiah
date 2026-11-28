using System;
using YouTubeVideos;

List<Video> videos = new List<Video>();

Video v1 = new Video("Introduction to C#", "Code With Mosh", 300);
v1.AddComment(new Comment("John", "Great video!"));
v1.AddComment(new Comment("Jane", "Very helpful, thanks."));
v1.AddComment(new Comment("Bob", "Clear explanation."));
videos.Add(v1);

Video v2 = new Video("Programming with Classes", "BYU-Idaho", 600);
v2.AddComment(new Comment("Alice", "This makes sense now."));
v2.AddComment(new Comment("Charlie", "Can you do more examples?"));
v2.AddComment(new Comment("Eve", "Encapsulation is tricky."));
videos.Add(v2);

Video v3 = new Video("Advanced C# Topics", "Tech Lead", 900);
v3.AddComment(new Comment("Dave", "Keep these coming."));
v3.AddComment(new Comment("Grace", "Could you cover delegates next?"));
v3.AddComment(new Comment("Heidi", "Awesome content!"));
videos.Add(v3);

foreach (Video video in videos)
{
    Console.WriteLine($"Title: {video.Title}");
    Console.WriteLine($"Author: {video.Author}");
    Console.WriteLine($"Length: {video.LengthSeconds} seconds");
    Console.WriteLine($"Number of comments: {video.GetCommentCount()}");
    foreach (Comment comment in video.GetComments())
    {
        Console.WriteLine($"- {comment.Name}: {comment.Text}");
    }
    Console.WriteLine();
}