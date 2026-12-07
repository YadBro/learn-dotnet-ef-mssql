
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

await using var db = new BloggingContext();

// // Create
// Console.WriteLine("Inserting a new blog");
// db.Add(new Blog { Url = "http://blogs.msdn.com/adonet" });
// await db.SaveChangesAsync();

// // Read
// Console.WriteLine("Querying for a blog");
var blog = await db.Blogs
    .Include(b => b.Posts)
    .OrderBy(b => b.BlogId)
    .FirstOrDefaultAsync();

if (blog is null)
{
    Console.WriteLine("No blog found.");
    return;
}

// // Update
// Console.WriteLine("Updating the blog and adding a post");
// blog.Url = "https://devblogs.microsoft.com/dotnet";
// blog.Posts.Add(
//     new Post { Title = "Hello World", Content = "I wrote an app using EF Core!" });
// await db.SaveChangesAsync();

// // Delete
// Console.WriteLine("Delete the blog");
// db.Remove(blog);
// await db.SaveChangesAsync();

Console.WriteLine("GET DATA");

foreach (var post in blog.Posts)
{
    Console.WriteLine(post.Content);
}