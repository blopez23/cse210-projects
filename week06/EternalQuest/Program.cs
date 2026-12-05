//I'm Benjamin Lopez Gonzalez and my features for this project was to add a system of leveling up (1 level per 1000 points) 
//and get Rank Titles depending of the level,made EternalGoal to track and display the total numbers of times completed, the symbol in list is [∞] by default
// added negative goals where you can lose points for doing bad habits or not breaking them the symbol in list is [!] by default
// and added a "Progress Goal" to make progress towards a large goal, users log custom increments, earn proportional
//points per unit, see a completion percentage, and receive a bonus at 100% when completed

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}