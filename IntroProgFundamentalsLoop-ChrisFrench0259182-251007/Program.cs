using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroProgFundamentalsLoop_ChrisFrench0259182_251007
{
    // references used bing search for  "c# multi arrays"
    //previous coding projects



    //Plan of action
    /*
     
     * set up array with fielsd that are the sprite   
     
     * change back ground and fore ground colours as the same ,
     
     * choose starting array field and change fore ground to make the sprite visible . 
     
     * when pressing w: move up one row in array, a: laft one column in array s : down d: right 
     
     *  change fore grond and back ground in previous index to another trail colour   
     
     *  change fore ground color to same visible colour. 
    
     * do the list function that tracks locations and removes them so if you go back to previously 
       visited location it ends application
     */

    internal class Program
    {
        //varibles
         static string[,] ground = {
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
               
            };

        static string sprite = "@";


        static void Main(string[] args)
        {
            //Code

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            for (int i = 0; i < ground.GetLength(0); i++) // Rows
            {
                for (int j = 0; j < ground.GetLength(1); j++) // Columns
                {
                    Console.Write(ground[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.BackgroundColor = ConsoleColor.Black;









        }
        //methods below here
    
    
    
    
    
    }



}
