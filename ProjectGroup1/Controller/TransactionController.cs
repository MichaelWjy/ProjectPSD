using ProjectGroup1.Handler;
using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;

namespace ProjectGroup1.Controller
{
    public class TransactionController
    {
        public static List<TransactionHeader> getUnfinishedTransaction()
        {
            return TransactionHandler.getUnfinishedTransaction();
        }

        public static List<TransactionHeader> getFinishedTransaction()
        {
            return TransactionHandler.getFinishedTransaction();
        }

        public static List<TransactionHeader> getAllTransaction(int userid)
        {
            return TransactionHandler.getAllTransaction(userid);
        }

        public static void changeStatus(int transid, string status)
        {
            TransactionHandler.setStatus(transid, status);
        }

        public static void insertTransaction(int userid, DateTime date, string payment, string status)
        {
            TransactionHandler.addTransaction(userid, date, payment, status);
        }

        public static void addTransactionDetail(int transactionid, int jewelid, int quantity)
        {
            TransactionHandler.addTransactionDetail(transactionid, jewelid, quantity);
        }

        public static int getLastTransactionId()
        {
            return TransactionHandler.getFinalTransaction().TransactionID;
        }

        public static TransactionDetail gettransactiondetail(int transactionID)
        {
            return  TransactionHandler.gettransactiondetail(transactionID);
        }

    }
}