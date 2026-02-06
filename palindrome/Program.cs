



int score = 0;
bool its_fristRond = true;
bool GameOver=false;
while (!GameOver)
{
    if (its_fristRond)
    {
        Console.WriteLine("WHAT'S your word ?");
       its_fristRond = false;
    }

    else 
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("what else?");
        Console.ResetColor();

    }
    string final_word = "";   
    string input_word = "";
    input_word = Console.ReadLine();
    char[] letters = input_word.ToCharArray();
    for (int i = letters.Length - 1; i >= 0; i--)
    {
        final_word = final_word + letters[i];
    }
    if (final_word == input_word)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Beep();
        Console.WriteLine("**nice!**");
        Console.ResetColor();
        score++;

    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Beep(); Console.WriteLine("you MF LOSER"); Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("hahahaha"); Console.ResetColor();
        break;

    }
}
