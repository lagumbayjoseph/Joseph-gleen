using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAGUMBAY_ACTIVITY_3_Two_Dimensional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare and initialize a 3x2 2D array of songs
            string[,] songs = new string[3, 2]
            {
                { "Perfect", "Ed Sheeran" },//song about string
                { "Blinding Lights", "The Weeknd" },//this is about for declare
                { "Shape of You", "Ed Sheeran" }//this is my array song
            };

            // Display table header
            //they are also connect to a song list to 0 to 5 and title to artist
            Console.WriteLine("SONG LIST");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("{0,-5}{1,-20}{2,-15}", "No.", "Song Title", "Artist");
            Console.WriteLine("-----------------------------------");

            // Loop to display array elements
            for (int i = 0; i < 3; i++)
            {
                Console.Write("{0,-5}", i + 1);
                for (int j = 0; j < 2; j++)
                {
                    Console.Write("{0,-20}", songs[i, j]);
                }
                Console.WriteLine();
            }

            Console.WriteLine("this is the song list");
            Console.ReadKey();
        }
    }
}
    

        
