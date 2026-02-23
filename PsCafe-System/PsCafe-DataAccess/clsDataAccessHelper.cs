using System;
using System.Diagnostics;
namespace PsCafe_DataAccess
{
    public class clsDataAccessHelper
    {
        public static string ConnectionString = "Server=.\\SQLEXPRESS;DATABASE=PSCafeDB;User Id=sa;Password=123456;";
        public static void AddErrorToEventLog(Exception ex)
        {
            string sourceName = "PSCafe";
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
            }
            EventLog.WriteEntry(sourceName, ex.Message,EventLogEntryType.Error);

        }
    }
}