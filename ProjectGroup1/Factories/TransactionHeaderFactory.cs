using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class TransactionHeaderFactory
    {
        public TransactionHeader createTransactionHeader(int userid, DateTime date, string payment, string status)
        {
            return new TransactionHeader()
            {
                UserID = userid,
                TransactionDate = date,
                PaymentMethod = payment,
                TransactionStatus = status
            };


        }
    }
}