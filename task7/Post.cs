public class Post
{
    public string Title;
    public string Description;
    public int LikeCount;
    public List<String> Comments;
    public bool IsPublished;
    public void Publish()
    {
        IsPublished = true;
        System.Console.WriteLine("The post is published.");
    }
    public void Like()
    {
        LikeCount++;
    }
    public void AddComments(string message)
    {
        Comments.Add(message);
    }
}