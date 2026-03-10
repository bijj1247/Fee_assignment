using System;
namespace Fee
{
    class program
    {
        static void feeCalculation()
        {
            double[] fees = new double[5];
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Enter fees of student " + (i + 1) + ": ");
                double fee = Convert.ToDouble(Console.ReadLine());

                while (fee < 5000 || fee > 10000)
                {
                    Console.Write("Re-enter fees for student " + (i + 1) + "it must be between 5k and 10k: ");
                    fee = Convert.ToDouble(Console.ReadLine());
                }

                fees[i] = fee;
            }
            double[] newFee = ApplyDiscount(fees);
            Console.WriteLine("\nFees after discount:");
            for (int i = 0; i < newFee.Length; i++)
            {
                Console.WriteLine("Student " + (i + 1) + " Fees: " + newFee[i]);
            }

        }
        static double[] ApplyDiscount(double[] fees)
        {
            for (int i = 0; i < fees.Length; i++)
            {
                if (fees[i] > 7000)
                {
                    Console.WriteLine("Student " + (i + 1) + " is eligible for 5% discount.");
                    fees[i] = fees[i] - (fees[i] * 0.05);
                }
            }
            return fees;
        }
        public static void Main(string[] args)
        {
            feeCalculation();
        }
    }
}
