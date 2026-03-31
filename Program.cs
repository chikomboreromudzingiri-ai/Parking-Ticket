using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingTicket
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Console.Write("Enter your name: ");
            string sName = Console.ReadLine();

            Console.Write("Enter your student Number: ");
            double dStudentNo = double.Parse(Console.ReadLine());

            Console.Write("Enter your faculty: ");
            string sFaculty = Console.ReadLine();

            Console.Write("Enter your Vihicle Registation Number: ");
            string sVihicleReg = Console.ReadLine();

            Console.Write("Enter your vihicle type: ");
            string sVihicleType = Console.ReadLine();

            Console.Write("Enter the duration of permit(months): ");
            int iPermitDuration = int.Parse(Console.ReadLine());
            


            decimal mMonthlyrate = 0;

            switch (sVihicleType)
            {
                case "Car":
                    Console.WriteLine("Car");
                    mMonthlyrate = 185.50m;
                    break;
                case "Motorcycle":
                    Console.WriteLine("Motorcycle");
                    mMonthlyrate = 95.00m;
                    break;
                case "Bus":
                    Console.WriteLine("Bus");
                    mMonthlyrate =350.00m;
                    break;




                default:
                    Console.WriteLine("Invalid vehicle type entered");
                    break;
            }

            decimal mTotalPermitfee = mMonthlyrate * (decimal)iPermitDuration;
            Console.Clear();

            string sMessage = "\n";
            decimal mDiscount = 0;
            decimal mLoyaltyBonus = 100.00m;
            if (mTotalPermitfee>1500)
            {
               
                mDiscount = mTotalPermitfee * 0.20m;
                if (iPermitDuration == 12)
                {
                    sMessage += "Congratulations! You qualify for a 20% discount" + "\nYou also qualify for a loyalty bonus of 100.00!"+"\nLoyalty Bonus:  "+mLoyaltyBonus.ToString("C");
                }
                else if (iPermitDuration<12)
                {
                    sMessage += "Unfortunately You do not qualify for the loyalty bonus";
                }
                sMessage += "\nDiscount:      20%";
            }
            else if (mTotalPermitfee>750&&mTotalPermitfee<=1500)
            {
                mDiscount = mTotalPermitfee * 0.10m;
                sMessage += "Discount:        10%";
               
            }
            else
            {
                mDiscount = mTotalPermitfee*0.00m;
                sMessage += "Discount:       None";
            }

            decimal mAmountDue =mTotalPermitfee-mDiscount;


            //Output

            Console.WriteLine("===========================================");
            Console.WriteLine("      UFS PARKING PERMIT RECEIPT           ");
            Console.WriteLine("===========================================");

            Console.WriteLine("Student:        "+sName);
            Console.WriteLine("Student No:     "+dStudentNo.ToString());
            Console.WriteLine("Faculty:        "+sFaculty);
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Vehicle Reg:    "+sVihicleReg);
            Console.WriteLine("Vehicle Type:   "+sVihicleType);
            Console.WriteLine("Months:         "+iPermitDuration.ToString());
            Console.WriteLine("Monthly Rate    "+mMonthlyrate.ToString("C"));
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Permit Fee:     "+mTotalPermitfee.ToString("C"));
            Console.WriteLine(sMessage);
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Amount Due:     "+mAmountDue.ToString("C"));
            Console.WriteLine("===========================================");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
