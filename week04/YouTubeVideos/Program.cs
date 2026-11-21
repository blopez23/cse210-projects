using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("How to make fluffly pancakes in 10 minutes", "Easy Kitchen", 615);
        video1.AddComment(new Comment("Anna123", "Tried this recipe this morning and my kids loved it!"));
        video1.AddComment(new Comment("MarkB", "Adding a splash of vanilla makes these taste amazing"));
        video1.AddComment(new Comment("SarahK", "Super easy to follow, thank you!"));
        videos.Add(video1);

        Video video2 = new Video("Funny Golden Retriever puppy compilation", "Happy Paws", 480);
        video2.AddComment(new Comment("DogLover99", "The puppy falling asleep in the food bowl is so cute!!"));
        video2.AddComment(new Comment("LucasM", "This instantly made my day better"));
        video2.AddComment(new Comment("JuliaR", "I watch this every time I need a good laugh"));
        videos.Add(video2);

        Video video3 = new Video("Top 5 Budget Travel Tips for Beginners", "World Explorer", 840);
        video3.AddComment(new Comment("Chris12", "Packing ligth really does save so much money at the airport"));
        video3.AddComment(new Comment("MilaW", "Tip #3 helped me book a much cheaper fligth last week"));
        video3.AddComment(new Comment("DavidH", "Can you make a video on the best travel backpacks?"));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
        }
    }
        
}