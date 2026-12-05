//I'm Benjamin Lopez Gonzalez and my features for this project was to add a system of leveling up (1 level per 1000 points) 
//and get Rank Titles depending of the level,made EternalGoal to track and display the total numbers of times completed
// added negative goals where you can lose points for not break bad habits
// and added a "Progress Goal" to make progress towards a large goal, users log custom increments, earn proportional
//points per unit, see a completion percentage, and receive a bonus at 100%

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}