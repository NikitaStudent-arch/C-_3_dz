using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace C__3_dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            Console.InputEncoding = System.Text.Encoding.Unicode;

            //Console.Write("Input word: ");
            //string word = Console.ReadLine();
            //Console.Write("Input key: ");
            //int key = int.Parse(Console.ReadLine());
            //StringBuilder str1 = new StringBuilder(word);
            //StringBuilder str2 = new StringBuilder(word);
            //for (int i = 0; i < str1.Length; i++)
            //{
            //    str1[i] = (char)(str1[i] + key);
            //}
            //for (int i = 0; i < str2.Length; i++)
            //{
            //    str2[i] = (char)(str2[i] + (0-key));
            //}
            //Console.WriteLine($"Cipher: {str1}");
            //Console.WriteLine($"Dechipher: {str2}");



            //Console.Write("Input expression: ");
            //string expression = Console.ReadLine();
            //char[] sep = "+-".ToCharArray();
            //string[] numbers = expression.Split(sep, StringSplitOptions.RemoveEmptyEntries);
            //char[] operators = new char[100];
            //int operators_index = 0;
            //foreach (char c in expression)
            //{
            //    if(c == '+' || c == '-')
            //    {
            //        operators[operators_index] = c;
            //        operators_index++;
            //    }
            //}
            //int result = int.Parse(numbers[0]);
            //for (int i = 0; i < operators_index; i++)
            //{
            //    int next_number = int.Parse(numbers[i + 1]);
            //    if (operators[i] == '+') result += next_number;
            //    else result -= next_number;
            //}
            //Console.WriteLine($"Result: {result}");



            //Console.Write("Input text: ");
            //string text = Console.ReadLine();
            //string sep = ". ";
            //string[] texts = text.Split(sep, StringSplitOptions.RemoveEmptyEntries);
            //char[] text_line = new char[100];
            //for (int i = 0; i < texts.Length; i++)
            //{
            //    text_line = texts[i].ToCharArray();
            //    text_line[0] = char.ToUpper(text_line[0]);
            //    Console.WriteLine(text_line);
            //}



            //Console.Write("Input text: ");
            //string text = Console.ReadLine();
            //Console.WriteLine(text);
            //string ban = "die";
            //text = text.Replace(ban, new string('*', ban.Length));
            //Console.WriteLine(text);
        }
    }
}
