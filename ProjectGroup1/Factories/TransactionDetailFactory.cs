using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class TransactionDetailFactory
    {
        public TransactionDetail createTransactionDetail(int transactionId, int jewelid, int quantity)
        {

            return new TransactionDetail()
            {
                TransactionID = transactionId,
                JewelID = jewelid,
                Quantity = quantity
            };

        }
    }
}