using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace IntroProgFundamentalsLoop_ChrisFrench0259182_251007
{
    // references used bing search for  "c# multi arrays", "c# navigate multi arrays", "c# assign foreground and background colours to cells in  a  multi array dynamically"
    //previous coding projects



    //Plan of action
    /*
     
     * set up array with fields that are the sprite   
     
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
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@","@"  },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@","@"  },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@","@"  },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@","@"  },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" },
                { "@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@" ,"@","@"  },

            };

        static string spriteMove;
        static ConsoleColor PlayerOn = ConsoleColor.Green;
        static string tV = ground[5, 6];
        static void Main(string[] args)
        {
            //Code

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            for (int x = 0; x < ground.GetLength(0); x++) // Rows
            {
                for (int y = 0; y < ground.GetLength(1); y++) // Columns
                {
                    Console.Write(ground[x, y] + " ");
                }
                Console.WriteLine();
            }
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("Please use W,A,S,D to move around");

            spriteMove = Console.ReadLine();
            Console.Clear();

           // game();


            Console.ReadKey(true);
            Console.Clear();
            //function to set start as center of array turn on fore ground 
            // function for array cel ref to shift up if w pressed turn off previous forground, change background  turn on new fore ground 
            // function for array cel ref to shift left if a pressed turn off previous forground, change background  turn on new fore ground 
            // function for array cel ref to shift down if s pressed turn off previous forground, change background  turn on new fore ground 
            // function for array cel ref to shift right if d pressed turn off previous forground, change background  turn on new fore ground 



            Console.ForegroundColor = ConsoleColor.Blue;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine(" This will be worked on further , i cannot do this any longer right now. ");

            Console.ForegroundColor = ConsoleColor.White;
        }
        //methods below here
        //meth1
        static void game()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            for (int x = 0; x < ground.GetLength(0); x++) // Rows
            {


                for (int y = 0; y < ground.GetLength(1); y++) // Columns
                {

                    /*if (ground[x, y] == tV)
                    {
                        // Change the foreground color for the target value
                        Console.ForegroundColor = PlayerOn;
                    }
                    else
                    {
                        // Reset to the default color for other values
                        Console.ResetColor();

                    */


                        Console.Write(ground[x, y] + " ");
                    }
              
                Console.WriteLine();

                    //   Console.ForegroundColor = ConsoleColor.Green;
                    // Console.BackgroundColor = ConsoleColor.DarkYellow;
                }

            }
        /*
         * 
        // Initial character position
        int x = 10;
        int y = 5;
        char character = '*';

        // Set up the console
        Console.Clear();
        Console.CursorVisible = false;

        Console.WriteLine("Use arrow keys to move. Press 'Q' to quit.");

        // Game loop
        while (true)
        {
            // Redraw the screen to clear the previous character
            Console.Clear();

            // Set the new cursor position and write the character
            Console.SetCursorPosition(x, y);
            Console.Write(character);

            // Check for key presses
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                // Handle key presses
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        if (y > 0) y--;
                        break;
                    case ConsoleKey.DownArrow:
                        if (y < Console.WindowHeight - 1) y++;
                        break;
                    case ConsoleKey.LeftArrow:
                        if (x > 0) x--;
                        break;
                    case ConsoleKey.RightArrow:
                        if (x < Console.WindowWidth - 1) x++;
                        break;
                    case ConsoleKey.Q:
                        // Exit the application
                        return;
                }
            }
            // Control the frame rate
            Thread.Sleep(50);
        }


        {
    public partial class Form1 : Form
    {
        private Label characterLabel;
        private const int moveSpeed = 5;

        public Form1()
        {
            InitializeComponent();

            // Set up the label to be moved
            characterLabel = new Label
            {
                Text = "*",
                Font = new Font("Arial", 24, FontStyle.Bold),
                Location = new Point(50, 50),
                AutoSize = true
            };
            this.Controls.Add(characterLabel);
            
            // Allow the form to receive key events
            this.KeyPreview = true;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    characterLabel.Top -= moveSpeed;
                    break;
                case Keys.Down:
                    characterLabel.Top += moveSpeed;
                    break;
                case Keys.Left:
                    characterLabel.Left -= moveSpeed;
                    break;
                case Keys.Right:
                    characterLabel.Left += moveSpeed;
                    break;
            }
        }

        */


    }



}

