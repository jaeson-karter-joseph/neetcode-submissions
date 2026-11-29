
public class TimeMap
{
    private Dictionary<string, List<(int timestamp, string value)>> set;

    public TimeMap()
    {
        set = new();
    }

    public void Set(string key, string value, int timestamp)
    {
        if (!set.ContainsKey(key))
        {
            set[key] = new List<(int timestamp, string value)>();
        }

        set[key].Add((timestamp, value));
    }

    public string Get(string key, int timestamp)
    {
        // 1. Check whether the key exists
        if (!set.ContainsKey(key))
        {
            return "";
        }

        // 2. Get the list of timestamp-value pairs
        List<(int timestamp, string value)> list = set[key];

        // 3. Initialize binary search
        int left = 0;
        int right = list.Count - 1;
        int result = -1;

        // 4. Find the rightmost timestamp <= requested timestamp
        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (list[mid].timestamp <= timestamp)
            {
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        // 5. Return the matching value
        return result == -1 ? "" : list[result].value;
    }
}
