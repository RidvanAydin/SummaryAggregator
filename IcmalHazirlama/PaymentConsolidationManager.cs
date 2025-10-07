using CommonLibrary.Utils;
using ServiceContract.Contracts.PaymentService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IcmalHazirlama
{
    public class PaymentConsolidationManager
    {
        private CurrencyRoundingRuleCollection roundingRules;
        private string StoreCode = "T999";
        private string StoreName = "INTERNET SATIS";

        public PaymentConsolidationManager()
        {
            this.roundingRules = new CurrencyRoundingRuleCollection();
            this.roundingRules.Add("YurtDisi.Kur.USD", 4);
            this.roundingRules.Add("YurtDisiEUR.Kur.EUR", 4);
        }
        public PaymentConsolidationSummary PreparePaymentConsolidation(DateTime periodBeginDate, DateTime periodEndDate, byte transactionCurrencyId, string transactionSegment, int operatorId)
        {
            PaymentConsolidationFactory factory = new PaymentConsolidationFactory(this.roundingRules);
            PaymentConsolidationSummary paymentConsolidation = factory.PreparePaymentConsolidation(periodBeginDate, periodEndDate, transactionCurrencyId, transactionSegment, operatorId);
            return EvaluatePaymentConsolidation(paymentConsolidation);
        }

        public PaymentConsolidationSummary EvaluatePaymentConsolidation(PaymentConsolidationSummary paymentConsolidation)
        {
            PaymentConsolidationItemDefinitionProvider pcidProvider = PaymentConsolidationItemDefinitionProvider.GetInstance();
            List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList =
                pcidProvider.GetPaymentConsolidationItemDefinitionList(paymentConsolidation.TransactionCurrencyId, paymentConsolidation.TransactionSegment);

            ExpressionEvaluatorDecimal exEvaluator = new ExpressionEvaluatorDecimal();
            foreach (PaymentConsolidationItemDefinition id in paymentConsolidationItemDefinitionList)
            {
                PaymentConsolidationItemSummary pcis =
                    paymentConsolidation.PaymentConsolidationItemList.Find(each => each.ItemDefinitionKeyword == id.ItemDefinitionKeyword);
                if (id.ItemDefinitionType == ItemDefinitionTypeEnum.CalculatedItemType)
                    exEvaluator.Context.AddParam(pcis.ItemDefinitionKeyword, id.Formula);
                else
                    exEvaluator.Context.AddParam(pcis.ItemDefinitionKeyword, pcis.Amount.ToString());
            }

            foreach (PaymentConsolidationItemSummary item in paymentConsolidation.PaymentConsolidationItemList)
            {
                try
                {
                    int precision = this.roundingRules.GetPrecision(item.ItemDefinitionKeyword);

                    try
                    {
                        item.Amount = decimal.Round(exEvaluator.Context.GetVar(item.ItemDefinitionKeyword), precision);
                    }
                    catch (Exception)
                    {
                        item.Amount = 0;
                    }

                    if (!item.ComputedAmount.HasValue)
                        item.ComputedAmount = item.Amount;

                    item.IsOverridenByUser = item.Amount != item.ComputedAmount;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            LoadForeignCurrencySummary(paymentConsolidation.PaymentConsolidationItemList, paymentConsolidationItemDefinitionList);

            return paymentConsolidation;
        }

        private void LoadForeignCurrencySummary(List<PaymentConsolidationItemSummary> paymentConsolidationItemSummaryList, List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList)
        {
            foreach (PaymentConsolidationItemDefinition item in paymentConsolidationItemDefinitionList)
            {
                if (!item.CurrSelTrans.HasValue || !item.CurrTrans.HasValue)
                    continue;

                PaymentConsolidationItemSummary summary = paymentConsolidationItemSummaryList.Find(e => e.PaymentConsolidationItemDefinitionId == item.PaymentConsolidationItemDefinitionId);
                summary.ForeignCurrencySummary = new PaymentConsolidationItemForeignCurrencySummary();
                summary.ForeignCurrencySummary.CurrTrans = item.CurrTrans.Value;
                summary.ForeignCurrencySummary.CurrSelTrans = item.CurrSelTrans.Value;
                summary.ForeignCurrencySummary.RCXRate = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.RCXRateReferance).Amount;
                summary.ForeignCurrencySummary.RCAmount = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.RCAmountReferance).Amount;
                summary.ForeignCurrencySummary.TCXRate = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.TCXRateReferance).Amount;
                summary.ForeignCurrencySummary.TCAmount = paymentConsolidationItemSummaryList.Find(e => e.ItemDefinitionKeyword == item.TCAmountReferance).Amount;
            }
        }

        public PaymentConsolidationSummary SavePaymentConsolidation(PaymentConsolidationSummary paymentConsolidation)
        {
            if (paymentConsolidation.PaymentConsolidationId <= 0)
            {
                PaymentConsolidationProvider pcProvider = PaymentConsolidationProvider.GetInstance();
                paymentConsolidation.PaymentConsolidationId = pcProvider.InsertPaymentConsolidation(paymentConsolidation);

                if (paymentConsolidation == null || paymentConsolidation.PaymentConsolidationId <= 0)
                    return null;


                PaymentConsolidationItemDefinitionProvider pcidProvider = PaymentConsolidationItemDefinitionProvider.GetInstance();
                List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList = pcidProvider.GetPaymentConsolidationItemDefinitionList(paymentConsolidation.TransactionCurrencyId, paymentConsolidation.TransactionSegment);

                paymentConsolidation = CalculateXMLDifferencePrice(paymentConsolidation, paymentConsolidationItemDefinitionList);

                PaymentConsolidationItemProvider pcItemProvider = PaymentConsolidationItemProvider.GetInstance();

                foreach (PaymentConsolidationItem pcItem in paymentConsolidation.PaymentConsolidationItemList)
                {
                    pcItem.PaymentConsolidationId = paymentConsolidation.PaymentConsolidationId;
                    pcItemProvider.InsertPaymentConsolidationItem(pcItem);
                }


                string outputXML = GetPaymentConsolidationAsXML(paymentConsolidation, paymentConsolidationItemDefinitionList);
                pcProvider.UpdatePaymentConsolidationOutputXML(paymentConsolidation.PaymentConsolidationId, outputXML);

                return paymentConsolidation;
            }
            else
            {
                CreatePaymentConsolidationHistory(paymentConsolidation.PaymentConsolidationId);
                paymentConsolidation.CurrentVersionId++;
                paymentConsolidation.ApprovalDate = null;
                paymentConsolidation.AccountingStatus = PaymentConsolidationAccountingStatus.PendingAccounting;

                PaymentConsolidationProvider pcProvider = PaymentConsolidationProvider.GetInstance();
                bool isUpdated = pcProvider.UpdatePaymentConsolidation(paymentConsolidation);


                PaymentConsolidationItemDefinitionProvider pcidProvider = PaymentConsolidationItemDefinitionProvider.GetInstance();
                List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList = pcidProvider.GetPaymentConsolidationItemDefinitionList(paymentConsolidation.TransactionCurrencyId, paymentConsolidation.TransactionSegment);

                paymentConsolidation = CalculateXMLDifferencePrice(paymentConsolidation, paymentConsolidationItemDefinitionList);

                PaymentConsolidationItemProvider pcItemProvider = PaymentConsolidationItemProvider.GetInstance();
                foreach (PaymentConsolidationItem pcItem in paymentConsolidation.PaymentConsolidationItemList)
                {
                    pcItem.PaymentConsolidationId = paymentConsolidation.PaymentConsolidationId;
                    pcItemProvider.UpdatePaymentConsolidationItem(pcItem);
                }




                string outputXML = GetPaymentConsolidationAsXML(paymentConsolidation, paymentConsolidationItemDefinitionList);
                pcProvider.UpdatePaymentConsolidationOutputXML(paymentConsolidation.PaymentConsolidationId, outputXML);
                pcProvider.UpdatePaymentConsolidationAccountingStatusToNeedRecalculate(paymentConsolidation.PeriodEndDate);
                return paymentConsolidation;
            }
        }

        private PaymentConsolidationHistorySummary CreatePaymentConsolidationHistory(int paymentConsolidationId)
        {
            PaymentConsolidationProvider pcProvider = PaymentConsolidationProvider.GetInstance();
            PaymentConsolidation tempPC = pcProvider.GetPaymentConsolidation(paymentConsolidationId);

            PaymentConsolidationItemProvider pciProvider = PaymentConsolidationItemProvider.GetInstance();
            List<PaymentConsolidationItem> tempPCIList =
                pciProvider.GetPaymentConsolidationItemListByPaymentConsolidationId(paymentConsolidationId);

            PaymentConsolidationFactory pcFactory = new PaymentConsolidationFactory();
            PaymentConsolidationHistorySummary pcHistory = pcFactory.PreparePaymentConsolidationHistory(tempPC, tempPCIList);

            PaymentConsolidationHistoryProvider pchProvider = new PaymentConsolidationHistoryProvider();
            pchProvider.InsertPaymentConsolidationHistory(pcHistory);
            string outputXML = pcProvider.GetPaymentConsolidationOutputXML(paymentConsolidationId);
            pchProvider.UpdatePaymentConsolidationHistoryOutputXML(paymentConsolidationId, pcHistory.HistoryVersionId, outputXML);

            PaymentConsolidationItemHistoryProvider pcihProvider = PaymentConsolidationItemHistoryProvider.GetInstance();
            foreach (PaymentConsolidationItemHistory pcih in pcHistory.PaymentConsolidationItemHistoryList)
                pcihProvider.InsertPaymentConsolidationItemHistory(pcih);

            return pcHistory;
        }
        private void LoadForeignCurrencySummary(PaymentConsolidationSummary paymentConsolidation)
        {
            PaymentConsolidationItemDefinitionProvider pcidp = new PaymentConsolidationItemDefinitionProvider();
            List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList = pcidp.GetPaymentConsolidationItemDefinitionList(paymentConsolidation.TransactionCurrencyId, paymentConsolidation.TransactionSegment);
            LoadForeignCurrencySummary(paymentConsolidation.PaymentConsolidationItemList, paymentConsolidationItemDefinitionList);
        }
        private string GetPaymentConsolidationAsXML(PaymentConsolidationSummary paymentConsolidation, List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList)
        {
            LoadForeignCurrencySummary(paymentConsolidation);

            //PaymentConsolidationItemDefinitionProvider pcidProvider = PaymentConsolidationItemDefinitionProvider.GetInstance();
            //List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList = pcidProvider.GetPaymentConsolidationItemDefinitionList(paymentConsolidation.TransactionCurrencyId, paymentConsolidation.TransactionSegment);

            XmlDocument doc = new XmlDocument();
            XmlDeclaration _declaration = doc.CreateXmlDeclaration("1.0", "ISO-8859-9", String.Empty);
            doc.AppendChild(_declaration);

            XmlElement _vouchers = doc.CreateElement("GL_VOUCHERS");
            XmlElement _voucher = doc.CreateElement("GL_VOUCHER");
            XmlAttribute _bdop = doc.CreateAttribute("BDOP");
            _bdop.InnerText = "INS";
            _voucher.Attributes.Append(_bdop);

            XmlElement _ebook_docdate = doc.CreateElement("EBOOK_DOCDATE");
            _ebook_docdate.InnerText = paymentConsolidation.PeriodEndDate.ToString("dd.MM.yyyy");
            _voucher.AppendChild(_ebook_docdate);

            XmlElement _ebook_docnr = doc.CreateElement("EBOOK_DOCNR");
            _ebook_docnr.InnerText = string.Format("{0}T999", paymentConsolidation.PeriodEndDate.ToString("MMdd"));
            _voucher.AppendChild(_ebook_docnr);

            XmlElement _ebook_doctype = doc.CreateElement("EBOOK_DOCTYPE");
            _ebook_doctype.InnerText = "6"; // Belge Türü “Diğer” i ifade etmektedir.
            _voucher.AppendChild(_ebook_doctype);

            XmlElement _ebook_explain = doc.CreateElement("EBOOK_EXPLAIN");
            _ebook_explain.InnerText = "INTERNET SATIŞ İCMAL AKTARIMI"; //Her XML de standart olarak aynı açıklama gelmelidir.
            _voucher.AppendChild(_ebook_explain);

            XmlElement _ebook_nopay = doc.CreateElement("EBOOK_NOPAY");
            _ebook_nopay.InnerText = "1"; //işlemin Ödeme Kaydı olmadığını ifade etmektedir.
            _voucher.AppendChild(_ebook_nopay);

            XmlElement _created_by = doc.CreateElement("CREATED_BY");
            _created_by.InnerText = "94"; //Recep Köksal kullanıcısının Logo sicil ID’sini ifade etmektedir. Her XML de standart olarak aynı ID gelmelidir.
            _voucher.AppendChild(_created_by);

            XmlElement _type = doc.CreateElement("TYPE");
            _type.InnerText = "4";
            _voucher.AppendChild(_type);

            string currency = string.Empty;
            string storeNamePrefix = string.Empty;
            switch (paymentConsolidation.TransactionCurrencyId)
            {
                case 1:
                    currency = "TRY";
                    break;
                case 3:
                    currency = "USD";
                    storeNamePrefix = "YD";
                    break;
                case 26:
                    currency = "EURO";
                    storeNamePrefix = "YD";
                    break;
            }

            string transactionSegment = paymentConsolidation.TransactionSegment;
            currency = currency + (transactionSegment == "Default" ? string.Empty : transactionSegment);

            XmlElement _number = doc.CreateElement("NUMBER");
            _number.InnerText = string.Format("{0}{1}{2}T999", storeNamePrefix, currency, paymentConsolidation.PeriodEndDate.ToString("MMdd"));
            _voucher.AppendChild(_number);

            XmlElement _date = doc.CreateElement("DATE");
            _date.InnerText = paymentConsolidation.PeriodEndDate.ToString("dd.MM.yyyy");
            _voucher.AppendChild(_date);

            XmlElement _docdate = doc.CreateElement("DOC_DATE");
            _docdate.InnerText = paymentConsolidation.PeriodEndDate.ToString("dd.MM.yyyy");
            _voucher.AppendChild(_docdate);

            XmlElement _notes1 = doc.CreateElement("NOTES1");
            _notes1.InnerText = String.Format("{0} {1}{2} {3} {4}", StoreCode, storeNamePrefix, currency, StoreName, paymentConsolidation.PeriodEndDate.ToString("dd/MM/yyyy"));
            _voucher.AppendChild(_notes1);

            XmlElement _printCounter = doc.CreateElement("PRINT_COUNTER");
            _printCounter.InnerText = "1";
            _voucher.AppendChild(_printCounter);

            XmlElement _currselTotals = doc.CreateElement("CURRSEL_TOTALS");
            _currselTotals.InnerText = "1";
            _voucher.AppendChild(_currselTotals);

            XmlElement _transactions = doc.CreateElement("TRANSACTIONS");
            decimal totalDebit = 0;
            decimal totalRCDebit = 0;
            decimal totalCredit = 0;
            decimal totalRCCredit = 0;
            byte? currSelDetails = null;
            foreach (PaymentConsolidationItem pci in paymentConsolidation.PaymentConsolidationItemList)
            {
                if (pci.Amount > 0)
                {
                    PaymentConsolidationItemDefinition pcid = paymentConsolidationItemDefinitionList.Find(each => each.PaymentConsolidationItemDefinitionId == pci.PaymentConsolidationItemDefinitionId);
                    if (!pcid.UseInXML)
                        continue;

                    XmlElement _transaction = doc.CreateElement("TRANSACTION");
                    XmlElement _glCode = doc.CreateElement("GL_CODE");
                    _glCode.InnerText = pcid.AccountingCode;
                    _transaction.AppendChild(_glCode);

                    XmlElement _parentCode = doc.CreateElement("PARENT_GLCODE");
                    _parentCode.InnerText = pcid.ParentAccountingCode;
                    _transaction.AppendChild(_parentCode);


                    if (pcid.Sign != null && pcid.Sign == 1)
                    {
                        XmlElement _sign = doc.CreateElement("SIGN");
                        _sign.InnerText = "1";
                        _transaction.AppendChild(_sign);
                    }

                    string direction = string.Empty;
                    if (pcid.Direction == "C")
                    {
                        direction = "CREDIT";
                        totalCredit += pci.Amount;
                    }
                    else
                    {
                        direction = "DEBIT";
                        totalDebit += pci.Amount;
                    }

                    XmlElement _debitCredit = doc.CreateElement(direction);
                    _debitCredit.InnerText = pci.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                    _transaction.AppendChild(_debitCredit);

                    XmlElement _description = doc.CreateElement("DESCRIPTION");
                    _description.InnerText = string.Format("{0} {1} {2}", StoreCode, StoreName, pcid.ItemDefinitionKeyword);
                    _transaction.AppendChild(_description);

                    if (pci.ForeignCurrencySummary != null)
                    {
                        PaymentConsolidationItemForeignCurrencySummary fc = pci.ForeignCurrencySummary;
                        XmlElement _currTrans = doc.CreateElement("CURR_TRANS");
                        _currTrans.InnerText = fc.CurrTrans.ToString();
                        _transaction.AppendChild(_currTrans);

                        XmlElement _currSelTrans = doc.CreateElement("CURRSEL_TRANS");
                        _currSelTrans.InnerText = fc.CurrSelTrans.ToString();
                        _transaction.AppendChild(_currSelTrans);

                        XmlElement _rcXRate = doc.CreateElement("RC_XRATE");
                        _rcXRate.InnerText = fc.RCXRate.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);
                        _transaction.AppendChild(_rcXRate);

                        XmlElement _rcAmount = doc.CreateElement("RC_AMOUNT");
                        _rcAmount.InnerText = fc.RCAmount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                        _transaction.AppendChild(_rcAmount);

                        XmlElement _tcXRate = doc.CreateElement("TC_XRATE");
                        _tcXRate.InnerText = fc.TCXRate.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);
                        _transaction.AppendChild(_tcXRate);

                        XmlElement _tcXAmount = doc.CreateElement("TC_AMOUNT");
                        _tcXAmount.InnerText = fc.TCAmount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                        _transaction.AppendChild(_tcXAmount);

                        if (pcid.Direction == "C")
                        {
                            totalRCCredit += pci.ForeignCurrencySummary.RCAmount;
                        }
                        else
                        {
                            totalRCDebit += pci.ForeignCurrencySummary.RCAmount;
                        }

                        currSelDetails = fc.CurrSelTrans;
                    }

                    _transactions.AppendChild(_transaction);
                }
            }
            _voucher.AppendChild(_transactions);

            XmlElement _totalDebit = doc.CreateElement("TOTAL_DEBIT");
            _totalDebit.InnerText = totalDebit.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            _voucher.AppendChild(_totalDebit);

            XmlElement _totalCredit = doc.CreateElement("TOTAL_CREDIT");
            _totalCredit.InnerText = totalCredit.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            _voucher.AppendChild(_totalCredit);

            if (currSelDetails.HasValue)
            {
                XmlElement _currSelDetails = doc.CreateElement("CURRSEL_DETAILS");
                _currSelDetails.InnerText = currSelDetails.ToString();
                _voucher.AppendChild(_currSelDetails);

                XmlElement _rcTotalDebit = doc.CreateElement("RC_TOTAL_DEBIT");
                _rcTotalDebit.InnerText = totalRCDebit.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                _voucher.AppendChild(_rcTotalDebit);

                XmlElement _rcTotalCredit = doc.CreateElement("RC_TOTAL_CREDIT");
                _rcTotalCredit.InnerText = totalRCCredit.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                _voucher.AppendChild(_rcTotalCredit);
            }
            _vouchers.AppendChild(_voucher);
            doc.AppendChild(_vouchers);

            return doc.OuterXml;
        }
        private PaymentConsolidationSummary CalculateXMLDifferencePrice(PaymentConsolidationSummary paymentConsolidation, List<PaymentConsolidationItemDefinition> paymentConsolidationItemDefinitionList)
        {

            decimal totalDebit = 0;

            decimal totalCredit = 0;

            foreach (PaymentConsolidationItem pci in paymentConsolidation.PaymentConsolidationItemList)
            {
                if (pci.Amount > 0)
                {
                    PaymentConsolidationItemDefinition pcid = paymentConsolidationItemDefinitionList.Where(each => each.PaymentConsolidationItemDefinitionId == pci.PaymentConsolidationItemDefinitionId).FirstOrDefault();
                    if (!pcid.UseInXML)
                        continue;


                    if (pcid.Direction == "C")
                    {
                        totalCredit += pci.Amount;
                    }
                    else
                    {
                        totalDebit += pci.Amount;
                    }
                }
            }


            decimal total = 0;

            total = totalCredit - totalDebit;


            PaymentConsolidationItemDefinition pcidValue = paymentConsolidationItemDefinitionList.Where(each => each.AccountingCode.Trim() == "601.20.20.20.200.0003").FirstOrDefault();
            if (total < 0.05M && total > -0.05M)
            {
                if (pcidValue != null)
                {
                    var cargoPrice = paymentConsolidation.PaymentConsolidationItemList.Where(p => p.PaymentConsolidationItemDefinitionId == pcidValue.PaymentConsolidationItemDefinitionId).FirstOrDefault();

                    if (pcidValue.UseInXML && cargoPrice != null)
                    {
                        if (pcidValue.Direction == "C")
                        {
                            cargoPrice.Amount -= total;
                        }
                        else if (pcidValue.Direction == "D")
                        {
                            cargoPrice.Amount += total;
                        }

                    }

                }
            }

            return paymentConsolidation;

        }
    }

    public class ExpressionEvaluatorDecimal : ExpressionEvaluator<Decimal>
    {
        IVarContext<Decimal> context;
        public ExpressionEvaluatorDecimal()
        {
            context = new DefaultVarContext<Decimal>(this);
        }


        public override bool TryParse(string str, out decimal result)
        {
            return Decimal.TryParse(str, out result);
        }

        public override decimal Multiply(decimal op1, decimal op2)
        {
            return op1 * op2;
        }

        public override decimal Divide(decimal op1, decimal op2)
        {
            return op1 == 0 ? 0 :
                op2 == 0 ? 0 :
                op1 / op2;
        }

        public override decimal Add(decimal op1, decimal op2)
        {
            return op1 + op2;
        }

        public override decimal Substract(decimal op1, decimal op2)
        {
            return op1 - op2;
        }

        public override string VarToString(decimal op)
        {
            return op.ToString();
        }

        public override IVarContext<Decimal> Context
        {
            get { return this.context; }
        }
    }
}
