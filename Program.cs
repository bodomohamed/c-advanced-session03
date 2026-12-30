namespace Assignment12;

internal class Program
{
    static void Main(string[] args)
    {
        #region Exercise 1 

        // Create a List with initial grades
        List<int> grades = new List<int>
        {
            85, 92, 78, 95, 88, 70, 100, 65
        };

        // 1. Print the collection
        Console.WriteLine("Grades:");

        foreach (int grade in grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();

        // 2. Print Count, First and Last grade
        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First Grade: " + grades[0]);
        Console.WriteLine("Last Grade: " + grades[grades.Count - 1]);

        // 3. Sort the grades ascending
        grades.Sort();

        Console.WriteLine("Sorted Grades:");

        foreach (int grade in grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();

        // 4. Get the first grade above 90
        int firstAbove90 = grades.Find(x => x > 90);

        Console.WriteLine("First Grade Above 90: " + firstAbove90);

        // 5. Get all grades below 75
        List<int> failingGrades = grades.FindAll(x => x < 75);

        Console.WriteLine("Failing Grades:");

        foreach (int grade in failingGrades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();

        // 6. Remove all failing grades
        grades.RemoveAll(x => x < 75);

        Console.WriteLine("Grades After Removing Failing Grades:");

        foreach (int grade in grades)
        {
            Console.Write(grade + " ");
        }

        Console.WriteLine();

        // 7. Check if any grade equals 100
        bool has100 = grades.Contains(100);

        Console.WriteLine("Does any grade equal 100? " + has100);

        // 8. Create a List<string> where each grade becomes "Grade: X"
        List<string> gradeDescriptions = new List<string>();

        foreach (int grade in grades)
        {
            gradeDescriptions.Add("Grade: " + grade);
        }

        Console.WriteLine("Grade Descriptions:");

        foreach (string item in gradeDescriptions)
        {
            Console.WriteLine(item);
        }

        #endregion


        #region Exercise 2 

        // SortedDictionary automatically sorts entries by key
        SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

        // 1. Add players
        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");

        // 2. Print all entries
        Console.WriteLine("\nLeaderboard:");

        foreach (KeyValuePair<int, string> player in leaderboard)
        {
            Console.WriteLine(player.Key + " = " + player.Value);
        }

        // 3. Access the first key and first value
        Console.WriteLine("First Key: " + leaderboard.First().Key);
        Console.WriteLine("First Value: " + leaderboard.First().Value);

        // 4. Check if score 500 exists
        bool exists = leaderboard.ContainsKey(500);

        Console.WriteLine("Does score 500 exist? " + exists);

        // 5. Safely get the player with score 999
        if (leaderboard.TryGetValue(999, out string playerName))
        {
            Console.WriteLine("Player: " + playerName);
        }
        else
        {
            Console.WriteLine("Player with score 999 not found.");
        }

        // TryGetValue returns false if the key doesn't exist.
        // It avoids an exception from accessing a missing key.

        // 6. Remove the player with score 200
        leaderboard.Remove(200);

        Console.WriteLine("Leaderboard After Removing Score 200:");

        foreach (KeyValuePair<int, string> player in leaderboard)
        {
            Console.WriteLine(player.Key + " = " + player.Value);
        }

        #endregion


        #region Exercise 3 

        // 1. Create a Dictionary with 4 contacts
        Dictionary<string, string> phoneBook =
            new Dictionary<string, string>();

        phoneBook.Add("Ahmed", "01011111111");
        phoneBook.Add("Sara", "01022222222");
        phoneBook.Add("Mona", "01033333333");
        phoneBook.Add("Ali", "01044444444");

        // 2. Add a new contact using [] syntax
        phoneBook["Omar"] = "01055555555";

        // The indexer adds a new key or updates an existing key.

        // 3. Try adding a duplicate using Add()
        try
        {
            phoneBook.Add("Ahmed", "01099999999");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Add Error: " + ex.Message);
        }

        

        // 4. Try adding a duplicate using TryAdd()
        bool added = phoneBook.TryAdd("Ahmed", "01088888888");

        Console.WriteLine("TryAdd succeeded? " + added);

        // TryAdd returns false if the key already exists.
        // It does not throw an exception for duplicate keys.

        // 5. Search for a contact that doesn't exist
        bool found = phoneBook.ContainsKey("Khaled");

        Console.WriteLine("Khaled Exists? " + found);

        // 6. Get a contact with a fallback of "Not Found"
        string phoneNumber;

        if (!phoneBook.TryGetValue("Khaled", out phoneNumber))
        {
            phoneNumber = "Not Found";
        }

        Console.WriteLine("Khaled Phone: " + phoneNumber);

        // 7. Print all Keys on one line
        Console.WriteLine("\nAll Keys:");

        foreach (string name in phoneBook.Keys)
        {
            Console.Write(name + " ");
        }

        // Print all Values on another line
        Console.WriteLine("\nAll Values:");

        foreach (string number in phoneBook.Values)
        {
            Console.Write(number + " ");
        }

        Console.WriteLine();

        #endregion


        #region Exercise 4 

        // 1. Create HashSet with case-insensitive comparer
        HashSet<string> emails =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 2. Add emails
        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");

        // 3. Print Count
        Console.WriteLine("\nUnique Email Count: " + emails.Count);

        // Count = 2
        // Because HashSet does not allow duplicates.
        // OrdinalIgnoreCase treats uppercase and lowercase
        // versions of the same email as equal.

        // 4. Create Set A and Set B
        HashSet<int> setA = new HashSet<int>
        {
            1, 2, 3, 4, 5
        };

        HashSet<int> setB = new HashSet<int>
        {
            4, 5, 6, 7, 8
        };

        // 5. UnionWith
        // Use a copy to keep the original sets unchanged
        HashSet<int> unionSet = new HashSet<int>(setA);

        unionSet.UnionWith(setB);

        Console.WriteLine("\nUnion:");

        foreach (int number in unionSet)
        {
            Console.Write(number + " ");
        }

        // Union = {1,2,3,4,5,6,7,8}
        // Combines all unique elements from both sets.

        // IntersectWith
        HashSet<int> intersectSet = new HashSet<int>(setA);

        intersectSet.IntersectWith(setB);

        Console.WriteLine("\nIntersection:");

        foreach (int number in intersectSet)
        {
            Console.Write(number + " ");
        }

        // Intersection = {4,5}
        // Keeps only common elements.

        // ExceptWith
        HashSet<int> exceptSet = new HashSet<int>(setA);

        exceptSet.ExceptWith(setB);

        Console.WriteLine("\nExcept:");

        foreach (int number in exceptSet)
        {
            Console.Write(number + " ");
        }

        // Except = {1,2,3}
        // Removes elements that exist in Set B from Set A.

        // 6. Use IsSubsetOf
        HashSet<int> smallSet = new HashSet<int>
        {
            1, 2
        };

        bool isSubset = smallSet.IsSubsetOf(setA);

        Console.WriteLine("\nIs {1,2} a subset of Set A? " + isSubset);

        // True because all elements of smallSet exist in setA.

        #endregion


        #region Exercise 5 

        // Create a Queue
        Queue<string> printQueue = new Queue<string>();

        // Enqueue 5 documents
        printQueue.Enqueue("Report.pdf");
        printQueue.Enqueue("Invoice.pdf");
        printQueue.Enqueue("Letter.docx");
        printQueue.Enqueue("Resume.pdf");
        printQueue.Enqueue("Photo.jpg");

        // 1. Print queue contents and Count
        Console.WriteLine("\nPrint Queue:");

        foreach (string document in printQueue)
        {
            Console.WriteLine(document);
        }

        Console.WriteLine("Count: " + printQueue.Count);

        // 2. Peek to see the next document without removing it
        Console.WriteLine("Next Document: " + printQueue.Peek());

        // Peek returns the front element without removing it.

        // 3. Process the queue using Dequeue
        Console.WriteLine("\nProcessing Queue:");

        while (printQueue.Count > 0)
        {
            string document = printQueue.Dequeue();

            Console.WriteLine("Printing: " + document);
        }

        // Dequeue removes and returns the front element.

        // 4. TryDequeue on an empty queue
        bool success = printQueue.TryDequeue(out string nextDocument);

        Console.WriteLine("\nTryDequeue Success? " + success);

        // False because the queue is empty.
        // nextDocument will be null for this string queue.
        // TryDequeue does not throw an exception when empty.

        #endregion


        #region Exercise 6 

        // Create a Stack for browser history
        Stack<string> browserHistory = new Stack<string>();

        // 1. Push 5 URLs
        browserHistory.Push("google.com");
        browserHistory.Push("github.com");
        browserHistory.Push("stackoverflow.com");
        browserHistory.Push("youtube.com");
        browserHistory.Push("claude.ai");

        // 2. Peek to see the current page
        Console.WriteLine("\nCurrent Page: " + browserHistory.Peek());

        // Peek returns the top element without removing it.

        // 3. Press back 3 times using Pop
        Console.WriteLine("\nGoing Back:");

        for (int i = 0; i < 3; i++)
        {
            string leavingPage = browserHistory.Pop();

            Console.WriteLine("Leaving: " + leavingPage);
        }

        // Pop removes and returns the top element.

        // 4. Print current page after going back
        Console.WriteLine("\nCurrent Page After Back: " + browserHistory.Peek());

        // 5. TryPop on an empty stack
        // First empty the remaining stack
        browserHistory.Clear();

        bool popped = browserHistory.TryPop(out string page);

        Console.WriteLine("TryPop Success? " + popped);

        // False because the stack is empty.
        // page will be null.
        // TryPop does not throw an exception when empty.

        #endregion
    }
}
