using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.IO;
using System.IO.Ports;
using System.Security.Cryptography;
using System.Text;

namespace PrintingApp.Common
{
    public class SqlHelper
    {
        private string strConnString = string.Empty;

        public SqlHelper()
        {
            //string server = EncryptString(ConfigurationManager.AppSettings["DbServer"]);
            //string database = EncryptString(ConfigurationManager.AppSettings["DbName"]);
            //string user = EncryptString(ConfigurationManager.AppSettings["DbUser"]);
            //string password = EncryptString(ConfigurationManager.AppSettings["DbPassword"]);

            string server = DecryptString(ConfigurationManager.AppSettings["DbServer"]);
            string database = DecryptString(ConfigurationManager.AppSettings["DbName"]);
            string user = DecryptString(ConfigurationManager.AppSettings["DbUser"]);
            string password = DecryptString(ConfigurationManager.AppSettings["DbPassword"]);


            strConnString =
                $"Server={server};Database={database};User Id={user};Password={password};";
            //strConnString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            //strConnString = DecryptConnection(strConnString);
        }

        public static string EncryptString(string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;
            string key = "b14ca5898a4e4133bbce2ea2315a1912";
            //string key = ConfigurationManager.AppSettings["EncryptKey"];
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        public static string DecryptString(string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(cipherText);
            string key = "b14ca5898a4e4133bbce2ea2315a1912";
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }

        //public static string DecryptConnection(string value)
        //{
        //    System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder();
        //    builder.ConnectionString = value;
        //    return @"server=" + Decryption(builder.DataSource) + ";database=" + Decryption(builder.InitialCatalog) + ";user id=" + Decryption(builder.UserID) + ";password=" + Decryption(builder.Password);
        //}       

        public static String getEncrypt(String cleanString)  //getting encrypted string
        {
            Byte[] clearBytes = new UnicodeEncoding().GetBytes(cleanString);
            Byte[] hashedBytes = ((HashAlgorithm)CryptoConfig.CreateFromName("MD5")).ComputeHash(clearBytes);

            return BitConverter.ToString(hashedBytes);
        }

        public DataTable SaveProductMaster(int intID, string varProductName, string varDescription, string varSerialNo, string varModelNo, int intQty, decimal decPrice, string chrActive)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Product_Master"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@intID", SqlDbType.Int).Value = intID;
                    cmd.Parameters.AddWithValue("@varProductName", SqlDbType.VarChar).Value = varProductName;
                    cmd.Parameters.AddWithValue("@varDescription", SqlDbType.VarChar).Value = varDescription;
                    cmd.Parameters.AddWithValue("@varSerialNo", SqlDbType.VarChar).Value = varSerialNo;
                    cmd.Parameters.AddWithValue("@varModelNo", SqlDbType.VarChar).Value = varModelNo;
                    cmd.Parameters.AddWithValue("@intQty", SqlDbType.Int).Value = intQty;
                    cmd.Parameters.AddWithValue("@decPrice", SqlDbType.Decimal).Value = decPrice;
                    cmd.Parameters.AddWithValue("@chrActive", SqlDbType.Int).Value = chrActive;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataTable Get_ProductList(int pageNumber, int pageSize, string SearchText)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Product_Select_Paging"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@SearchText", SearchText);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataTable Get_ActiveProductList(int intID)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("Get_Product_Active_List"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@intID", SqlDbType.Int).Value = intID;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataTable SaveQuoteMaster(
     int intQuoteId,
     string varPartyName,
     string varMobileNo,
     string varCity,
     string varAddress,
     DateTime dtQuoteDate,
     decimal decTotal,
     decimal decGst,
     decimal decFinalTotal
 )
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("Usp_Quote_Mst", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@intQuoteId", SqlDbType.Int).Value = intQuoteId;
                    cmd.Parameters.Add("@varPartyName", SqlDbType.VarChar, 300).Value = varPartyName;
                    cmd.Parameters.Add("@varMobileNo", SqlDbType.VarChar, 15).Value = varMobileNo;
                    cmd.Parameters.Add("@varCity", SqlDbType.VarChar, 100).Value = varCity;
                    cmd.Parameters.Add("@varAddress", SqlDbType.VarChar).Value = varAddress;
                    cmd.Parameters.Add("@dtQuoteDate", SqlDbType.DateTime).Value = dtQuoteDate;
                    cmd.Parameters.Add("@decTotal", SqlDbType.Decimal).Value = decTotal;
                    cmd.Parameters.Add("@decGst", SqlDbType.Decimal).Value = decGst;
                    cmd.Parameters.Add("@decFinalTotal", SqlDbType.Decimal).Value = decFinalTotal;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataTable SaveQuoteProduct(DataTable dtProduct)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConnString))
                {
                    con.Open();
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(con))
                    {
                        bulkCopy.DestinationTableName = "dbo.Quote_Product_Mst";
                        // Column mappings
                        bulkCopy.ColumnMappings.Add("QuoteId", "intQuoteId");
                        bulkCopy.ColumnMappings.Add("ProductID", "intProductID");
                        bulkCopy.ColumnMappings.Add("ProductName", "varProductName");
                        bulkCopy.ColumnMappings.Add("ModelNo", "varModelNo");
                        bulkCopy.ColumnMappings.Add("SerialNo", "varSerialNo");
                        bulkCopy.ColumnMappings.Add("Price", "decPrice");
                        bulkCopy.ColumnMappings.Add("Qty", "intQty");
                        bulkCopy.ColumnMappings.Add("varProductUnit", "varProductUnit");
                        bulkCopy.ColumnMappings.Add("Total", "decTotal");
                        bulkCopy.ColumnMappings.Add("GST", "decGst");
                        bulkCopy.ColumnMappings.Add("GSTTotal", "decGstTotal");
                        bulkCopy.WriteToServer(dtProduct);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return dtProduct;
        }

        public DataTable DeleteQuoteProduct(int intQuoteProductID, int intQuoteId)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Delete_Quote_Product_ById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@intQuoteProductID", SqlDbType.Int).Value = intQuoteProductID;
                    cmd.Parameters.Add("@intQuoteId", SqlDbType.Int).Value = intQuoteId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }
    
     public DataTable Get_QuoteList(int pageNumber, int pageSize,string SearchText)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Quote_Select_Paging"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@SearchText", SearchText);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

     public DataSet Get_QuoteDetail(int intQuoteId)
        {
            DataSet dsResult = new DataSet();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("Get_Quote_ById"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@intQuoteId", intQuoteId);                   
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dsResult;
        }

     public DataTable Delete_QuoteById(int intQuoteId)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Delete_Quote_ById"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@intQuoteId", intQuoteId);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

     public DataTable SaveClientQuery(
       int intId,
       string varPartyName,
       string varMobileNo,
       string varCity,
       string varAddress,
       string varTechnicianName,
       string varTechnicianNumber,
       string varProductDetail,
       string varFault,
       string chrStatus,
       string varRemark
   )
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);

            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_ClientQuery_Save"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@intId", SqlDbType.Int).Value = intId;
                    cmd.Parameters.AddWithValue("@varPartyName", SqlDbType.VarChar).Value = varPartyName;
                    cmd.Parameters.AddWithValue("@varMobileNo", SqlDbType.VarChar).Value = varMobileNo;
                    cmd.Parameters.AddWithValue("@varCity", SqlDbType.VarChar).Value = varCity;
                    cmd.Parameters.AddWithValue("@varAddress", SqlDbType.VarChar).Value = varAddress;
                    cmd.Parameters.AddWithValue("@varTechnicianName", SqlDbType.VarChar).Value = varTechnicianName;
                    cmd.Parameters.AddWithValue("@varTechnicianNumber", SqlDbType.VarChar).Value = varTechnicianNumber;
                    cmd.Parameters.AddWithValue("@varProductDetail", SqlDbType.VarChar).Value = varProductDetail;
                    cmd.Parameters.AddWithValue("@varFault", SqlDbType.VarChar).Value = varFault;
                    cmd.Parameters.AddWithValue("@chrStatus", SqlDbType.Char).Value = chrStatus;
                    cmd.Parameters.AddWithValue("@varRemark", SqlDbType.VarChar).Value = varRemark;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }

            return dtResult;
        }

        public DataTable Get_QueryList(int pageNumber, int pageSize, string SearchText,string chrStatus,bool bDashbord)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                 string chrDashbord = "N";
                if (bDashbord)
                {
                    if (!string.IsNullOrEmpty(SearchText) && SearchText.Length > 4)
                    {
                        SearchText = SearchText.Substring(4);
                        chrDashbord = "Y";
                    }
                }
                using (SqlCommand cmd = new SqlCommand("USP_Query_Select_Paging"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@SearchText", SearchText);
                    cmd.Parameters.AddWithValue("@chrStatus", chrStatus);
                    cmd.Parameters.AddWithValue("@chrDashbord", chrDashbord);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }


    public DataTable SaveReplaceMentMaster(
    int intQuoteId,
    string varPartyName,
    string varMobileNo,
    string varCity,
    string varAddress,
    DateTime dtDate,
    string ReplacementStatus
)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Replacement_Mst", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@intReplacementId", SqlDbType.Int).Value = intQuoteId;
                    cmd.Parameters.Add("@varPartyName", SqlDbType.VarChar, 300).Value = varPartyName;
                    cmd.Parameters.Add("@varMobileNo", SqlDbType.VarChar, 15).Value = varMobileNo;
                    cmd.Parameters.Add("@varCity", SqlDbType.VarChar, 100).Value = varCity;
                    cmd.Parameters.Add("@varAddress", SqlDbType.VarChar).Value = varAddress;
                    cmd.Parameters.Add("@dtDate", SqlDbType.DateTime).Value = dtDate;
                    cmd.Parameters.Add("@chrActive", SqlDbType.VarChar).Value = "Y";
                    cmd.Parameters.Add("@varReplacementStatus", SqlDbType.VarChar).Value = ReplacementStatus;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataTable DeleteReplaceMentProduct(int intReplacementProductID, int intReplacementId)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_DeleteReplaceMent_Product_ById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@intReplacementProductID", SqlDbType.Int).Value = intReplacementProductID;
                    cmd.Parameters.Add("@intReplacementId", SqlDbType.Int).Value = intReplacementId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataTable SaveReplaceMentProduct(DataTable dtProduct)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strConnString))
                {
                    con.Open();
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(con))
                    {
                        bulkCopy.DestinationTableName = "dbo.Replacement_Product_Mst";
                        // Column mappings
                        bulkCopy.ColumnMappings.Add("ReplaceMentID", "intReplacementId");
                        bulkCopy.ColumnMappings.Add("ProductID", "intProductID");
                        bulkCopy.ColumnMappings.Add("ProductName", "varProductName");
                        bulkCopy.ColumnMappings.Add("ModelNo", "varModelNo");
                        bulkCopy.ColumnMappings.Add("SerialNo", "varSerialNo");
                        bulkCopy.ColumnMappings.Add("varFault", "varFault");
                        bulkCopy.ColumnMappings.Add("DispatchAdd", "varDispatchAdd");
                        bulkCopy.ColumnMappings.Add("DispatchNo", "varDispatchNo");
                        bulkCopy.ColumnMappings.Add("dtDispatchDate", "dtDispatchDate");
                        bulkCopy.ColumnMappings.Add("dtReceivedDate", "dtReceivedDate");
                        bulkCopy.ColumnMappings.Add("varReplaceProductName", "varReplaceProductName");
                        bulkCopy.ColumnMappings.Add("varReplaceModelNo", "varReplaceModelNo");
                        bulkCopy.ColumnMappings.Add("varReplaceSerialNo", "varReplaceSerialNo");
                        bulkCopy.ColumnMappings.Add("ProductStatus", "varProductStatus");
                        bulkCopy.ColumnMappings.Add("chrStatus", "chrStatus");
                        bulkCopy.WriteToServer(dtProduct);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return dtProduct;
        }

        public DataTable Get_ReplaceMentList(int pageNumber, int pageSize, string SearchText, bool bDashbord)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                string chrDashbord = "N";
                if (bDashbord)
                {
                    if (!string.IsNullOrEmpty(SearchText) && SearchText.Length > 4)
                    {
                        SearchText = SearchText.Substring(4);
                        chrDashbord = "Y";
                    }
                }

                using (SqlCommand cmd = new SqlCommand("USP_Replacement_Select_Paging"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@SearchText", SearchText);
                    cmd.Parameters.AddWithValue("@chrDashbord", chrDashbord);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataSet Get_ReplaceMentDetail(int intReplacementId)
        {
            DataSet dsResult = new DataSet();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("Get_Replacement_ById"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@intReplacementId", intReplacementId);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dsResult;
        }

        public DataTable Delete_ReplaceMentId(int intReplacementId)
        {
            DataTable dtResult = new DataTable();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("USP_Delete_Replacement_ById"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@intReplacementId", intReplacementId);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dtResult;
        }

        public DataSet Get_DashbordData()
        {
            DataSet dsResult = new DataSet();
            SqlConnection con = new SqlConnection(strConnString);
            try
            {
                using (SqlCommand cmd = new SqlCommand("Get_DashbordData"))
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;                  
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dsResult);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new DataException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
            return dsResult;
        }
    }
}