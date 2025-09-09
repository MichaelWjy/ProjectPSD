using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class TransactionHeaderRepository
    {
        public Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public List<TransactionHeader> getUnfinishedTransaction()
        {
            return db.TransactionHeaders.Where(x => x.TransactionStatus != "Done" && x.TransactionStatus != "Rejected").ToList();
        }

        public List<TransactionHeader> getFinishedTransaction()
        {
            return db.TransactionHeaders.Where(x => x.TransactionStatus == "Done").ToList();
        }

        public List<TransactionHeader> getAllTransaction(int userid)
        {
            return db.TransactionHeaders.Where(x => x.UserID == userid).ToList();
        }

        public TransactionHeader getTransactionHeaderbyID(int transactionid)
        {
            return db.TransactionHeaders.Find(transactionid);
        }

        public void changeStatus(TransactionHeader transactionHeader, string status)
        {
            transactionHeader.TransactionStatus = status;
            db.SaveChanges();
        }

        public void insertTransaction(TransactionHeader th)
        {
            db.TransactionHeaders.Add(th);
            db.SaveChanges();
        }

        public TransactionHeader getLastTransaction()
        {
            return db.TransactionHeaders.ToList().LastOrDefault();
        }
    }
}