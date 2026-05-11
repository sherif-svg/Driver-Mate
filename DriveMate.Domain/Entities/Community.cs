namespace DriveMate.Domain.Entities;

public enum PostType
{
    Question = 0,
    Problem = 1,
    Tips = 2,
    Review = 3,
    Marketplace = 4
}

public class Post
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public PostType PostType { get; set; } = PostType.Question;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsFlagged { get; set; }
    public bool IsDeleted { get; set; }

    public User? User { get; set; }
    public ICollection<PostImage> Images { get; set; } = new List<PostImage>();
}

public class PostImage
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public string FilePath { get; set; } = string.Empty;

    public Post? Post { get; set; }
}




