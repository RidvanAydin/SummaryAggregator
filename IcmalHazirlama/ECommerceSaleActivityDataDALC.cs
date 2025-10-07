using System;
using System.Collections.Generic;
using System.Data;

namespace IcmalHazirlama
{
    public class ECommerceSaleActivityDataDALC : EntityBaseDataAccess<ECommerceSaleActivityData>
    {
        public ECommerceSaleActivityDataDALC() : base("eCommercev2") { }

        protected override ECommerceSaleActivityData GetItemFromReader(IDataReader dataReader)
        {
            ECommerceSaleActivityData temp = new ECommerceSaleActivityData();
            temp.DataItemList = new List<ECommerceSaleActivityDataItem>();
            temp.TransactionCurrencyId = dataReader.GetByte("TransactionCurrencyId");
            temp.TransactionSegment = dataReader.GetString("TransactionSegment");

            LoadDomesticDefaultDataFromReader(dataReader, temp);

            return temp;
        }

        private void LoadDomesticDefaultDataFromReader(IDataReader dataReader, ECommerceSaleActivityData temp)
        {
            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemBasiFaturasiKesilmeyenOdemeler.KrediKarti", "DonemBasiFaturasiKesilmeyenOdemelerKrediKarti"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemBasiFaturasiKesilmeyenOdemeler.LCWPara", "DonemBasiFaturasiKesilmeyenOdemelerLCWPara"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemBasiFaturasiKesilmeyenOdemeler.HediyeKart", "DonemBasiFaturasiKesilmeyenOdemelerHediyeKart"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemBasiFaturasiKesilmeyenOdemeler.Mobilasistan", "DonemBasiFaturasiKesilmeyenOdemelerMobilasistan"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemBasiFaturasiKesilmeyenOdemeler.MP", "DonemBasiFaturasiKesilmeyenOdemelerMP"));

            //kuveyt
            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemBasiFaturasiKesilmeyenOdemeler.AlisverisKredisi.Lcw", "DonemBasiFaturasiKesilmeyenOdemelerAlisverisKredisiLcw"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemSonuFaturasiKesilmeyenOdemeler.KrediKarti", "DonemSonuFaturasiKesilmeyenOdemelerKrediKarti"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemSonuFaturasiKesilmeyenOdemeler.LCWPara", "DonemSonuFaturasiKesilmeyenOdemelerLCWPara"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemSonuFaturasiKesilmeyenOdemeler.HediyeKart", "DonemSonuFaturasiKesilmeyenOdemelerHediyeKart"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemSonuFaturasiKesilmeyenOdemeler.Mobilasistan", "DonemSonuFaturasiKesilmeyenOdemelerMobilasistan"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemSonuFaturasiKesilmeyenOdemeler.MP", "DonemSonuFaturasiKesilmeyenOdemelerMP"));

            //kuveyt
            temp.DataItemList.Add(BuildDataItem(dataReader, "DonemSonuFaturasiKesilmeyenOdemeler.AlisverisKredisi.Lcw", "DonemSonuFaturasiKesilmeyenOdemelerAlisverisKredisiLcw"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.Satislar", "Satislar"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.EFatura", "SatislarEFatura"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.HediyeKart", "SatislarHediyeKart"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.Kurumsal.HediyeKartSatislar", "SatislarKurumsalHediyeKart"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.Mobilasistan", "SatislarMobilasistan"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.MobilasistanCashOnStore", "SatislarMobilasistanCashOnStore"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.MobilasistanKrediKarti", "SatislarMobilasistanKrediKarti"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Satislar.MobilasistanKapidaOdeme", "SatislarMobilasistanKapidaOdeme"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoUcretleri", "KargoUcretleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.LCWPara.Iptal", "LCWParaIptal"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.HediyeKart.Iptal", "HediyeKartIptal"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Iadeler.LCWPara", "LCWParaIade"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Iadeler.HediyeKart", "HediyeKartIade"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Iadeler.MobilasistanCreditCard", "MobilasistanKrediKartiIadeleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HarcanmayiBekleyenLCWPara", "HarcanmayiBekleyenLCWPara"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KapidaOdemeTahsilat.Alacak", "ArasKapidaOdemeTahsilat"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KapidaOdemeSatislar.Borc", "ArasKapidaOdemeSatislar"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KapidaOdemeTeslimEdilenler.Alacak", "ArasKapidaOdemeTeslimEdilenler"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Iadeler.KapidaOdeme", "ArasKapidaOdemeTeslimatIadeleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiKapidaOdemeTahsilat.Alacak", "YurticiKapidaOdemeTahsilat"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiKapidaOdemeSatislar.Borc", "YurticiKapidaOdemeSatislar"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiKapidaOdemeTeslimEdilenler.Alacak", "YurticiKapidaOdemeTeslimEdilenler"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiIadeler.KapidaOdeme", "YurticiKapidaOdemeTeslimatIadeleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistKapidaOdemeTahsilat.Alacak", "KargoistKapidaOdemeTahsilat"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistKapidaOdemeSatislar.Borc", "KargoistKapidaOdemeSatislar"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistKapidaOdemeTeslimEdilenler.Alacak", "KargoistKapidaOdemeTeslimEdilenler"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistIadeler.KapidaOdeme", "KargoistKapidaOdemeTeslimatIadeleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratKapidaOdemeTahsilat.Alacak", "SuratKapidaOdemeTahsilat"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratKapidaOdemeSatislar.Borc", "SuratKapidaOdemeSatislar"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratKapidaOdemeTeslimEdilenler.Alacak", "SuratKapidaOdemeTeslimEdilenler"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratIadeler.KapidaOdeme", "SuratKapidaOdemeTeslimatIadeleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetKapidaOdemeTahsilat.Alacak", "HepsijetKapidaOdemeTahsilat"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetKapidaOdemeSatislar.Borc", "HepsijetKapidaOdemeSatislar"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetKapidaOdemeTeslimEdilenler.Alacak", "HepsijetKapidaOdemeTeslimEdilenler"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetIadeler.KapidaOdeme", "HepsijetKapidaOdemeTeslimatIadeleri"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.MPSaticiTahsilat", "MPSaticiTahsilat"));

