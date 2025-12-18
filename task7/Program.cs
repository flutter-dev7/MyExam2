List<Post> posts = new List<Post>()
{
     new Post() {Title = "A NEW VIDEO", Description = "Hello Guys", LikeCount = 12, Comments = ["COOL", "I LOVE IT"], IsPublished = false},
     new Post() {Title = "A NEW VIDEO2", Description = "I am in Dubai", LikeCount = 10, Comments = ["Meshava", "Gareni"], IsPublished = false},
     new Post() {Title = "A NEW VIDEO3", Description = "Tajikistan", LikeCount = 118, Comments = ["Zur", "I LOVE IT"], IsPublished = false},
     new Post() {Title = "A NEW VIDEO4", Description = "IT - Cool", LikeCount = 16, Comments = ["Peshravi", "I LOVE IT"], IsPublished = false},
     new Post() {Title = "A NEW VIDEO5", Description = "C# .Net", LikeCount = 25, Comments = ["C# zuray", "IT"], IsPublished = false}
};
foreach (var post in posts)
{
    post.Publish();
    post.Like();
    post.Like();
    post.Like();
    post.AddComments("I Like it");
    System.Console.WriteLine($"{post.Title} - {post.Description} - number of Likes: {post.LikeCount}");
    System.Console.WriteLine("Comments: ");
    foreach (var item in post.Comments)
    {
        System.Console.WriteLine(item);
    }
}

