using Microsoft.AspNetCore.Http;

namespace kt_system.Helpers
{
    public static class AuditHelper
    {
        public static void Log(string tableName,string recordID,string action,string oldValue,string newValue,string changedBy,string moduleName,HttpContext? httpContext = null)
        {
            string ipAddress =httpContext?.Connection.RemoteIpAddress?.ToString() ?? "";

            string sql = $@"
                INSERT INTO AuditLog
                (
                    TableName,
                    RecordID,
                    Action,
                    OldValue,
                    NewValue,
                    ChangedBy,
                    ChangedDate,
                    IPAddress,
                    MachineName,
                    ModuleName
                )
                VALUES
                (
                    '{tableName}',
                    '{recordID}',
                    '{action}',
                    '{oldValue?.Replace("'", "''")}',
                    '{newValue?.Replace("'", "''")}',
                    '{changedBy}',
                    GETDATE(),
                    '{ipAddress}',
                    '',
                    '{moduleName}'
                )";

            DaoHelper.DExecute(sql);
        }
    }
}










//using Microsoft.AspNetCore.Http;
//using System.Collections.Generic;

//namespace kt_system.Helpers
//{
//    public static class AuditHelper
//    {
//        public static void Log(
//            string tableName,
//            string recordID,
//            string action,
//            string oldValue,
//            string newValue,
//            string changedBy,
//            string moduleName,
//            HttpContext? httpContext = null)
//        {
//            string sql = @"
//                INSERT INTO AuditLog
//                (
//                    TableName,
//                    RecordID,
//                    Action,
//                    OldValue,
//                    NewValue,
//                    ChangedBy,
//                    ChangeDate,
//                    IPAddress,
//                    MachineName,
//                    ModuleName
//                )
//                VALUES
//                (
//                    @TableName,
//                    @RecordID,
//                    @Action,
//                    @OldValue,
//                    @NewValue,
//                    @ChangedBy,
//                    GETDATE(),
//                    @IPAddress,
//                    @MachineName,
//                    @ModuleName
//                )";

//            var parms = new Dictionary<string, object>
//            {
//                ["TableName"] = tableName,
//                ["RecordID"] = recordID,
//                ["Action"] = action,
//                ["OldValue"] = oldValue,
//                ["NewValue"] = newValue,
//                ["ChangedBy"] = changedBy,
//                ["IPAddress"] = httpContext?.Connection.RemoteIpAddress?.ToString() ?? "",
//                ["MachineName"] = "",
//                ["ModuleName"] = moduleName
//            };

//            DaoHelper.DExecute(sql, parms);
//        }
//    }
//}