            //kuveyt
            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.AlisverisKredisi.LCW.MP", "TahsilatlarAlisverisKredisiLCWMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.AlisverisKredisi.MP", "TahsilatlarAlisverisKredisiMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.AlisverisKredisi.Iptal.LCW.MP", "TahsilatlarAlisverisKredisiIptalLCWMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.AlisverisKredisi.Iptal.MP", "TahsilatlarAlisverisKredisiIptalMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Tahsilatlar.AlisverisKredisi.Iade.MP", "TahsilatlarAlisverisKredisiMPIade"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "Iadeler.AlisverisKredisi.Lcw", "IadelerAlisverisKredisiLcw"));//kuveyt

            temp.DataItemList.Add(BuildDataItem(dataReader, "MP.Satici.Iade", "MPSaticiIade"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "ArasKapidaOdemeSatislar.MP.Alacak", "ArasKapidaOdemeSatislarMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "ArasKapidaOdemeTeslimEdilenler.MP.Alacak", "ArasKapidaOdemeTeslimEdilenlerMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "ArasIadeler.MP.KapidaOdeme", "ArasKapidaOdemeTeslimatIadeleriMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiKapidaOdemeSatislar.MP.Alacak", "YurticiKapidaOdemeSatislarMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiKapidaOdemeTeslimEdilenler.MP.Alacak", "YurticiKapidaOdemeTeslimEdilenlerMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "YurticiIadeler.MP.KapidaOdeme", "YurticiKapidaOdemeTeslimatIadeleriMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistKapidaOdemeSatislar.MP.Alacak", "KargoistKapidaOdemeSatislarMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistKapidaOdemeTeslimEdilenler.MP.Alacak", "KargoistKapidaOdemeTeslimEdilenlerMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "KargoistIadeler.MP.KapidaOdeme", "KargoistKapidaOdemeTeslimatIadeleriMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratKapidaOdemeSatislar.MP.Alacak", "SuratKapidaOdemeSatislarMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratKapidaOdemeTeslimEdilenler.MP.Alacak", "SuratKapidaOdemeTeslimEdilenlerMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "SuratIadeler.MP.KapidaOdeme", "SuratKapidaOdemeTeslimatIadeleriMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetKapidaOdemeSatislar.MP.Alacak", "HepsijetKapidaOdemeSatislarMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetKapidaOdemeTeslimEdilenler.MP.Alacak", "HepsijetKapidaOdemeTeslimEdilenlerMP"));

            temp.DataItemList.Add(BuildDataItem(dataReader, "HepsijetIadeler.MP.KapidaOdeme", "HepsijetKapidaOdemeTeslimatIadeleriMP"));

            dataReader.NextResult();

            ECommerceSaleActivityDataItemDALC bankDataDALC = new ECommerceSaleActivityDataItemDALC();

            temp.DataItemList.AddRange(bankDataDALC.GetItems(dataReader));
        }

        private ECommerceSaleActivityDataItem BuildDataItem(IDataReader dataReader, string itemDefinitionKeyword, string columnName)
        {
            decimal amount = 0;
            dataReader.NextResult();
            if (dataReader.Read())
                amount = dataReader.GetDecimal(columnName, 0);

            return new ECommerceSaleActivityDataItem { ItemDefinitionKeyword = itemDefinitionKeyword, Amount = amount };
        }

        internal ECommerceSaleActivityData GetECommerceSaleActivityData(DateTime periodBeginDate, DateTime periodEndDate, byte transactionCurrencyId, string transactionSegment)
        {
            var periodBeginDateForSql = periodBeginDate.ToString("yyyy-MM-dd");
            var periodEndDateForSql = periodEndDate.ToString("yyyy-MM-dd");
            return base.GetEntity("[PaymentService].[usp_PaymentConsolidation_Prepare_Domestic]", periodBeginDateForSql, periodEndDateForSql);
        }
    }
    public class ECommerceSaleActivityData
    {
        public byte TransactionCurrencyId { get; set; }
        public string TransactionSegment { get; set; }
        public List<ECommerceSaleActivityDataItem> DataItemList { get; set; }
    }

    public class ECommerceSaleActivityDataItem
    {
        public string ItemDefinitionKeyword { get; set; }
        public int? LegacyBankCode { get; set; }
        public byte? PaymentTypeId { get; set; }
        public decimal Amount { get; set; }
    }
}
