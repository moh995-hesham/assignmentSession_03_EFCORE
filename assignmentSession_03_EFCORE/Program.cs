using assignmentSession_03_EFCORE.AirlineDBcontext;
using Microsoft.EntityFrameworkCore;

namespace assignmentSession_03_EFCORE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AirDbcontext dbcontext = new AirDbcontext();

            

            #region Q-a
            //AirLine Air = new AirLine()
            //{
            //    Name = "Egypt Air",
            //    CONT_Person = 0113654789,
            //    Address = "cairo"


            //};
            //dbcontext.Add(Air);
            //Console.WriteLine(dbcontext.Entry<AirLine>(Air).State);
            //dbcontext.SaveChanges();
            #endregion



            #region Q-b

            //Aircraft Aircr = new Aircraft()
            //{
            //    MODEL = "Model01",
            //    Capacity = 180,
            //    Name = "Egypt Air",
            //    ID_AL = 1

            //};
            //dbcontext.Add(Aircr);
            //dbcontext.SaveChanges();
            #endregion


            #region Q-c

            //Transaction transaction = new Transaction() 
            //{
            //Amount = 50000,
            //Description="Ticket",
            //AIrLine_Id = 1,

            //};
            //dbcontext.Add(transaction);
            //dbcontext.SaveChanges();

            #endregion

            #region Q-d
            //var emp = dbcontext.Employees.Where(e => e.AirLine_EMP.Name == "Egypt Air").Select(e=>e.Name);

            //foreach (var item in emp)
            //{
            //    Console.WriteLine(item);
            //}
            ////ملقتش داتا اعمل بيها 

            #endregion

            #region Q-e
            //var tra = dbcontext.Transactions.Where(e => e.AIrLine_Id == 1).Select(e => new {e.AIrLine_Id,e.Amount,e.Description });
            //foreach (var item in tra)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q-f
            //var emp = dbcontext.Employees.GroupBy(e => e.AirLine_id).Count();
            //foreach (var item in args)
            //{
            //    Console.WriteLine(item);
            //} 




            #endregion


            #region Q-g
            //var em = dbcontext.Aircrafts.FirstOrDefault(e => e.MODEL == "Model01");

            //em.Capacity = 200;
            //dbcontext.SaveChanges(); 
            #endregion

            #region Q-h
            //var tra =dbcontext.Transactions.Where(e=>e.Date.Year<200);
            //dbcontext.RemoveRange(tra);
            //dbcontext.SaveChanges(); 
            #endregion

            #region Q-i

            //Route route = new Route()
            //{ 
            //Origin="Cairo",
            //Distination="Dubai",
            //Distance=2400,
            //Classification= "International"



            //};
            //dbcontext.Add(route);
            //dbcontext.SaveChanges(); 
            #endregion

            #region Q-j
            //Aircraft_Routes aircraft_Routes = new Aircraft_Routes()
            //{
            //    Ac_Id = 1,
            //    Route_id = 1,
            //    Departure = "mode",
            //    Num_of_PAss = 5,
            //    price = 3000
            //};
            //dbcontext.Add(aircraft_Routes);
            //dbcontext.SaveChanges();
            //

            #endregion



















        }

    }
}

