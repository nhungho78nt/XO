using System;

 class Program
{

    static char[,] board = new char[3, 3]; 
    static Random rand = new Random();

   public static void Main (string[] args)
  
    {
       
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
                board[r, c] = ' ';

        bool playerTurn = true; 
        int moves = 0;

        while (true)
        {
            Console.Clear();
            PrintBoard();

            if (playerTurn)
            {
                Console.WriteLine("Lượt của bạn (X). Nhập hàng và cột (1-3, cách nhau bởi dấu cách):");
                int row, col;
                while (true)
                {
                    string[] input = Console.ReadLine().Split();
                    if (input.Length == 2 &&
                        int.TryParse(input[0], out row) &&
                        int.TryParse(input[1], out col) &&
                        row >= 1 && row <= 3 && col >= 1 && col <= 3 &&
                        board[row - 1, col - 1] == ' ')
                    {
                        board[row - 1, col - 1] = 'X';
                        break;
                    }
                    Console.WriteLine("Ô không hợp lệ, vui lòng nhập lại:");
                }
            }
            else
            {
                Console.WriteLine("Máy (O) đang suy nghĩ...");
                System.Threading.Thread.Sleep(700);

               
                int row, col;
                do
                {
                    row = rand.Next(0, 3);
                    col = rand.Next(0, 3);
                } while (board[row, col] != ' ');

                board[row, col] = 'O';
            }

            moves++;

           
            if (CheckWin(playerTurn ? 'X' : 'O'))
            {
                Console.Clear();
                PrintBoard();
                Console.WriteLine(playerTurn ? "Bạn thắng! 🎉🎉🎉🎉🎉" : "Máy thắng! 🤖");
                break;
            }
            else if (moves == 9)
            {
                Console.Clear();
                PrintBoard();
                Console.WriteLine("Hòa!");
                break;
            }

           
            playerTurn = !playerTurn;
        }
    }

    static void PrintBoard()
    {
        for (int r = 0; r < 3; r++)
        {
            Console.WriteLine($" {board[r, 0]} | {board[r, 1]} | {board[r, 2]} ");
            if (r < 2) Console.WriteLine("---+---+---");
        }
    }

    static bool CheckWin(char player)
    {
       
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
                return true;
            if (board[0, i] == player && board[1, i] == player && board[2, i] == player)
                return true;
        }
        
        if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            return true;
        if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            return true;

        return false;
    }
  }


    
