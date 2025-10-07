using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class ECommerceSaleActivityDataItemDALC : EntityBaseDataAccess<ECommerceSaleActivityDataItem>
    {
        public ECommerceSaleActivityDataItemDALC() : base("eCommercev2") { }
        protected override ECommerceSaleActivityDataItem GetItemFromReader(IDataReader dataReader)
        {
            ECommerceSaleActivityDataItem temp = new ECommerceSaleActivityDataItem();
            temp.LegacyBankCode = dataReader.GetInt32("LegacyBankCode", 0);
            temp.PaymentTypeId = dataReader.GetByte("PaymentTypeId");
            temp.Amount = dataReader.GetDecimal("Amount");
            return temp;
        }
    }
}
