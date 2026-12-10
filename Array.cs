// La creacion de un array

//string [] colors = {"Red", "Blue", "Green"};
//int [] score = new int[4];

/*int[] scores = { 95, 82, 76, 91 };

foreach (int score in scores)
{
    Console.WriteLine(score);
}*/
// Set up the game
Random random = new Random();
int roundsPlayed = 8;
List<int> allScores = new List<int>();

Console.WriteLine($"Playing {roundsPlayed} rounds...\n");
// Simulate playing rounds and log every score
for (int round = 1; round  <=roundsPlayed; round++)
{
    int score = random.Next(0,101);
    allScores.Add(score);
    Console.WriteLine($"Round {round}: scored {score} points");
}
Console.WriteLine($"\nTotal rounds logged: {allScores.Count}");

// Build the Top 5 leaderboard array
allScores.Sort();
allScores.Reverse();
int [] topScores = new int [5];
for (int i = 0; i < topScores.Length; i ++)
{
    topScores[i] = allScores[i];
}
Console.WriteLine("\n Top 5 LeaderBoard");
for (int i = 0; i< topScores.Length; i++)
{
    Console.WriteLine($"{i+1}. {topScores[i]} points");
}

// Print the leaderboard