using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoWhileLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*do-while loop : The do/while loop is a variant of the while loop. This loop will execute the code block
                              once, before checking if the condition is true, then it will repeat the loop as long as the
                              condition is true.
                              The loop will always be executed at least once, even if the condition is false,
                              because the code block is executed before the condition is tested
                      Note : In while loop first it will check for condition and then execute statements.
                             In do-while loop first it will execute statements and then it will check the condition.
             syntax : initilization;
                      do 
                      {
                        Statements;
                        Increment / Decrement;
                      }
                      While (condition); */

            //Example : printing 1 to 10 using do while loop.
            int i = 1;
            do
            {
                Console.WriteLine(i);
                i++;
            }
            while (i <= 10);
            Console.ReadLine();
        }
    }
}
