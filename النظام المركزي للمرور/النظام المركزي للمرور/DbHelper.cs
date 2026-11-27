using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace النظام_المركزي_للمرور
{
    public static class UserSession
    {
        public static string CurrentUserName = "مدير النظام";
        public static int DeviceId = 0;
        public static int ProvinceId = 0;
        public static string ProvinceName = "صنعاء";
        public static DateTime LoginDateTime = DateTime.Now;
    }

    public static class DbHelper
    {
        private static string _connectionString = null;
        private static string _detectedInstance = "SQL2019";

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    Initialize();
                }
                return _connectionString;
            }
            set
            {
                _connectionString = value;
            }
        }

        public static string DetectedInstance
        {
            get { return _detectedInstance; }
        }

        public static bool Initialize()
        {
            string[] testCandidates = new string[]
            {
                @"Data Source=localhost\SQL2019;Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=3;",
                @"Data Source=.\SQL2019;Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=3;",
                @"Data Source=.;Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=3;",
                @"Data Source=localhost;Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=3;",
                @"Data Source=.\SQLEXPRESS;Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=3;",
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=3;"
            };

            foreach (string connStr in testCandidates)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Province", conn))
                        {
                            cmd.ExecuteScalar();
                        }
                        _connectionString = connStr.Replace("Connect Timeout=3;", "Connect Timeout=15;");
                        if (connStr.Contains("SQL2019")) _detectedInstance = "SQL Server 2019";
                        else if (connStr.Contains("SQLEXPRESS")) _detectedInstance = "SQL Express";
                        else if (connStr.Contains("localdb")) _detectedInstance = "LocalDB";
                        else _detectedInstance = "Default SQL Server";
                        return true;
                    }
                }
                catch
                {
                    // Continue to next candidate
                }
            }

            // Fallback: try attaching the local MDF directly
            string mdfPath = FindMdfFile();
            if (!string.IsNullOrEmpty(mdfPath) && File.Exists(mdfPath))
            {
                string[] attachServers = new string[] { @".\SQL2019", @"(localdb)\MSSQLLocalDB", @".\SQLEXPRESS", @"." };
                foreach (string srv in attachServers)
                {
                    try
                    {
                        string attachStr = string.Format(@"Data Source={0};AttachDbFilename={1};Initial Catalog=TheTrafficDataBase;Integrated Security=True;Connect Timeout=5;", srv, mdfPath);
                        using (SqlConnection conn = new SqlConnection(attachStr))
                        {
                            conn.Open();
                            _connectionString = attachStr;
                            _detectedInstance = srv + " (Attached MDF)";
                            return true;
                        }
                    }
                    catch
                    {
                        // Continue
                    }
                }
            }

            // Default safe connection string if all tests fail
            _connectionString = @"Data Source=localhost\SQL2019;Initial Catalog=TheTrafficDataBase;Integrated Security=True;";
            _detectedInstance = "localhost\\SQL2019";
            return false;
        }

        private static string FindMdfFile()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new string[]
            {
                Path.Combine(baseDir, "TheTrafficDataBase.mdf"),
                Path.Combine(baseDir, @"FinalDataBase\TheTrafficDataBase.mdf"),
                Path.Combine(baseDir, @"..\..\..\FinalDataBase\TheTrafficDataBase.mdf"),
                Path.Combine(baseDir, @"..\..\FinalDataBase\TheTrafficDataBase.mdf"),
                @"d:\My_Graduation_Project\FinalDataBase\TheTrafficDataBase.mdf"
            };

            foreach (string p in possiblePaths)
            {
                try
                {
                    string full = Path.GetFullPath(p);
                    if (File.Exists(full))
                        return full;
                }
                catch
                {
                }
            }
            return null;
        }

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            return conn;
        }

        public static SqlConnection GetOpenConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static DataTable ExecuteDataTable(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
