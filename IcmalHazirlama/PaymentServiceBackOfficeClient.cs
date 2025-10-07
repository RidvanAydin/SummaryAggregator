using CommonLibrary.ServiceProvider;
using ServiceContract.Contracts.PaymentService;
using ServiceContract.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public class PaymentServiceBackOfficeClient
    {
        public const string ServiceLocationKey = "PaymentServiceUrl";

        private IPaymentServiceForBackOffice serviceClient;
        private static volatile PaymentServiceBackOfficeClient instance;
        private static object syncRoot = new Object();

        private PaymentServiceBackOfficeClient(string serviceUrl)
        {
            if (this.serviceClient == null)
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback =
                    new RemoteCertificateValidationCallback(IgnoreCertificateErrorHandler);
                this.serviceClient = GetProxy<IPaymentServiceForBackOffice>(serviceUrl, 65536000);
            }
        }

        public static bool IgnoreCertificateErrorHandler(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        private T GetProxy<T>(string location, int maxMessageSize)
        {
            System.ServiceModel.ServiceBehaviorAttribute beh = new ServiceBehaviorAttribute();

            BasicHttpBinding binding = new BasicHttpBinding();
            binding.MaxReceivedMessageSize = maxMessageSize;
            binding.MaxBufferSize = maxMessageSize;
            binding.ReaderQuotas.MaxArrayLength = 163840;
            binding.ReaderQuotas.MaxDepth = 1024;
            binding.ReaderQuotas.MaxBytesPerRead = 8192;
            binding.ReaderQuotas.MaxStringContentLength = 262144;
            binding.CloseTimeout = new TimeSpan(0, 25, 0);
            binding.OpenTimeout = new TimeSpan(0, 25, 0);
            binding.ReceiveTimeout = new TimeSpan(0, 25, 0);
            binding.SendTimeout = new TimeSpan(0, 25, 0);

            EndpointAddress address = new EndpointAddress(location);
            if (address.Uri.Scheme == "https")
            {
                binding.Security.Mode = BasicHttpSecurityMode.Transport;
                binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
            }
            ChannelFactory<T> _channelFactory = new ChannelFactory<T>(binding, address);

            foreach (OperationDescription op in _channelFactory.Endpoint.Contract.Operations)
            {
                DataContractSerializerOperationBehavior dataContractBehavior =

                op.Behaviors[typeof(DataContractSerializerOperationBehavior)]

                as DataContractSerializerOperationBehavior;

                if (dataContractBehavior != null)
                {
                    dataContractBehavior.MaxItemsInObjectGraph = int.MaxValue;
                }
            }

            return _channelFactory.CreateChannel();
        }

        public static PaymentServiceBackOfficeClient GetInstance()
        {
            if (instance == null)
            {
                lock (syncRoot)
                {
                    if (instance == null)
                    {
                        string serviceUrl = ServiceProvider.GetServiceLocation(ServiceLocationKey);
                        instance = new PaymentServiceBackOfficeClient(serviceUrl);
                    }
                }
            }
            return instance;
        }
        public PaymentConsolidationSummary PreparePaymentConsolidation(DateTime periodBeginDate, DateTime periodEndDate, byte transactionCurrencyId, string transactionSegment, int operatorId)
        {
            PreparePaymentConsolidationRequest request =
                new PreparePaymentConsolidationRequest { PeriodBeginDate = periodBeginDate, PeriodEndDate = periodEndDate, OperatorId = operatorId, TransactionCurrencyId = transactionCurrencyId, TransactionSegment = transactionSegment };
            PreparePaymentConsolidationResponse response = serviceClient.PreparePaymentConsolidation(request);
            return response.PaymentConsolidation;
        }

        public PaymentConsolidationSummary SavePaymentConsolidation(PaymentConsolidationSummary paymentConsolidation)
        {
            SavePaymentConsolidationRequest request = new SavePaymentConsolidationRequest();
            request.PaymentConsolidation = paymentConsolidation;
            SavePaymentConsolidationResponse response = serviceClient.SavePaymentConsolidation(request);
            return response.PaymentConsolidation;
        }
       
    }
}
