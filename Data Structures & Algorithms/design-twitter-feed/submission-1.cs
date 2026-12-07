
public class Twitter
{
    // Stores each user's tweets.
    // Each tweet is: (timestamp, tweetId).
    private readonly Dictionary<int, List<(int time, int tweetId)>> tweets = new();

    // Stores the users each person follows.
    private readonly Dictionary<int, HashSet<int>> following = new();

    // Every new tweet receives a larger timestamp.
    private int timestamp = 0;

    public Twitter()
    {
    }

    // Publish a new tweet.
    public void PostTweet(int userId, int tweetId)
    {
        if (!tweets.ContainsKey(userId))
        {
            tweets[userId] = new List<(int, int)>();
        }

        timestamp++;

        // Tweets are stored in chronological order.
        tweets[userId].Add((timestamp, tweetId));
    }

    // Return the 10 most recent tweets from the user
    // and everyone they follow.
    public List<int> GetNewsFeed(int userId)
    {
        var result = new List<int>();

        // A user must always see their own tweets.
        var users = new List<int> { userId };

        // Add everyone this user follows.
        if (following.ContainsKey(userId))
        {
            users.AddRange(following[userId]);
        }

        // Max heap:
        // Higher timestamp = higher priority.
        var maxHeap = new PriorityQueue<
            (int userId, int index, int time, int tweetId),
            int
        >(Comparer<int>.Create((a, b) => b.CompareTo(a)));

        // Add the newest tweet from each user's timeline.
        foreach (int currentUser in users)
        {
            if (!tweets.ContainsKey(currentUser))
                continue;

            var userTweets = tweets[currentUser];

            if (userTweets.Count == 0)
                continue;

            int index = userTweets.Count - 1;
            var tweet = userTweets[index];

            maxHeap.Enqueue(
                (currentUser, index, tweet.time, tweet.tweetId),
                tweet.time
            );
        }

        // Extract the newest tweet each time.
        while (maxHeap.Count > 0 && result.Count < 10)
        {
            var current = maxHeap.Dequeue();

            result.Add(current.tweetId);

            // Move to the previous tweet from the same user.
            int previousIndex = current.index - 1;

            if (previousIndex >= 0)
            {
                var previousTweet =
                    tweets[current.userId][previousIndex];

                maxHeap.Enqueue(
                    (
                        current.userId,
                        previousIndex,
                        previousTweet.time,
                        previousTweet.tweetId
                    ),
                    previousTweet.time
                );
            }
        }

        return result;
    }

    // Follow another user.
    public void Follow(int followerId, int followeeId)
    {
        if (!following.ContainsKey(followerId))
        {
            following[followerId] = new HashSet<int>();
        }

        following[followerId].Add(followeeId);
    }

    // Unfollow another user.
    public void Unfollow(int followerId, int followeeId)
    {
        if (following.ContainsKey(followerId))
        {
            following[followerId].Remove(followeeId);
        }
    }
}
