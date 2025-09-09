using ProjectGroup1.Factories;
using ProjectGroup1.Models;
using ProjectGroup1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Handler
{
    public class TransactionHandler
    {
        private static TransactionHeaderRepository thRepo = new TransactionHeaderRepository();
        private static TransactionHeaderFactory thFactory = new TransactionHeaderFactory();

        private static TransactionDetailRepository tDetailRepo = new TransactionDetailRepository();
        private static TransactionDetailFactory tDetailFactory = new TransactionDetailFactory(); 

        public static List<TransactionHeader> getUnfinishedTransaction()
        {
            return thRepo.getUnfinishedTransaction();
        }

        public static List<TransactionHeader> getFinishedTransaction()
        {
            return thRepo.getFinishedTransaction();
        }

        public static List<TransactionHeader> getAllTransaction(int userid)
        {
            return thRepo.getAllTransaction(userid);
        }
        public static void setStatus(int transid, string status)
        {
            thRepo.changeStatus(thRepo.getTransactionHeaderbyID(transid), status);
        }

        public static void addTransaction(int userid, DateTime date, string payment, string status)
        {
            thRepo.insertTransaction(thFactory.createTransactionHeader(userid, date, payment, status));
        }


        public static void addTransactionDetail(int transactionID, int jewelid, int quantity)
        {
            tDetailRepo.addNewTransaction(tDetailFactory.createTransactionDetail(transactionID, jewelid, quantity));
        }

        public static TransactionHeader getFinalTransaction()
        {
            return thRepo.getLastTransaction();
        }

        public static TransactionDetail gettransactiondetail(int transactionID)
        {
            return tDetailRepo.GetTransactionDetail(transactionID);
        }
    }
}