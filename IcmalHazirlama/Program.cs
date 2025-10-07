using CommonLibrary.ServiceClients;
using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    class Program
    {
        const string WorkingFolder = "c:\\EcommerceLogs\\IcmalHazirlama\\";
        static void Main(string[] args)
        {
            string transactionSegment = "Default";
            byte transactionCurrencyId = 1;
            int operatorID = 1;
            bool secim = false;

            DateTime icmalTarih;
            DateTime icmalBaslangic = DateTime.Today.AddDays(-2);
            DateTime icmalBitis = icmalBaslangic;
            string valueOfUserDate = null;
            try
            {
                IcmalAl(icmalBaslangic, transactionCurrencyId, transactionSegment, operatorID);
                //SaveLog(DateTime.Now, "Uygulama başladı.");
                //do
                //{
                //    //Console.WriteLine("Periyodik olarak mi (1) , tek bir gün için (2) mi almak istersiniz ?  1/2");


                //    var choice = Console.ReadLine();
                //    bool icmalSecimTur = choice == "1";

                //    bool icmalPeriyodikDurum = true;

                //    if (icmalSecimTur)
                //    {
                //        do
                //        {
                //            //Console.WriteLine("İcmal almak istediğiniz başlangiç zamanini giriniz. Format : gün/ay/yil");

                //            icmalBaslangic = TarihAl(Console.ReadLine(), icmalBaslangic);

                //            //Console.WriteLine("İcmal almak istediğiniz bitiş zamanini giriniz. Format : gün/ay/yil");

                //            icmalBitis = TarihAl(Console.ReadLine(), icmalBitis);

                //            TimeSpan fark = icmalBaslangic - icmalBitis;

                //            if (fark.TotalDays > 10)
                //            {
                //                Console.WriteLine("İcmal araliğiniz 10 günden fazla olamaz.");
                //                icmalPeriyodikDurum = false;
                //            }
                //        } while (!icmalPeriyodikDurum);

                //        for (int i = icmalBaslangic.Day - 1; i < icmalBitis.Day + 1; i++)
                //        {
                //            icmalBaslangic = icmalBaslangic.AddDays(1);
                //            IcmalAl(icmalBaslangic, transactionCurrencyId, transactionSegment, operatorID);
                //        }
                //    }
                //    else
                //    {
                //        Console.WriteLine("İcmal almak istediğiniz başlangiç zamanini giriniz. Format : gün/ay/yil");
                //        valueOfUserDate = Console.ReadLine();
                //        icmalTarih = DateTime.ParseExact(valueOfUserDate, "dd/MM/yyyy", null);

                //        IcmalAl(icmalTarih, transactionCurrencyId, transactionSegment, operatorID);
                //    }

                //    //Console.WriteLine("Yeni icmal almak ister misiniz e/h");
                //    secim = Console.ReadLine().ToLower() == "e" ? true : false;
                //}
                //while (secim);
            }
            catch (Exception ex)
            {

                Console.WriteLine("Hata mesajı : " + ex.Message);
            }


            Console.WriteLine("Programi sonlandirmak için herhangi bir tuşa basiniz...");
            Console.ReadLine();
        }

        public static DateTime TarihAl(string valueOfUserDate, DateTime secilenTarih)
        {
            while (!DateTime.TryParse(valueOfUserDate, out secilenTarih))
            {
                Console.WriteLine("İcmal almak istediğiniz zamani giriniz. Format : gün/ay/yil");
                valueOfUserDate = Console.ReadLine();
            }

            return secilenTarih;
        }

        public static void IcmalAl(DateTime icmalTarih, byte transactionCurrencyId, string transactionSegment, int operatorID)
        {
            PaymentServiceBackOfficeClient paymentServiceBackOfficeClient = PaymentServiceBackOfficeClient.GetInstance();

            Console.WriteLine("İcmal alinma işleminin başlangiç tarihi :" + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"));

            //PaymentConsolidationSummary paymentConsolidationSummary = paymentServiceBackOfficeClient.PreparePaymentConsolidation(icmalTarih, icmalTarih, transactionCurrencyId, transactionSegment, operatorID);
            Console.WriteLine(String.Format("{0} tarihi için icmal alınıyor.", icmalTarih.ToString("dd/MM/yyyy")));
            PaymentConsolidationManager paymentConsoldationManager = new PaymentConsolidationManager();

            PaymentConsolidationSummary paymentConsolidationSummary = null;

            try
            {
                paymentConsolidationSummary = paymentConsoldationManager.PreparePaymentConsolidation(icmalTarih, icmalTarih, transactionCurrencyId, transactionSegment, operatorID);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata alındı ve mesajı :" + ex.Message);
            }


            if (paymentConsolidationSummary != null)
            {
                Console.WriteLine("İcmal alindi ve kayit aşamasina geçiliyor. " + DateTime.Now);
                paymentConsoldationManager.SavePaymentConsolidation(paymentConsolidationSummary);
            }
            else
                Console.WriteLine("İcmal alinamadi.paymentConsolidationSummary datası null!!! " + DateTime.Now);

            Console.WriteLine("Kayit işlemi tamamlandi " + DateTime.Now);
        }

        //static void SaveLog(DateTime icmalTarih, string message, bool writeToConsole = false)
        //{
        //    var filenameWithoutExtension = Path.GetFileNameWithoutExtension(icmalTarih.ToShortDateString());
        //    var path = $"{WorkingFolder}{filenameWithoutExtension}";
        //    if (!Directory.Exists(path))
        //        Directory.CreateDirectory(path);

        //    var filePath = Path.Combine(path, $"{icmalTarih.ToShortDateString()}.txt");

        //    var fullMessage = $"{DateTime.Now} {message}";

        //    using (var sw = new StreamWriter(filePath, true))
        //    {
        //        sw.WriteLine(fullMessage);
        //    }

        //}
    }
}
