using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentConsolidationItemProvider
    {
        private static volatile PaymentConsolidationItemProvider instance;
        private static volatile PaymentConsolidationItemDALC dalc;
        private static object syncRoot = new object();

        public PaymentConsolidationItemProvider()
        {
            dalc = new PaymentConsolidationItemDALC();
        }

        public static PaymentConsolidationItemProvider GetInstance()
        {
            if (instance == null)
                lock (syncRoot)
                    if (instance == null)
                        instance = new PaymentConsolidationItemProvider();
            return instance;
        }

        public PaymentConsolidationItem GetPaymentConsolidationItem(int paymentConsolidationItemId)
        {
            return dalc.GetPaymentConsolidationItem(paymentConsolidationItemId);
        }


        public List<PaymentConsolidationItem> GetPaymentConsolidationItemListByPaymentConsolidationId(int paymentConsolidationItemId)
        {
            return dalc.GetPaymentConsolidationItemListByPaymentConsolidationId(paymentConsolidationItemId);
        }

        public PaymentConsolidationItem InsertPaymentConsolidationItem(PaymentConsolidationItem paymentConsolidationItem)
        {
            paymentConsolidationItem = dalc.InsertPaymentConsolidationItem(paymentConsolidationItem);
            if (paymentConsolidationItem.PaymentConsolidationItemId <= 0)
                return null;
            return paymentConsolidationItem;
        }

        public bool UpdatePaymentConsolidationItem(PaymentConsolidationItem paymentConsolidationItem)
        {
            return dalc.UpdatePaymentConsolidationItem(paymentConsolidationItem);
        }
    }
}
