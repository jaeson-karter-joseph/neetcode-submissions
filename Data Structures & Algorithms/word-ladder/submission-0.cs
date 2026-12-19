
using System;
using System.Collections.Generic;

public class Solution
{
    public int LadderLength(
        string beginWord,
        string endWord,
        IList<string> wordList)
    {
        // The destination must exist in the dictionary.
        HashSet<string> wordSet = new HashSet<string>(wordList);

        if (!wordSet.Contains(endWord))
            return 0;

        // BFS queue stores words waiting to be explored.
        Queue<string> queue = new Queue<string>();

        // Start from the beginning word.
        queue.Enqueue(beginWord);

        // We count the number of words in the sequence.
        int level = 1;

        // BFS explores transformations level by level.
        while (queue.Count > 0)
        {
            int levelSize = queue.Count;

            // Process only words belonging to this level.
            for (int i = 0; i < levelSize; i++)
            {
                string currentWord = queue.Dequeue();

                // Have we reached the destination?
                if (currentWord == endWord)
                    return level;

                char[] characters = currentWord.ToCharArray();

                // Try changing every character position.
                for (int position = 0;
                     position < characters.Length;
                     position++)
                {
                    char originalCharacter = characters[position];

                    // Try every possible lowercase character.
                    for (char replacement = 'a';
                         replacement <= 'z';
                         replacement++)
                    {
                        if (replacement == originalCharacter)
                            continue;

                        characters[position] = replacement;

                        string nextWord = new string(characters);

                        // Only explore valid, unvisited words.
                        if (wordSet.Contains(nextWord))
                        {
                            // Remove immediately to prevent revisiting.
                            wordSet.Remove(nextWord);

                            queue.Enqueue(nextWord);
                        }
                    }

                    // Restore the original character.
                    characters[position] = originalCharacter;
                }
            }

            // All words at this level are processed.
            // Every next-level transformation costs one more step.
            level++;
        }

        // Destination cannot be reached.
        return 0;
    }
}


// Complexity analysis
// Let:
// - \(N\) = number of words in the dictionary.
// - \(L\) = length of each word.
// - 26 = number of lowercase English letters.
// For every word, we try approximately \(26L\) possible transformations.
// Resource	Complexity
// Time	\(O(N \times L \times 26 \times L)\)
// Simplified time	\(O(NL^2)\)
// Space	\(O(NL)\) including stored words and queue
// The extra \(L\) factor comes from creating and hashing each generated string.
