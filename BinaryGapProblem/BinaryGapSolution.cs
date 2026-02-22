using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinaryGapProblem
{
    public  class BinaryGapSolution
    {
        public  int BinaryGap(int n)
        {
            int finalDistance = 0;
            int initalDistance = 0;
            int potentialDistance = 0;
            int neededNums = 1;
            string finalBinary = "";
            while (n > 0)
            {
                int x = n / 2;
                int remainder = n % 2;
                if (remainder == 0)
                {
                    finalBinary = finalBinary + "0";

                    if (neededNums == 0)
                    {

                        potentialDistance++;
                    }
                }
                else
                {
                    finalBinary = finalBinary + "1";

                    if (neededNums > 0)
                    {
                        neededNums--;

                    }
                    else
                    {
                        initalDistance = potentialDistance + 1;
                        if (finalDistance < initalDistance)
                        {
                            finalDistance = initalDistance;
                        }

                        potentialDistance = 0;
                    }

                }
                n = n - remainder;
                n = (n / 2);
            }

            return finalDistance;
        }

       

    }
}
