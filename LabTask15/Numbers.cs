using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabTask15
{
    public class Numbers
    {
        public async Task BigNum()
        {
           List<int> numbers = new List<int> { 3, 7, 12, 5, 20 };

            for (int i = 0; i < numbers.Count; i++)
            { 
                if (numbers[i] > 10)
                {
                    Console.WriteLine(numbers[i]);

                }

            }
            await Task.CompletedTask;

        }
    }
}
