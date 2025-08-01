
using LinqExercise;

namespace LINQExercise_IceTask_03
{
    public class Program
    {
        static void Main(string[] args)
        {
            var posts = PostRepository.GetSamplePosts();

            // A. Posts with more than 100 likes
            Console.WriteLine("A. Posts with more than 100 likes:");
            Console.WriteLine("Total number of posts: " + posts.Count);

            // B. Most liked post
            Console.WriteLine("\nB. Most liked post:");
            string mostLikedPost = posts
                .OrderByDescending(p => p.Likes)
                .FirstOrDefault()?.Content ?? "No posts available";
            Console.WriteLine("Most liked post: " + mostLikedPost);

            // C. Posts containing the word "morning"
            Console.WriteLine("\nC. Posts containing the word 'morning':");
            posts.ForEach(p => 
            {
                if (p.Content.ToLower().Contains("morning"))
                {
                    Console.WriteLine($"Post ID: {p.Id}, Content: {p.Content}, Likes: {p.Likes}");
                }
            });

            // D. Average number of likes per post
            Console.WriteLine("\nD. Average number of likes per post");
            double averageLikes = posts.Average(p => p.Likes);
            Console.WriteLine("Average number of likes per post: " + averageLikes);

            // E. Top 3 most liked posts
            Console.WriteLine("\nE. Top 3 most liked posts");
            var top3Posts = posts
                .OrderByDescending(p => p.Likes)
                .Take(3)
                .Select(p => new { p.Id, p.Content, p.Likes });
            Console.WriteLine("Top 3 most liked posts: ");
            foreach (var post in top3Posts)
            {
                Console.WriteLine($"Post ID: {post.Id}, Content: {post.Content}, Likes: {post.Likes}");
            }


        }
    }
}
