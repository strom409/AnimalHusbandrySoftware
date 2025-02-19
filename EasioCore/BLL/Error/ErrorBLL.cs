using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Collections.Specialized;
using System.Security.AccessControl;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.ComponentModel;

namespace EasioCore
{
    public class ErrorBLL
    {
        public static string CreateLog(string id)
        {
            try {

                //var pathL = @"~\\bin\roslyn\count";

                //if (!Directory.Exists(pathL))
                //    Directory.CreateDirectory(pathL);
                //var dir = System.Web.HttpContext.Current.Server.MapPath(pathL);
                //string fn = "count.txt";
                //var file = Path.Combine(dir, fn);

                //if(!File.Exists(file))
                //File.Create(file);
                //File.WriteAllText(file,"testin testing "+id);

                //var _count = File.ReadAllText(file);



                string sts = id;
                string path= HttpContext.Current.Server.MapPath("~/"+ "ErrorLog");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                //string fileName = Path.Combine(path, NewName + fData.FileEx);

                // Check if file already exists. If yes, delete it.  
                string fName = path+"/"+ id+  ".txt";
                    if (File.Exists(fName))
                    {
                        File.Delete(fName);
                    }
                    else
                    {
                      var ff=  File.Create(fName);
                    ff.Close();
                        //FileSecurity fSecurity = new FileSecurity();
                        //fSecurity.AddAccessRule(new FileSystemAccessRule(fName, FileSystemRights.FullControl, AccessControlType.Allow));

                        File.WriteAllText(fName, "This is error sdidud edeoew dfvdf sefvikof reserere");
                    }

                
                //else
                //{
                //    return sts + " path already Exists";
                //}

                return sts;
            
            }
            catch(Exception er)
            {
                return er.ToString();
            }
        }

        public static string CreateErrorLog(ErrorLog el)
        {
            try
            {

                //var pathL = @"~\\bin\roslyn\count";

                //if (!Directory.Exists(pathL))
                //    Directory.CreateDirectory(pathL);
                //var dir = System.Web.HttpContext.Current.Server.MapPath(pathL);
                //string fn = "count.txt";
                //var file = Path.Combine(dir, fn);

                //if(!File.Exists(file))
                //File.Create(file);
                //File.WriteAllText(file,"testin testing "+id);

                //var _count = File.ReadAllText(file);

           

                string path = HttpContext.Current.Server.MapPath("~/" + "ErrorLog");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                //string fileName = Path.Combine(path, NewName + fData.FileEx);


                
                // Create Unique File Name
                string uin = DateTime.Now.ToString("ddMMyy_hhmmss")+"_" + el.Title.Replace(' ','_').Trim();
            
                // Check if file already exists. If yes, delete it.  
                string fName = path + "/" + uin + ".txt";
                if (File.Exists(fName))
                {
                    File.Delete(fName);
                }
                else
                {
                    var ff = File.Create(fName);
                    ff.Close();
                    //FileSecurity fSecurity = new FileSecurity();
                    //fSecurity.AddAccessRule(new FileSystemAccessRule(fName, FileSystemRights.FullControl, AccessControlType.Allow));

                    File.WriteAllText(fName, el.Error);
                }
                
                SqlParameter[] param =
               {
                   
                    new SqlParameter("@Title",el.Title),
                    new SqlParameter("@PageName",el.PageName),
                    new SqlParameter("@Error",el.Error),
                    new SqlParameter("@EDate",DateTime.Now.ToString("MM-dd-yyyy")),
                    new SqlParameter("@ETime",DateTime.Now.ToString("h:mm tt")),
                    new SqlParameter("@FilePath",uin),
                    new SqlParameter("@Module",el.Module),

                };

                string sql = "insert into ErrorLogs (Title,PageName,Error,EDate,ETime,FilePath,Module) values (@Title,@PageName,@Error,@EDate,@ETime,@FilePath,@Module)";
             int rt=   SqlHelper.ExecuteNonQuery(SqlHelper.Connect,CommandType.Text,sql,param);
                 if(rt>0)
                {
                    return "1";
                }
                 else
                {
                    return "0";
                }


               

            }
            catch (Exception er)
            {
                return er.ToString();
            }
        }

        public static string CreateFileOnSharedPath()
        {
            try
            {

                //var pathL = @"~\\bin\roslyn\count";

                //if (!Directory.Exists(pathL))
                //    Directory.CreateDirectory(pathL);
                //var dir = System.Web.HttpContext.Current.Server.MapPath(pathL);
                //string fn = "count.txt";
                //var file = Path.Combine(dir, fn);

                //if(!File.Exists(file))
                //File.Create(file);
                //File.WriteAllText(file,"testin testing "+id);

                //var _count = File.ReadAllText(file);

                //using (new ne("\\machine\c$", new NetworkCredential("username", "password")))
                //{
                //    foreach (var file in Directory.EnumerateFiles(@"\\machine\c$"))
                //    {
                //    }
                //}


                //Utilities.Network.NetworkDrive nd = new Utilities.Network.NetworkDrive();
                //nd.MapNetworkDrive(@"\\server\path", "Z:", "myuser", "mypwd");

                string path = HttpContext.Current.Server.MapPath("~/" + "ErrorLog");

                //string ip = @"\\192.168.1.7\Nits";
                // string ip = "\\\\192.168.1.7\\Nits\\";
                //string ip = HttpContext.Current.Server.MapPath("\\192.168.1.9/" + "Nits"); 
                 string ip = "\\\\192.168.1.9\\E$\\Nits";
                
                if (Directory.Exists(ip))
                {
                    // Directory.CreateDirectory(path);

                  
                    string fName2 = ip + "/" + "abc" + ".txt";
                    File.SetAttributes(fName2, FileAttributes.Directory);
                    File.Create(fName2);
                    return "Success";
                }
                else
                {
                    Directory.CreateDirectory(ip);
                    return "Do Not Esists";
                }
                //string fileName = Path.Combine(path, NewName + fData.FileEx);

                

                // Create Unique File Name
                string uin = DateTime.Now.ToString("ddMMyy_hhmmss").Trim();

                // Check if file already exists. If yes, delete it.  
                string fName = path + "/" + uin + ".txt";
                if (File.Exists(fName))
                {
                    File.Delete(fName);
                }
                else
                {
                    var ff = File.Create(fName);
                    ff.Close();
                    //FileSecurity fSecurity = new FileSecurity();
                    //fSecurity.AddAccessRule(new FileSystemAccessRule(fName, FileSystemRights.FullControl, AccessControlType.Allow));

                    File.WriteAllText(fName, DateTime.Now.ToLongTimeString());
                }

                return "Check Folder";




            }
            catch (Exception er)
            {
                return er.ToString();
            }
        }

      
    }

   

    
}