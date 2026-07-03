using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZPlusHightTechSecurity.Common
{
    public static class Common_Functions
    {
        //public static bool check_AppExpiry()
        //{
        //    try
        //    {
        //        string encryptedED = ConfigurationManager.AppSettings["ApplicationED"].ToString();
        //        string App_expiry = Convert.ToString(Convert.ToInt32(Decryption(encryptedED)) - 11111111).PadLeft(8, '0');

        //        DateTime expiryDate = DateTime.ParseExact(App_expiry, "ddMMyyyy", null);
        //        if (expiryDate < DateTime.Now)
        //        {
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return false;
        //}       
        public static void WriteLog(string strMessage, string strName, bool IsTitle, bool blankLine, string LogType = "")
        {
            try
            {
                string rootDirectory = string.Empty;
                string rootbaseDirectory = System.Reflection.Assembly.GetEntryAssembly().Location;
                rootDirectory = System.IO.Path.GetDirectoryName(rootbaseDirectory);
                string strPath = Path.Combine(rootDirectory, "Logs");

                if (LogType == "APILog")
                {
                    strPath = Path.Combine(rootDirectory, "API_Logs");
                }

                if (Directory.Exists(strPath) == false)
                {
                    Directory.CreateDirectory(strPath);
                }
                string strFileName = strPath + "\\" + strName + "_" + DateTime.Now.ToString("yyyyMMdd") + ".log";

                if (File.Exists(strFileName) == false)
                {
                    File.Create(strFileName).Close();
                }
                StreamWriter file = File.AppendText(strFileName);

                if (IsTitle)
                {
                    file.WriteLine();
                    file.WriteLine("----------------------------------------------------------------------------------------------------------");
                }

                if (blankLine)
                {
                    file.WriteLine();
                }

                file.WriteLine(DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt") + "\t" + strMessage);

                file.Flush();
                file.Close();
            }
            catch (Exception)
            {
                //MessageBox.Show(ex.Message);
            }

            //SetText(strMessage);
        }
        public static void LogException(string sPageName, string sMethodName, string Location, Int32 FK_PersonGlCode, string sModuleName, Exception ex, string sPurposeCode)
        {
            try
            {
                string strDirPath = System.AppDomain.CurrentDomain.BaseDirectory + "\\ErrorLog";

                string strFilePath = Path.Combine(strDirPath, DateTime.Now.Hour + "_" + DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "_log.txt");
                DirectoryInfo df = new DirectoryInfo(strDirPath);
                if (!df.Exists)
                {
                    df.Create();
                }

                StreamWriter log;
                if (!File.Exists(strFilePath))
                {
                    log = new StreamWriter(strFilePath);
                }
                else
                {
                    log = File.AppendText(strFilePath);
                }
                log.Write("-------------  Date:-" + DateTime.Now + "-------");
                log.Write("Page;- ");
                log.WriteLine(sPageName);
                log.Write("Target:- ");
                if (ex != null)
                {
                    log.WriteLine(ex.TargetSite.Name.ToString());
                }
                log.Write("User:- ");
                log.WriteLine(FK_PersonGlCode);
                log.Write("Module:- ");
                log.WriteLine(sModuleName);
                log.Write("System:- ");
                log.WriteLine(Environment.MachineName.ToString());
                log.Write("Stack Trace:- ");
                if (ex != null)
                {
                    log.WriteLine(ex.StackTrace.ToString());
                }
                log.Write("Purpose:- ");
                log.WriteLine(sPurposeCode);
                log.Close();

                //CommonFunction objCommonFunction = new CommonFunction();
                //objCommonFunction.SaveErrorLogDaily(this.GetType().Name + " - " + System.Reflection.MethodInfo.GetCurrentMethod().Name + " - " + ex.Message, CommonFunction.LogType.EXCEPTION);
            }
            catch (Exception)
            {
            }
        }
        public static DataTable ConvertCsvToDataTable(string filePath)
        {
            DataTable dtData = new DataTable();
            try
            {
                //reading all the lines(rows) from the file.
                string[] rows = File.ReadAllLines(filePath);

                string[] rowValues = null;
                DataRow dr = dtData.NewRow();
                //Creating columns
                if (rows.Length > 0)
                {
                    foreach (string columnName in rows[0].Split(','))
                        dtData.Columns.Add(columnName);
                }
                //Creating row for each line.(except the first line, which contain column names)
                for (int row = 1; row < rows.Length; row++)
                {
                    rowValues = rows[row].Split(',');
                    dr = dtData.NewRow();
                    dr.ItemArray = rowValues;
                    dtData.Rows.Add(dr);

                }
                return dtData;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        public static List<T> ToList<T>(this DataTable table) where T : new()
        {
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            return table.AsEnumerable()
                        .Select(row =>
                        {
                            var obj = new T();
                            foreach (var prop in properties)
                            {
                                if (table.Columns.Contains(prop.Name) && row[prop.Name] != DBNull.Value)
                                {
                                    prop.SetValue(obj, Convert.ChangeType(row[prop.Name], prop.PropertyType));
                                }
                            }
                            return obj;
                        }).ToList();
        }

        public static bool IsDataTableValid(this DataTable dt)
        {
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static DBMessage ParseDBMessage(this DataTable dt)
        {
            try
            {
                DBMessage dBMessage = new DBMessage();

                if (dt != null && dt.Rows.Count > 0)
                {
                    dBMessage.IsValid = Convert.ToInt16(dt.Rows[0]["IsValid"]);
                    dBMessage.RetMessage = Convert.ToString(dt.Rows[0]["retMessage"]);                   
                }
                else
                {
                    dBMessage.IsValid = 0;
                    dBMessage.RetMessage = "No data return.";                   
                }

                return dBMessage;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class DBMessage
    {
        public int IsValid { get; set; }
        public string RetMessage { get; set; }     
    }
}
