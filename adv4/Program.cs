using System.Collections;

namespace adv4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            int[] arr = { 1, 2, 2, 3, 1, 4, 2, 3 };
            var frequency = CountFrequency(arr);

            Console.WriteLine("Frequency of each number:");
            foreach (var kvp in frequency)
                Console.WriteLine($"{kvp.Key} appears {kvp.Value} times");
        }

        static Dictionary<int, int> CountFrequency(int[] arr)
        {
            var freq = new Dictionary<int, int>();
            foreach (int num in arr)
            {
                if (freq.ContainsKey(num))
                    freq[num]++;
                else
                    freq[num] = 1;
            }
            return freq;
            #endregion
            #region 2
            var dict = new Dictionary<string, int>()
        {
            {"A", 5},
            {"B", 10},
            {"C", 7}
        };

            string keyMax = FindKeyWithMaxValue(dict);
            Console.WriteLine($"Key with the highest value: {keyMax}");
        }

        static string FindKeyWithMaxValue(Dictionary<string, int> dict)
        {
            string keyWithMax = null;
            int maxValue = int.MinValue;

            foreach (var kvp in dict)
            {
                if (kvp.Value > maxValue)
                {
                    maxValue = kvp.Value;
                    keyWithMax = kvp.Key;
                }
            }
            return keyWithMax;
            #endregion 
            #region 3
            var dict1 = new Dictionary<string, string>()
        {
            {"key1", "apple"},
            {"key2", "banana"},
            {"key3", "apple"}
        };

            Console.WriteLine("Enter the target value to find associated keys:");
            string targetValue = Console.ReadLine();

            var keysFound = FindKeysByValue(dict1, targetValue);

            if (keysFound.Count == 0)
                Console.WriteLine("Key not found");
            else
                foreach (var key in keysFound)
                    Console.WriteLine(key);
        }

        static List<string> FindKeysByValue(Dictionary<string, string> dict, string targetValue)
        {
            var keys = new List<string>();
            foreach (var kvp in dict)
            {
                if (kvp.Value == targetValue)
                    keys.Add(kvp.Key);
            }
            return keys;
            #endregion
            #region 4
            string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };
            var groupedAnagrams = GroupAnagrams(words);

            Console.WriteLine("Grouped Anagrams:");
            foreach (var group in groupedAnagrams)
            {
                Console.WriteLine(string.Join(", ", group));
            }
        }

        static List<List<string>> GroupAnagrams(string[] strs)
        {
            var dict = new Dictionary<string, List<string>>();

            foreach (var word in strs)
            {

                char[] chars = word.ToCharArray();
                Array.Sort(chars);
                string key = new string(chars);

                if (!dict.ContainsKey(key))
                    dict[key] = new List<string>();

                dict[key].Add(word);
            }

            return dict.Values.ToList();
            #endregion
            #region 5
            int[] nums = { 1, 2, 3, 4, 2 };

            if (ContainsDuplicates(nums))
                Console.WriteLine("Array contains duplicates");
            else
                Console.WriteLine("No duplicates found");
        }

        static bool ContainsDuplicates(int[] nums)
        {
            var set = new HashSet<int>();

            foreach (int num in nums)
            {
                if (set.Contains(num))
                    return true;
                set.Add(num);
            }

            return false;
            #endregion
            #region 6
            var students = new SortedDictionary<int, string>();

            students.Add(101, "Alice");
            students.Add(103, "Charlie");
            students.Add(102, "Bob");

            Console.WriteLine("Students after adding:");
            foreach (var kvp in students)
            {
                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
            }
            students.Remove(103);

            Console.WriteLine("\nStudents after removing ID 103:");
            foreach (var kvp in students)
            {
                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
            }
            int searchID = 102;
            if (students.TryGetValue(searchID, out string name))
                Console.WriteLine($"\nStudent with ID {searchID}: {name}");
            else
                Console.WriteLine($"\nStudent with ID {searchID} not found");
            #endregion    
            #region 7
            SortedList employeeDirectory = new SortedList();

            employeeDirectory.Add(101, "Alice");
            employeeDirectory.Add(103, "Charlie");
            employeeDirectory.Add(102, "Bob");

            Console.WriteLine("Employee Directory (sorted by ID):");
            foreach (DictionaryEntry entry in employeeDirectory)
            {
                Console.WriteLine($"ID: {entry.Key}, Name: {entry.Value}");
            }

            int searchID1 = 102;
            if (employeeDirectory.ContainsKey(searchID1))
                Console.WriteLine($"\nEmployee with ID {searchID1}: {employeeDirectory[searchID1]}");
            else
                Console.WriteLine($"\nEmployee with ID {searchID1} not found");
            #endregion
            #region 8
            int N = 10;
            int[] arr = { 1, 2, 4, 6, 7, 9 }; // Missing: 3, 5, 8, 10
            var missingNumbers = FindMissingNumbers(arr, N);

            Console.WriteLine("Missing numbers:");
            Console.WriteLine(string.Join(", ", missingNumbers));
        }

        static List<int> FindMissingNumbers(int[] arr, int N)
        {
            var numbersSet = new HashSet<int>(arr);
            var missing = new List<int>();

            for (int i = 1; i <= N; i++)
            {
                if (!numbersSet.Contains(i))
                    missing.Add(i);
            }

            return missing;
            #endregion
            #region 9
            static void Main()
            {
                List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
                HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

                Console.WriteLine("Unique numbers:");
                foreach (int num in uniqueNumbers)
                    Console.WriteLine(num);
                #endregion
                #region 10
                Hashtable original = new Hashtable();
                original.Add("A", 1);
                original.Add("B", 2);
                original.Add("C", 3);

                Hashtable swapped = new Hashtable();
                foreach (DictionaryEntry entry in original)
                {
                    swapped.Add(entry.Value, entry.Key);
                }

                Console.WriteLine("Swapped Hashtable:");
                foreach (DictionaryEntry entry in swapped)
                {
                    Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
                }
                #endregion
                #region 11
                HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4 };
                HashSet<int> set2 = new HashSet<int> { 3, 4, 5, 6 };

                set1.UnionWith(set2);

                Console.WriteLine("Union of set1 and set2:");
                foreach (int num in set1)
                    Console.WriteLine(num);
                #endregion

                #region 12
                var dict = new Dictionary<string, int>()
        {
            {"apple", 1},
            {"animal", 2},
            {"airport", 3},
            {"banana", 4}
        };

                Console.WriteLine("Enter a target character:");
                char targetChar = Console.ReadLine()[0]; 

                int count = CountKeysStartingWith(dict, targetChar);
                Console.WriteLine($"Number of keys starting with '{targetChar}': {count}");
            }

            static int CountKeysStartingWith(Dictionary<string, int> dict, char targetChar)
            {
                int count = 0;
                foreach (var key in dict.Keys)
                {
                    if (!string.IsNullOrEmpty(key) && key[0] == targetChar)
                        count++;
                }
                return count;
                #endregion
            }
    }
}
