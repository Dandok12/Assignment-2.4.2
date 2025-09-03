using System;

class Program
{
    static void Main() 
        //Assignment 2.4.2 identify the biggest number
        //have the user input 3 different groups of integer 
        //build array to identify the maximum(biggest) integer to present which group it belongs to 


        //create array to hold 3 different groups or slots
        //build for loop to generate input slots for users by casting Console.Writeline => Console Readline
        //declare variable to store which slot that biggest number is willing to stored. 
        //simply loop it to find the biggest integer and outcast the Writeline
    {
        int[] nums = new int[3]; // array to hold 3 #s

            for (int i = 0; i < nums.Length; i++)
        {
            Console.WriteLine($"Input the {i + 1} numbers: ");
            nums[i] = Convert.ToInt32(Console.ReadLine());

        }

        //if first element is the largest 
        int max = nums[0];
        int position = 1; //store which num it is 

        //loop to find the largest 

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] > max)
            {
                max = nums[i];
                position = i + 1;
                break;

            }
        }
        Console.WriteLine($"The #{position} is the biggest 194among the group.");
    }

}