using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore
{
    public class DisctrictBLL
    {
        public static Response ListOfDistricts()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<District> md = new List<District>();
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from District");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new District()
                    {

                        DistrictId =dr["DistrictID"].ToString(),
                        DistrictName = dr["DistrictName"].ToString(),
                        IsDeleted = dr["IsDeleted"].ToString(),

                    });

                }

                if (md.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = md;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }

    }


}