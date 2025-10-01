using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RekenmachineOOP


{
    internal class RekenFuncties
    {
           public int leesGetal()
        {
            string sGetal = Console.ReadLine();
            int iGetal = Int32.Parse(sGetal);
            return iGetal;

        }


        public int add(int iEersteGetal, int iTweedeGetal)
        {
            return iEersteGetal + iTweedeGetal;
        }
        public int subtract(int iEersteGetal, int iTweedeGetal)
        {
            return iEersteGetal - iTweedeGetal;
        }
        public int multiply(int iEersteGetal, int iTweedeGetal)
        {
            return iEersteGetal * iTweedeGetal;
        }
        public int divide(int iEersteGetal, int iTweedeGetal)
        {
            return iEersteGetal / iTweedeGetal;
        }
        public double squareRoot(int iEersteGetal)
        {
            return Math.Sqrt(iEersteGetal);
        }
        public double inverse(int iEersteGetal)
        {
            return  -iEersteGetal;
        }
        public void playBeeps(int number)
        {
            for (int i = 0; i < number; i++)
            {
                for (int j = 4000; j < 30; j += 20)
                {
                    Console.Beep(j, 10 );
                }
                Console.Beep();
            }
        }
    }
	
	}

