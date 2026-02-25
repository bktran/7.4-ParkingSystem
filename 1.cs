using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7._4_ParkingSystem
{
    internal class ParkingSystem
    {
        public int big;
        public int med;
        public int small;
        List<int[]> slots = new List<int[]>();
        List<bool?> parkingOutput = new List<bool?>();

        public ParkingSystem (int big, int med, int small)
        {
            this.big = big;
            this.med = med;
            this.small = small;
            slots.Add(new int[] { big, med, small });
            parkingOutput.Add(null);
        }

        public bool AddCar(int size)
        {
            slots.Add(new int[] { size });
            if (size < 1 || size > 3)
            {
                parkingOutput.Add(false);
                return false;
            }
            
            switch (size)
                {
                    case 1:
                        if (big == 0)
                        {
                            parkingOutput.Add(false);
                            return false;
                        }
                        else
                        {
                            big--;
                            parkingOutput.Add(true);
                            return true;
                        }
                    case 2:
                        if (med == 0)
                        {
                            parkingOutput.Add(false);
                            return false;
                        }
                        else
                        {
                            med--;
                            parkingOutput.Add(true);
                            return true;
                    }
                    case 3:
                        if (small == 0)
                        {
                            parkingOutput.Add(false);
                            return false;
                        }
                        else
                        {
                            small--;
                            parkingOutput.Add(true);
                            return true;
                    }
                }
            return false;
        }
        public void DisplayParkingOutput()
        {
            Console.Write("[ ");

            for (int i = 0; i < parkingOutput.Count; i++)
            {
                if (parkingOutput[i] == null)
                {
                    Console.Write("null");
                }
                else
                { 
                    Console.Write(parkingOutput[i].ToString().ToLower());
                }

                if (i != parkingOutput.Count - 1)
                { 
                    Console.Write(", ");
                }
            }

            Console.WriteLine(" ]");
        }

        public void DisplayParkingInput()
        {
            Console.Write("[ ");

            for (int i = 0; i < slots.Count; i++)
            {
                Console.Write("[ ");

                int[] arr = slots[i];

                for (int j = 0; j < arr.Length; j++)
                {
                    Console.Write(arr[j]);

                    if (j != arr.Length - 1)
                        Console.Write(", ");
                }

                Console.Write(" ]");

                if (i != slots.Count - 1)
                    Console.Write(", ");
            }

            Console.WriteLine(" ]");
        }
    }
}
