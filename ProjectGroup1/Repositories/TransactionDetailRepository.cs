using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class TransactionDetailRepository
    {
        public Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public void addNewTransaction(TransactionDetail td)
        {
            db.TransactionDetails.Add(td);
            db.SaveChanges();
        }

        public TransactionDetail GetTransactionDetail(int transactionid)
        {
            return db.TransactionDetails.Find(transactionid);
        }
    }
}