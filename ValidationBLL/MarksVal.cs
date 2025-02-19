using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EasioCore;

namespace EasioCore
{
    public class MarksVal
    {
        public static string getInsertMarksValidation(Mark marks)
        {
            string retMsg = "";
            bool isValid = true;
            if(!validationBLL.IsNumber(marks.StudentID.ToString()))
            {
                isValid = false;
                retMsg = retMsg+"StudentID is not a Number <br/>";
            }

            if(validationBLL.IsNullOrEmpty(marks.StudentID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "StudentID is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.ClassID.ToString()))
            {
                isValid = false;
                retMsg = retMsg+"ClassID is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.ClassID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "ClassID is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.SectionID.ToString()))
            {
                isValid = false;
                retMsg = retMsg+"SectionID is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.SectionID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "SectionID is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.Rollno.ToString()))
            {
                isValid = false;
                retMsg = retMsg +"Rollno is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.Rollno.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "Rollno is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.MaxID.ToString()))
            {
                isValid = false;
                retMsg = retMsg+"MaxID is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.MaxID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "MaxID is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.UnitID.ToString()))
            {
                isValid = false;
                retMsg = retMsg+"UnitID is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.UnitID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "UnitID is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.SubjectID.ToString()))
            {
                isValid = false;
                retMsg = retMsg+"SubjectID is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.SubjectID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "SubjectID is Empty/Null <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.Current_Session.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "Current_Session is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.Status.ToString()))
            {
                isValid = false;
                retMsg = retMsg +"Status is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.StudentID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "Status is Empty/Null <br/>";
            }

            if (!validationBLL.IsNumber(marks.Marks.ToString()))
            {
                isValid = false;
                retMsg =retMsg+ "Marks is not a Number <br/>";
            }

            if (validationBLL.IsNullOrEmpty(marks.StudentID.ToString()))
            {
                isValid = false;
                retMsg = retMsg + "Marks is Empty/Null <br/>";
            }

            if (isValid)
                return "ok";
            return retMsg;
        }
    }
}