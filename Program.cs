using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_32
{
    internal class Program
    {
        class Team
        {
            public string Name;
            public int Points;
            public int GoalsFor;
            public int GoalsAgainst;

            public Team(string name)
            {
                Name = name;
                Points = 0;
                GoalsFor = 0;
                GoalsAgainst = 0;
            }

            public void AddMatch(int goalsFor, int goalsAgainst)
            {
                GoalsFor += goalsFor;
                GoalsAgainst += goalsAgainst;

                if (goalsFor > goalsAgainst) Points += 3;
                else if (goalsFor == goalsAgainst) Points += 1;

            }

            public int GoalDifference()
            {
                return GoalsFor - GoalsAgainst;
            }
        }

        static void Main()
        {
            List<Team> teams = new List<Team>()
        {
            new Team("Lions"),
            new Team("Tigers"),
            new Team("Bears"),
            new Team("Wolves")
        };

            string[] results = {
            "Lions-Tigers: 2-1",
            "Bears-Wolves: 0-0",
            "Lions-Bears: 1-3",
            "Tigers-Wolves: 2-2",
            "Lions-Wolves: 1-1"
        };

            foreach (string line in results)
            {
                try
                {
                    string[] parts = line.Split(':');
                    string[] names = parts[0].Split('-');
                    string[] scores = parts[1].Split('-');

                    string teamAName = names[0].Trim();
                    string teamBName = names[1].Trim();
                    int goalsA = int.Parse(scores[0]);
                    int goalsB = int.Parse(scores[1]);

                    Team teamA = teams.FirstOrDefault(t => t.Name == teamAName);
                    Team teamB = teams.FirstOrDefault(t => t.Name == teamBName);

                    if (teamA != null && teamB != null)
                    {
                        teamA.AddMatch(goalsA, goalsB);
                        teamB.AddMatch(goalsB, goalsA);
                    }
                    else
                    {
                        Console.WriteLine("Invalid match ignored: " + line);
                    }
                }
                catch
                {
                    Console.WriteLine("Malformed line ignored: " + line);
                }
            }

            var standings = teams
                .OrderByDescending(t => t.Points)
                .ThenByDescending(t => t.GoalDifference())
                .ThenBy(t => t.Name)
                .ToList();

            Console.WriteLine("\n Tournament Standings ");
            foreach (var t in standings)
            {
                Console.WriteLine($"{t.Name,-10} | Points: {t.Points} | GD: {t.GoalDifference()}");
            }
        }
    }
}
        


