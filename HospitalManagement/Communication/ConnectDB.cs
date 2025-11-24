using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using Microsoft.Win32;

using System.Windows;
using System.Configuration;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.IO;


namespace HospitalManagement.Communication
{
    public class Patient
    {
        public int m_RegNo { get; set; }
        public string m_PatientName { get; set; }
        public DateTime m_DOB { get; set; }
        public string m_Gender { get; set; }
        public string m_mobileNo { get; set; }
        public string m_Address { get; set; }
        public StringBuilder m_CaseHistory { get; set; }
        public string m_Place { get; set; }
        public string m_FatherName { get; set; }
        public string m_MotherName { get; set; }
    }

    public class FilterControlStatus
    {
        public int m_RegNo { get; set; }
        public string m_PatientName { get; set; }
        public string m_MobileNo { get; set; }
    }

    public class CaseHistory
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public string DateOfConsulting { get; set; }
        public string MainComplaint { get; set; }
        public string SubComplaint { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public decimal HC { get; set; }
        public byte[] Medicine { get; set; }
        public string PaymentId { get; set; }
    }

    public class CaseHistoryForGrid
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public string DateOfConsulting { get; set; }
        public string MainComplaint { get; set; }
        public string SubComplaint { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public decimal HC { get; set; }
        public string HFA { get; set; }
        public string WFA { get; set; }
        public string HCFA { get; set; }
        public int CaseId { get; set; }
    }


    public class Payment
    {
        public int nPaymentId { get; set; }
        public int RegNo { get; set; }
        public string PatientName { get; set; }
        public DateTime PaidDate { get; set; }
        public byte[] Medicine { get; set; }
        public string Status { get; set; }
        public DateTime ConsultDate { get; set; }
        public int BalanceAmount { get; set; }
        public int PaidAmount { get; set; }
        public int TotalAmount { get; set; }
        public int BalancePaid { get; set; }
        public byte[] Miscellaneous { get; set; }
        public int CaseId { get; set; }
        public string PrescriptionIssued { get; set; }
    }

    public class PaymentCollection
    {
        public int RegNo { get; set; }
        public string PatientName { get; set; }
        public DateTime PaidDate { get; set; }
        public DateTime ConsultDate { get; set; }
        public int Medicine { get; set; }
        public int Consultation { get; set; }
        public int Balance { get; set; }
        public int BalancePaid { get; set; }
        public int Miscellaneous { get; set; }
        public string  Status { get; set; }
        public int PaidAmount { get; set; }
        public string BillNo { get; set; }
        public int CaseId { get; set; }
    }

    [Serializable]
    public class MiscellaneousItem
    {
        public string ItemName { get; set; }
        public int Rate { get; set; }
        public bool bBuyStatus { get; set; }
        public bool bConcession { get; set; }
        public bool bBill { get; set; }
    }

    [Serializable]
    public class Medicine
    {
        public int SlNo { get; set; }
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public int Rate { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Notes { get; set; }
        public bool bBuyStatus { get; set; }
        public bool bConcession { get; set; }
        public bool bBill { get; set; }
        public bool bRejectByPatient{ get; set; }
        public bool bPrescription { get; set; }
        public bool bAddedByNurse { get; set; }
    }

    public class MedicineGridView
    {
        public int SlNo { get; set; }
        public string MedicineName { get; set; }
        public int Quantity { get; set; }
        public int Rate { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Notes { get; set; }
        public bool bBuyStatus { get; set; }
        public bool bConcession { get; set; }
        public bool bBill { get; set; }
        public bool bRejectByPatient { get; set; }
        public bool bPrescription { get; set; }
        public int AvailableStock { get; set; }
        public int SoldStock { get; set; }
        public int TotalStock { get; set; }
        public bool bEnableQuantity { get; set; }
        public int DrugId { get; set; }
        public bool bAddedByNurse { get; set; }
    }



    public class CaseHistoryForPatient
    {
        public int SerialNo { get; set; }
        public int CaseId { get; set; }
        public string DateOfConsulting { get; set; }
        public string MainComplaint { get; set; }
        public string PaymentId { get; set; }
    }
    public class UserInfo
    {
        public int SerialNo { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    public class DrugsInfo
    {
        public int SerialNo { get; set; }
        public string DrugsName { get; set; }
        public int Rate { get; set; }
    }

    public class MasterDrugsItem
    {
        public int DrugId { get; set; }
        public string DrugName { get; set; }
        public decimal Rate { get; set; }
        public int TotalStock { get; set; }
        public int SoldStock { get; set; }
        public int AvailableStock { get; set; }
        public DateTime ItemDate { get; set; }
    }

    public class MasterDrugsItemGridView
    {
        public int SerialNo { get; set; }
        public int DrugId { get; set; }
        public string DrugName { get; set; }
        public decimal Rate { get; set; }
        public int TotalStock { get; set; }
        public int SoldStock { get; set; }
        public int AvailableStock { get; set; }
        public DateTime ItemDate { get; set; }
    }

    /// Interaction logic for RevisitPage.xaml
    public class PatientInfoForRevisit
    {
        public int SerialNo { get; set; }
        public int RegNo { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Place { get; set; }
        public string Status { get; set; }
    }

    public class OPPatientInfo
    {
        public string Name { get; set; }
        public int nRegNo { get; set; }
    }


    public class BillPrintData
    {
        public int RegNo { get; set; }
        public string BillNo { get; set; }
        public string Name { get; set; }
        public int PaymentId { get; set; }
        public int PaidAmount { get; set; }
        public int BalanceAmount { get; set; }
        public DateTime PaidDate { get; set; }
        public string PaidStatus { get; set; }
    }

    public class PrescriptionPrintData
    {
        public int RegNo { get; set; }
        public string Name { get; set; }
        public int PaymentId { get; set; }
        public DateTime ConsultDate { get; set; }
        public string MainComplaint { get; set; }
        public int caseId { get; set; }
    }

    class ConnectDB
    {
        string strSQLConnectionString;
        SqlConnection m_conn;

        private void OpenMySqlConnection()
        {
            m_conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Connection"].ToString());
            try
            {
                m_conn.Open();
                
            }   
            catch(Exception e)
            {
                System.Windows.MessageBox.Show(e.ToString());
                System.Windows.MessageBox.Show("Could not connect Database.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
        private void CloseMySqlConnection()
        {
            m_conn.Close();
        }
        private bool ReadDataConfig()
        {
            strSQLConnectionString = System.IO.File.ReadAllText(@"ClinicDataConfig.txt");
            System.Windows.MessageBox.Show(strSQLConnectionString);
            if (strSQLConnectionString == "")
            {
                return false;
            }
            return true; ;
        }
        public bool CheckLoginCredentials(string strUserRole,string strUserName, string strPassword)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Login where UserRole=@UserRole and User_Id=@User_Id and Password=@Password";
            cmd.Parameters.AddWithValue("@UserRole", strUserRole);
            cmd.Parameters.AddWithValue("@User_Id", strUserName);
            cmd.Parameters.AddWithValue("@Password", strPassword);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public int AddPatientDetails(Patient oPatient)
        {
            bool bAlreadyAdded = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO PatientInfo(RegNo,Name,DOB,Gender,MobileNo,Address,Place,CaseHistory,FatherName,MotherName)VALUES(@RegNo,@Name,@DOB,@Gender,@MobileNo,@Address,@Place,@CaseHistory,@FatherName,@MotherName)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", oPatient.m_RegNo);
            cmd.Parameters.AddWithValue("@Name", oPatient.m_PatientName);
            cmd.Parameters.AddWithValue("@DOB", oPatient.m_DOB);
            cmd.Parameters.AddWithValue("@Gender", oPatient.m_Gender);
            cmd.Parameters.AddWithValue("@MobileNo", oPatient.m_mobileNo);
            cmd.Parameters.AddWithValue("@Address", oPatient.m_Address);
            cmd.Parameters.AddWithValue("@Place", oPatient.m_Place);
            cmd.Parameters.AddWithValue("@FatherName", oPatient.m_FatherName);
            cmd.Parameters.AddWithValue("@MotherName", oPatient.m_MotherName);
            //cmd.Parameters.AddWithValue("@CaseHistory", oPatient.m_CaseHistory);
            if (oPatient.m_CaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@CaseHistory", SqlDbType.Text);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
                cmd.Parameters.AddWithValue("@CaseHistory", oPatient.m_CaseHistory.ToString());
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return oPatient.m_RegNo;
            }
            catch (System.Data.SqlClient.SqlException e)
            {
                CloseMySqlConnection();
                if (e.Number == 2627)
                {
                    bAlreadyAdded = true;
                }
               
                if(bAlreadyAdded)
                {
                    Patient oTemp = oPatient;
                    oTemp.m_RegNo = GetMaxRegNo() + 1;
                    AddPatientDetails(oTemp);
                    return oPatient.m_RegNo;
                }
                else
                  return 0;
            }
        }

        public int GetMaxRegNo()
        {
            int nMax= 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select MAX(RegNo) as Reg from PatientInfo";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["Reg"].ToString().CompareTo("") == 0)
                        nMax = 0;
                    else
                       nMax = int.Parse(dt.Rows[i]["Reg"].ToString());
                }
            }
            return nMax;
        }

        public DataTable GetAllPatient()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from PatientInfo";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;

        }

        public DataTable FilterPatientInfo(FilterControlStatus m_Filter)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            string strSQLCommandMain = "Select * from PatientInfo where ";
            string strSQLCommand = string.Empty;

            if (m_Filter.m_RegNo != 0)
            {
                strSQLCommand += "RegNo LIKE '" + m_Filter.m_RegNo + "%'";
            }

            if (m_Filter.m_PatientName != string.Empty)
            {
                if (strSQLCommand.Length > 0)
                    strSQLCommand += " and Name LIKE '" + m_Filter.m_PatientName + "%'";
                else
                    strSQLCommand += "Name LIKE '" + m_Filter.m_PatientName + "%'";
            }

            if (m_Filter.m_MobileNo != string.Empty)
            {
                if (strSQLCommand.Length > 0)
                    strSQLCommand += " and MobileNo LIKE'" + m_Filter.m_MobileNo + "%'";
                else
                    strSQLCommand += "MobileNo LIKE '" + m_Filter.m_MobileNo + "%'";
            }
           
            if (strSQLCommand.Length == 0)
            {
                strSQLCommandMain = "Select * from PatientInfo";
            }
            cmd.CommandText = strSQLCommandMain + strSQLCommand;
            cmd.Connection = m_conn;
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public Patient GetPatientInfo(int m_RegNo)
        {
            Patient patientTemp = new Patient();
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from PatientInfo where RegNo='" + m_RegNo + "'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
            {
                patientTemp.m_RegNo = int.Parse(myDataSet.Rows[0]["RegNo"].ToString());
                patientTemp.m_PatientName = myDataSet.Rows[0]["Name"].ToString();
                patientTemp.m_DOB = Convert.ToDateTime(myDataSet.Rows[0]["DOB"].ToString());
                patientTemp.m_Gender = myDataSet.Rows[0]["Gender"].ToString();
                patientTemp.m_mobileNo = myDataSet.Rows[0]["MobileNo"].ToString();
                patientTemp.m_Place = myDataSet.Rows[0]["Place"].ToString();
                patientTemp.m_Address = myDataSet.Rows[0]["Address"].ToString();
                patientTemp.m_CaseHistory =new StringBuilder( myDataSet.Rows[0]["CaseHistory"].ToString());
                patientTemp.m_FatherName = myDataSet.Rows[0]["FatherName"].ToString();
                patientTemp.m_MotherName = myDataSet.Rows[0]["MotherName"].ToString();
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Register Number.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return patientTemp;
        }

        public bool CheckAlreadyPatientOpenFileWithCloseStatus(int nRegNo)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where RegNo=@RegNo and Status='Close'";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public bool AddOpenFile(int nRegNo,string strName,string strStatus,DateTime dtOpenDate,string strTokenNo,TimeSpan strIntime,string fHeight,string fWeight,string fHeadCir)
        {
            //if (CheckAlreadyPatientOpenFileWithCloseStatus(nRegNo))
            //{
            //    DeleteOpenFile(nRegNo);
            //}
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO OpenFile(RegNo,Name,Status,OpenDate,TokenNo,InTime,Height,Weight,HeadCir)VALUES(@RegNo,@Name,@Status,@OpenDate,@TokenNo,@InTime,@Height,@Weight,@HeadCir)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Name", strName);
            cmd.Parameters.AddWithValue("@Status", strStatus);
            cmd.Parameters.AddWithValue("@OpenDate", dtOpenDate);
            cmd.Parameters.AddWithValue("@TokenNo", strTokenNo);
            cmd.Parameters.AddWithValue("@InTime", strIntime);
            cmd.Parameters.AddWithValue("@Height", fHeight);
            cmd.Parameters.AddWithValue("@Weight", fWeight);
            cmd.Parameters.AddWithValue("@HeadCir", fHeadCir);
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException e)
            {
                if (e.Number == 2627)
                {
                    System.Windows.MessageBox.Show("File has been already opened. " ,GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
                CloseMySqlConnection();
                return false;
            }
        }

        public DataTable GetOpenfilePatient()
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where OpenDate=@OpenDate order by InTime";
            cmd.Parameters.AddWithValue("@OpenDate", dtTodayDate);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;

        }
        public DataTable GetOpenfileHeightWeightHC(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile  WHERE RegNo=@RegNo";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;

        }
        public DataTable GetClosefilePatient()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where Status='Close'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;

        }
        public bool CheckFileCloseForPatient(int nRegNo)
        {
            bool bRet = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where Status='Close' and RegNo=@RegNo";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
                bRet = true;
            else
                bRet = false;
            return bRet;
           
        }

 
        public bool UpdatePatientInfo(Patient oPatient)
        {
            OpenMySqlConnection();

            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "UPDATE PatientInfo SET Name=@Name,DOB=@DOB,Gender=@Gender,MobileNo=@MobileNo,Address=@Address,Place=@Place,FatherName=@FatherName,MotherName=@MotherName WHERE RegNo=@RegNo";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", oPatient.m_RegNo);
            cmd.Parameters.AddWithValue("@Name", oPatient.m_PatientName);
            cmd.Parameters.AddWithValue("@DOB", oPatient.m_DOB);
            cmd.Parameters.AddWithValue("@Gender", oPatient.m_Gender);
            cmd.Parameters.AddWithValue("@MobileNo", oPatient.m_mobileNo);
            cmd.Parameters.AddWithValue("@Address", oPatient.m_Address);
            cmd.Parameters.AddWithValue("@Place", oPatient.m_Place);
            cmd.Parameters.AddWithValue("@FatherName", oPatient.m_FatherName);
            cmd.Parameters.AddWithValue("@MotherName", oPatient.m_MotherName);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    System.Windows.MessageBox.Show("Invalid Register Number.Please verify the Register number. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                    CloseMySqlConnection();
                    return false;
                }

                CloseMySqlConnection();
                if(CheckAlreadyPatientOpenFile(oPatient.m_RegNo))
                {
                    if (UpdateNameToOpenFile(oPatient.m_RegNo, oPatient.m_PatientName))
                    {
                        return true;
                    }
                    else
                        return false;
                }
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        public bool CheckAlreadyPatientInOpenFileWithOpenStatus(int nRegNo)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where RegNo=@RegNo and Status='Open'";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }
        public bool DeleteOpenFile(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "DELETE FROM OpenFile WHERE RegNo=@RegNo";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool CheckAlreadyPatientOpenFile(int nRegNo)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where RegNo=@RegNo";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public bool UpdateNameToOpenFile(int nRegNo,string strName)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE OpenFile SET Name=@Name WHERE RegNo=@RegNo";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Name", strName);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    System.Windows.MessageBox.Show("Invalid Register Number.Please verify the Register number. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool UpdateAppointmentForStatus(int nRegNo, string strStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Appointment SET Status=@Status WHERE RegNo=@RegNo and DOA=@DOA";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Status", strStatus);
            cmd.Parameters.AddWithValue("@DOA", dtTodayDate);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                   // MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                else
                {
                    CloseMySqlConnection();
                }

                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool UpdateOpenFile(int nRegNo, string strStatus)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE OpenFile SET Status=@Status WHERE RegNo=@RegNo";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Status", strStatus);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    System.Windows.MessageBox.Show("Invalid Register Number.Please verify the Register number ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                    CloseMySqlConnection();
                    return false;
                }
                else
                {
                    CloseMySqlConnection();
                    UpdateAppointmentForStatus(nRegNo, strStatus);
                }
                
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public string GetPatientStaus(int nRegNo)
        {
            string strStatus = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from OpenFile where RegNo='" + nRegNo + "'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
            {
                strStatus = myDataSet.Rows[0]["Status"].ToString();
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Register Number.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return strStatus;
        }

        public DataTable GetUsetList()
        {

            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Login ";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            return dt;
        }

        public bool CheckAlreadyUserExist(string strUserName, string strPassword)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Login where User_Id=@User_Id and Password=@Password";
            cmd.Parameters.AddWithValue("@User_Id", strUserName);
            cmd.Parameters.AddWithValue("@Password", strPassword);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public bool DeleteUser(string strUserName)
        {
            string strCategory = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "DELETE from Login where User_Id=@User_Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@User_Id", strUserName);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                //System.Windows.MessageBox.Show("User Deleted.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return true;

            }
            catch (Exception e)
            {
               // System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateLogin(string strUserName, string password, string strcategory)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "UPDATE Login SET  Password=@Password,UserRole=@UserRole where User_Id=@User_Id";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@User_Id", strUserName);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@UserRole", strcategory);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
              //  System.Windows.MessageBox.Show("User updated successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            catch (Exception e)
            {
               // System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool CreateNewUser(string User_Id, string Password, string userCategory)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO Login(User_Id,Password,UserRole)VALUES(@User_Id,@Password,@UserRole)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@User_Id", User_Id);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@UserRole", userCategory);
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                //System.Windows.MessageBox.Show("New User created successfully", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return true;

            }
            catch (Exception e)
            {
                //System.Windows.MessageBox.Show("Create failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }

        }

        public bool ClearPreviousRecordAppointment()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "DELETE FROM Appointment WHERE DOA < CONVERT(date, GETDATE())";
            cmd.Connection = m_conn;

            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool ClearPreviousRecord()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "DELETE FROM OpenFile WHERE OpenDate < CONVERT(date, GETDATE())";
            cmd.Connection = m_conn;
           
            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool CheckAlreadyPatientInRegister(int nRegNo)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from PatientInfo where RegNo=@RegNo";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }


        public bool CheckAlreadyBookAppointmentInSameDay(int nRegNo,DateTime dtAppointmentDate)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment where RegNo=@RegNo and DOA=@DOA";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@DOA", dtAppointmentDate);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }
        public bool BookAppointment(int nRegNo,string strName, DateTime dtBookingDate,DateTime dtAppointmentDate,string strTimeslot,string strStatus,string strReason)
        {
            if(!CheckAlreadyPatientInRegister(nRegNo))
            {
               // MessageBox.Show("Invalid Register Number.Contact Admin");
                return false;
            }
            if (CheckAlreadyBookAppointmentInSameDay(nRegNo, dtAppointmentDate))
            {
                //MessageBox.Show("Already Book appointment for same day.Contact Admin");
                return false;
            }
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO Appointment(RegNo,Name,DOB,DOA,TimeSlot,Status,Reason)VALUES(@RegNo,@Name,@DOB,@DOA,@TimeSlot,@Status,@Reason)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Name", strName);
            cmd.Parameters.AddWithValue("@Status", strStatus);
            cmd.Parameters.AddWithValue("@DOB", dtBookingDate);
            cmd.Parameters.AddWithValue("@DOA", dtAppointmentDate);
            cmd.Parameters.AddWithValue("@TimeSlot", strTimeslot);
            cmd.Parameters.AddWithValue("@Reason", strReason);
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException e)
            {
                if (e.Number == 2627)
                {
                    System.Windows.MessageBox.Show("File has been already opened. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
                CloseMySqlConnection();
                return false;
            }
        }

        public DataTable GetPatientInfoForView(FilterControlStatus m_Filter)
        {
            DataTable dt = new DataTable();
            if (m_Filter.m_RegNo == 0 && m_Filter.m_PatientName == "" && m_Filter.m_MobileNo == "")
                return dt;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            string strSQLCommandMain = "Select * from PatientInfo where ";
            string strSQLCommand = string.Empty;

            if (m_Filter.m_RegNo != 0)
            {
                strSQLCommand += "RegNo = '" + m_Filter.m_RegNo + "'";
            }

            if (m_Filter.m_PatientName != string.Empty)
            {
                    strSQLCommand += "Name='" + m_Filter.m_PatientName + "'";
            }

            if (m_Filter.m_MobileNo != string.Empty)
            {
                    strSQLCommand += "MobileNo ='" + m_Filter.m_MobileNo + "'";
            }
            cmd.CommandText = strSQLCommandMain + strSQLCommand;
            cmd.Connection = m_conn;
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public bool CheckAlreadyInAppointment(int nRegNo)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment where RegNo=@RegNo and DOA=@DOA";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@DOA", dtTodayDate);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }
        public string GetTokenNo(int nRegNo)
        {
            
            string strToken = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select TokenNo from OpenFile";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            List<int> lstWaiting = new List<int>();
            List<int> lstAppointment = new List<int>();

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string strTemp = dt.Rows[i]["TokenNo"].ToString();
                    if (strTemp.Contains("W") == true)
                    {
                        string[] tokens = strTemp.ToString().Split('-');
                        lstWaiting.Add(int.Parse(tokens[1]));
                    }
                    else
                    {
                        string[] tokens = strTemp.ToString().Split('-');
                        lstAppointment.Add(int.Parse(tokens[1]));
                    }
                }
            }
            if(CheckAlreadyInAppointment(nRegNo))
            {
                if (lstAppointment.Count > 0)
                {
                    strToken = "A-" + (lstAppointment.Count + 1);
                }
                else
                    strToken = "A-1";
            }
            else
            {
                if (lstWaiting.Count > 0)
                {
                    strToken = "W-" + (lstWaiting.Count + 1);
                }
                else
                    strToken = "W-1";
            }
            return strToken;
        }


        public string GetAlreadyExistsTokenNo(int nRegNo)
        {
            string strToken = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select TokenNo from OpenFile where RegNo=@RegNo and Status='Open'";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            List<int> lstWaiting = new List<int>();
            List<int> lstAppointment = new List<int>();

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    strToken = dt.Rows[i]["TokenNo"].ToString();
                }
            }
            else
                strToken = "";
            return strToken;
        }


        public DataTable GetTodayAppointmentList()
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment where  DOA=@DOA";
            cmd.Parameters.AddWithValue("@DOA", dtTodayDate);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public bool UpdateOpenFileForAppointment(int nRegNo)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Appointment SET Status=@Status WHERE RegNo=@RegNo and DOA=@DOA";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Status", "Open");
            cmd.Parameters.AddWithValue("@DOA", dtTodayDate);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public string GetAppointmenttime(int nRegNo)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            string strToken = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select TimeSlot from Appointment where RegNo=@RegNo and DOA=@DOA";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@DOA", dtTodayDate);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            List<int> lstWaiting = new List<int>();
            List<int> lstAppointment = new List<int>();

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    strToken = dt.Rows[i]["TimeSlot"].ToString();
                }
            }
            else
                strToken = "";
            return strToken;
        }

        public DataTable GetAppointmentHistory()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment order by DOA";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

       

        public List<string> GetBookedTimeSlotList(DateTime dtAppointmentDate)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select TimeSlot from Appointment where DOA=@DOA and Status <> 'close'";
            cmd.Parameters.AddWithValue("@DOA", dtAppointmentDate);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            List<string> lstTimeSlot = new List<string>();    
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    lstTimeSlot.Add(dt.Rows[i]["TimeSlot"].ToString());
                }
            }
            return lstTimeSlot;
        }


        public DataTable GetAppointmentHistoryForCancel()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment where Status='Booked'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public bool CancelAppointment(int nRegNo,DateTime dtAppointmentDate)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "DELETE FROM Appointment WHERE RegNo=@RegNo and DOA=@DOA and Status='Booked'";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@DOA", dtAppointmentDate);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public DataTable GetCaseHistoryFromRegNo(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from CaseHistory where RegNo=@RegNo order by ConsultDate";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public DataTable GetAppointmentHistoryFromRegNo(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment where RegNo=@RegNo  order by DOA";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public bool AddCaseHistory(CaseHistory objCase)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO CaseHistory(RegNo,ConsultDate,MainComment,SubComment,Height,Width,HeadCir,Medicine,PaymentId)VALUES(@RegNo,@ConsultDate,@MainComment,@SubComment,@Height,@Width,@HeadCir,@Medicine,@PaymentId)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", objCase.RegNo);
            cmd.Parameters.AddWithValue("@ConsultDate", Convert.ToDateTime(objCase.DateOfConsulting));
            cmd.Parameters.AddWithValue("@MainComment", objCase.MainComplaint);
            cmd.Parameters.AddWithValue("@SubComment", objCase.SubComplaint);
            cmd.Parameters.AddWithValue("@Height", objCase.Height);
            cmd.Parameters.AddWithValue("@Width", objCase.Weight);
            cmd.Parameters.AddWithValue("@HeadCir", objCase.HC);
            cmd.Parameters.AddWithValue("@PaymentId", objCase.PaymentId);
            if (objCase.Medicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, objCase.Medicine.Length);
                param.Value = objCase.Medicine;
                cmd.Parameters.Add(param);
            }
            
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException e)
            {
                if (e.Number == 2627)
                {
                    System.Windows.MessageBox.Show("File has been already opened. ", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                }
                CloseMySqlConnection();
                return false;
            }
        }



       

        public bool UpdateCaseHistoryFromCaseId(int nCaseId,int nRegNo,DateTime dtConsult, string strMain, string strComment, decimal nHeight, decimal nWeight, decimal nHC,byte[] strMedicine,string strPaymentId)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE CaseHistory SET MainComment=@MainComment ,SubComment=@SubComment,Height=@Height,Width=@Width,HeadCir=@HeadCir,Medicine=@Medicine,PaymentId=@PaymentId  WHERE CaseId=@CaseId and RegNo=@RegNo";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@MainComment", strMain);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@SubComment", strComment);
            cmd.Parameters.AddWithValue("@Height", nHeight);
            cmd.Parameters.AddWithValue("@Width", nWeight);
            cmd.Parameters.AddWithValue("@HeadCir", nHC);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@PaymentId", strPaymentId);
            
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }
           

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }

                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        
        public bool UpdateMedicineToCaseHistoryAndPayment(int nRegNo, int nCaseId, byte[] strMedicineCaseHistory,byte[] strMedicinePayment,int nTotal,int nBalance,string strPaidStatus,int nPaymentId)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE CaseHistory SET Medicine=@Medicine  WHERE CaseId=@CaseId and RegNo=@RegNo";
            cmd.Connection = m_conn;
          
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }
           
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                if(nPaymentId == 0)
                    UpdateMedicineInfoToPayment(nRegNo, nCaseId, strMedicinePayment, nTotal,nBalance,strPaidStatus);
                else
                    UpdateMedicineInfoToPayment1(nRegNo, nPaymentId, strMedicinePayment, nTotal, nBalance, strPaidStatus);
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateMedicineInfoToPayment(int nRegNo,int nCaseId, byte[] strMedicine,int ntotal,int nBalance,string strPaidStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,TotalAmount=@TotalAmount,BalanceAmount=@BalanceAmount,PaidStatus=@PaidStatus  WHERE CaseId=@CaseId and RegNo=@RegNo";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@TotalAmount", ntotal);
            cmd.Parameters.AddWithValue("@BalanceAmount", nBalance);
            cmd.Parameters.AddWithValue("@PaidStatus", strPaidStatus);
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }
            

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        public bool UpdateMedicineInfoToPayment1(int nRegNo, int nPaymentId, byte[] strMedicine, int ntotal, int nBalance,string strPaidStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,TotalAmount=@TotalAmount,BalanceAmount=@BalanceAmount,PaidStatus=@PaidStatus  WHERE Id=@Id and RegNo=@RegNo";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@TotalAmount", ntotal);
            cmd.Parameters.AddWithValue("@BalanceAmount", nBalance);
            cmd.Parameters.AddWithValue("@PaidStatus", strPaidStatus);
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }


            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool UpdateNewMedicineToPaymentFromCaseHistory(int nRegNo, int nPaymentId, byte[] strMedicine, int ntotal,int BalanceAmount,int BalancePaid,string PaidStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,BalanceAmount=@BalanceAmount,PaidStatus=@PaidStatus,TotalAmount=@TotalAmount,BalancePaid=@BalancePaid  WHERE Id=@Id and RegNo=@RegNo";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@TotalAmount", ntotal);
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            cmd.Parameters.AddWithValue("@BalanceAmount", BalanceAmount);
            cmd.Parameters.AddWithValue("@BalancePaid", BalancePaid);
            cmd.Parameters.AddWithValue("@PaidStatus", PaidStatus);
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }


            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool UpdateNewMedicineToPaymentFromCaseHistory1(int nRegNo, int nCaseId, byte[] strMedicine, int ntotal, int BalanceAmount, int BalancePaid, string PaidStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,BalanceAmount=@BalanceAmount,PaidStatus=@PaidStatus,TotalAmount=@TotalAmount,BalancePaid=@BalancePaid  WHERE CaseId=@CaseId and RegNo=@RegNo";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@TotalAmount", ntotal);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@BalanceAmount", BalanceAmount);
            cmd.Parameters.AddWithValue("@BalancePaid", BalancePaid);
            cmd.Parameters.AddWithValue("@PaidStatus", PaidStatus);
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }


            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }


        public bool DeleteCaseHistoryFromCaseId(int nCaseId)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Delete CaseHistory WHERE CaseId=@CaseId";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Delete failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool DeleteCaseHistoryFromPaymentId(string strPaymentId)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Delete CaseHistory WHERE PaymentId LIKE'" + strPaymentId + "%'";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@PaymentId", strPaymentId);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Delete failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool UpdateAppointment(DateTime dtAppointment, int nRegNo,DateTime dtAppointmentModify,string strTimeSlot,string strReason)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Appointment SET DOA=@DOA,TimeSlot=@TimeSlot,Reason=@Reason,DOB=@DOB  WHERE RegNo=@RegNo and DOA=@DOAA";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@DOAA", dtAppointment.Date);
            cmd.Parameters.AddWithValue("@DOA", dtAppointmentModify.Date);
            cmd.Parameters.AddWithValue("@DOB", dtTodayDate);
            cmd.Parameters.AddWithValue("@TimeSlot", strTimeSlot);
            cmd.Parameters.AddWithValue("@Reason", strReason);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    //return false;
                }
                CloseMySqlConnection();
                //return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
            return true;
        }

        public DataTable GetAppointmentInfo(int nRegNo, DateTime dtAppointment)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Appointment where RegNo=@RegNo and DOA=@DOA";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@DOA", dtAppointment.Date);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public int GetMaxPaymentId()
        {
            int nMax = 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select MAX(Id) as PaymentId from Payment";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["PaymentId"].ToString().CompareTo("") == 0)
                        nMax = 0;
                    else
                        nMax = int.Parse(dt.Rows[i]["PaymentId"].ToString());
                }
            }
            return nMax;
        }

        public bool AddPayment(Payment oPayment)
        {
            bool bAlreadyAdded = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO Payment(Id,RegNo,Name,PaidDate,Medicine,ConsultDate,PaidStatus,BalanceAmount,PaidAmount,TotalAmount,Miscellaneous,BalancePaid,CaseId,PrescriptionIssued)VALUES(@Id,@RegNo,@Name,@PaidDate,@Medicine,@ConsultDate,@PaidStatus,@BalanceAmount,@PaidAmount,@TotalAmount,@Miscellaneous,@BalancePaid,@CaseId,@PrescriptionIssued)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@Id", oPayment.nPaymentId);
            cmd.Parameters.AddWithValue("@RegNo", oPayment.RegNo);
            cmd.Parameters.AddWithValue("@Name", oPayment.PatientName);
            cmd.Parameters.AddWithValue("@PaidDate", oPayment.PaidDate);
            cmd.Parameters.AddWithValue("@ConsultDate", oPayment.ConsultDate);
            cmd.Parameters.AddWithValue("@PaidStatus", oPayment.Status);
            cmd.Parameters.AddWithValue("@BalanceAmount", oPayment.BalanceAmount);
            cmd.Parameters.AddWithValue("@PaidAmount", oPayment.PaidAmount);
            cmd.Parameters.AddWithValue("@TotalAmount", oPayment.TotalAmount);
            cmd.Parameters.AddWithValue("@BalancePaid", oPayment.BalancePaid);
            cmd.Parameters.AddWithValue("@CaseId", oPayment.CaseId);
            cmd.Parameters.AddWithValue("@PrescriptionIssued", oPayment.PrescriptionIssued);
            if (oPayment.Medicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, oPayment.Medicine.Length);
                param.Value = oPayment.Medicine;
                cmd.Parameters.Add(param);
            }
            if (oPayment.Miscellaneous == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Miscellaneous", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Miscellaneous", SqlDbType.Binary, oPayment.Miscellaneous.Length);
                param.Value = oPayment.Miscellaneous;
                cmd.Parameters.Add(param);
            }

            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                if (ex.Number == 2627)
                {
                    bAlreadyAdded = true;
                }

                if (bAlreadyAdded)
                {
                    Payment oTemp = oPayment;
                    oTemp.nPaymentId = GetMaxPaymentId() + 1;
                    if (AddPayment(oTemp))
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
        }

        public bool UpdatePayment(Payment oPayment)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET PaidStatus=@PaidStatus,Medicine=@Medicine,PaidDate=@PaidDate,BalanceAmount=@BalanceAmount,PaidAmount=@PaidAmount,TotalAmount=@TotalAmount,Miscellaneous=@Miscellaneous,BalancePaid=@BalancePaid  WHERE RegNo=@RegNo and Id=@Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@Id", oPayment.nPaymentId);
            cmd.Parameters.AddWithValue("@RegNo", oPayment.RegNo);
            cmd.Parameters.AddWithValue("@Name", oPayment.PatientName);
            cmd.Parameters.AddWithValue("@ConsultDate", oPayment.ConsultDate);
            cmd.Parameters.AddWithValue("@PaidDate", oPayment.PaidDate);
            cmd.Parameters.AddWithValue("@BalanceAmount", oPayment.BalanceAmount);
            cmd.Parameters.AddWithValue("@PaidAmount", oPayment.PaidAmount);
            cmd.Parameters.AddWithValue("@PaidStatus", oPayment.Status);
            cmd.Parameters.AddWithValue("@TotalAmount", oPayment.TotalAmount);
            cmd.Parameters.AddWithValue("@BalancePaid", oPayment.BalancePaid);
            if (oPayment.Medicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, oPayment.Medicine.Length);
                param.Value = oPayment.Medicine;
                cmd.Parameters.Add(param);
            }
            if (oPayment.Miscellaneous == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Miscellaneous", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter paramMisc = new SqlParameter("@Miscellaneous", SqlDbType.Binary, oPayment.Miscellaneous.Length);
                paramMisc.Value = oPayment.Miscellaneous;
                cmd.Parameters.Add(paramMisc);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        public bool UpdatePaymentForCaseHistory1(int nRegNo,int nPaymentId,byte[] strMedicine,int nTotalAmount,string strPaidStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,TotalAmount=@TotalAmount,PaidStatus=@PaidStatus  WHERE RegNo=@RegNo and Id=@Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@PaidStatus", strPaidStatus);
            cmd.Parameters.AddWithValue("@TotalAmount", nTotalAmount);
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        public bool UpdatePaymentForCaseHistory(int nRegNo, int nCaseId, byte[] strMedicine, int nTotalAmount)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,TotalAmount=@TotalAmount  WHERE RegNo=@RegNo and CaseId=@CaseId";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);

            cmd.Parameters.AddWithValue("@TotalAmount", nTotalAmount);
            if (strMedicine == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicine.Length);
                param.Value = strMedicine;
                cmd.Parameters.Add(param);
            }
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        public bool UpdatePaymentStatusForPWBUser(Payment oPayment)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET PaidStatus=@PaidStatus,PaidDate=@PaidDate,BalanceAmount=@BalanceAmount,PaidAmount=@PaidAmount,TotalAmount=@TotalAmount,BalancePaid=@BalancePaid  WHERE RegNo=@RegNo and Id=@Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@Id", oPayment.nPaymentId);
            cmd.Parameters.AddWithValue("@RegNo", oPayment.RegNo);
            cmd.Parameters.AddWithValue("@Name", oPayment.PatientName);
            cmd.Parameters.AddWithValue("@ConsultDate", oPayment.ConsultDate);
            cmd.Parameters.AddWithValue("@PaidDate", oPayment.PaidDate);
            cmd.Parameters.AddWithValue("@BalanceAmount", oPayment.BalanceAmount);
            cmd.Parameters.AddWithValue("@PaidAmount", oPayment.PaidAmount);
            cmd.Parameters.AddWithValue("@PaidStatus", oPayment.Status);
            cmd.Parameters.AddWithValue("@TotalAmount", oPayment.TotalAmount);
            cmd.Parameters.AddWithValue("@BalancePaid", oPayment.BalancePaid);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public DataTable GetPaymentGateway()
        {
            DateTime today = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment  where CAST(PaidDate as date)=@PaidDate and PaidStatus<>@PaidStatus";
            cmd.Parameters.AddWithValue("@PaidStatus", "Paid");
            cmd.Parameters.AddWithValue("@PaidDate", today);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }
        public DataTable GetPaymentGateway1()
        {
            DateTime today = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            //cmd.CommandText = "Select * from Payment p,OpenFile o  where p.RegNo=o.RegNo and o.Status='Close' and CAST(p.PaidDate as date)=@PaidDate";
            cmd.CommandText = "select * from OpenFile where Status='Open'";
            cmd.Parameters.AddWithValue("@PaidStatus", "Paid");
            cmd.Parameters.AddWithValue("@PaidDate", today.Date);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }


        public string GetPaidStatus(int nPaymentId,int nRegNo)
        {
            string strStatus = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select PaidStatus from Payment  WHERE RegNo=@RegNo and Id=@Id";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                strStatus = dt.Rows[0]["PaidStatus"].ToString();
            }
            else
            {
                strStatus="NA";
            }
            return strStatus;
        }

        public DataTable GetPaymentInfoFromPaymentId(int nRegNo, int nPaymentId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where RegNo=@RegNo and Id=@Id";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }
        public string GetPatientName(int nRegNo)
        {
            string strStatus = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from PatientInfo where RegNo='" + nRegNo + "'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
            {
                strStatus = myDataSet.Rows[0]["Name"].ToString();
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Register Number.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return strStatus;
        }

        public DataTable GetAccountHistory(DateTime dtFrom,DateTime dtTo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select * from Payment_Collection where PaidDate between @FromDate and @ToDate";
            cmd.Parameters.AddWithValue("@FromDate", dtFrom.Date);
            cmd.Parameters.AddWithValue("@ToDate", dtTo.Date);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }
        public string CalculateSendinal(DataTable myDataSet, decimal dValue)
        {
            string strStatus = string.Empty;
            if (myDataSet.Rows[0]["SD4neg"] == DBNull.Value)
                return "";
            Decimal SD4neg = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD4neg"].ToString()), 1);
            if (myDataSet.Rows[0]["SD3neg"] == DBNull.Value)
                return "";
            Decimal SD3neg = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD3neg"].ToString()), 1);
            if (myDataSet.Rows[0]["SD2neg"] == DBNull.Value)
                return "";
            Decimal SD2neg = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD2neg"].ToString()), 1);
            if (myDataSet.Rows[0]["SD1neg"] == DBNull.Value)
                return "";
            Decimal SD1neg = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD1neg"].ToString()), 1);
            if (myDataSet.Rows[0]["SD0"] == DBNull.Value)
                return "";
            Decimal SD0 = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD0"].ToString()), 1);
            if (myDataSet.Rows[0]["SD1"] == DBNull.Value)
                return "";
            Decimal SD1 = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD1"].ToString()), 1);
            if (myDataSet.Rows[0]["SD2"] == DBNull.Value)
                return "";
            Decimal SD2 = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD2"].ToString()), 1);
            if (myDataSet.Rows[0]["SD3"] == DBNull.Value)
                return "";
            Decimal SD3 = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD3"].ToString()), 1);
            if (myDataSet.Rows[0]["SD4"] == DBNull.Value)
                return "";
            Decimal SD4 = Math.Round(Convert.ToDecimal(myDataSet.Rows[0]["SD4"].ToString()), 1);

            if (dValue < SD4neg)
                strStatus = "< -4";
            else if (dValue == SD4neg)
                strStatus = "-4";
            else if (dValue > SD4neg && dValue < SD3neg)
                strStatus = "-4 to -3";
            else if (dValue == SD3neg)
                strStatus = "-3";
            else if (dValue > SD3neg && dValue < SD2neg)
                strStatus = "-3 to -2";
            else if (dValue == SD2neg)
                strStatus = "-2";
            else if (dValue > SD2neg && dValue < SD1neg)
                strStatus = "-2 to -1";
            else if (dValue == SD1neg)
                strStatus = "-1";
            else if (dValue > SD1neg && dValue < SD0)
                strStatus = "-1 to 0";
            else if (dValue == SD0)
                strStatus = "0";
            else if (dValue > SD0 && dValue < SD1)
                strStatus = "0 to 1";
            else if (dValue == SD1)
                strStatus = "1";
            else if (dValue > SD1 && dValue < SD2)
                strStatus = "1 to 2";
            else if (dValue == SD2)
                strStatus = "2";
            else if (dValue > SD2 && dValue < SD3)
                strStatus = "2 to 3";
            else if (dValue == SD3)
                strStatus = "3";
            else if (dValue > SD3 && dValue < SD4)
                strStatus = "3 to 4";
            else if (dValue == SD4)
                strStatus = "4";
            else if (dValue > SD4)
                strStatus = "> 4";
            return strStatus;
        }

        public string GetHFA(int nDays,decimal dHeight,string strGender)
        {
            string strStatus = string.Empty;
            if (nDays > 1856)
            {

                return "NA";
            }
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            if(strGender == "Male")
                cmd.CommandText = "Select * from HFA_Boys where Day='" + nDays + "'";
            else
                cmd.CommandText = "Select * from HFA_Girls where Day='" + nDays + "'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
            {
                strStatus = CalculateSendinal(myDataSet, dHeight);
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Register Number.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return strStatus;
        }

        public string GetWFA(int nDays, decimal dWeight, string strGender)
        {
            string strStatus = string.Empty;
            if (nDays > 1856)
            {
                return "NA";
            }
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            if (strGender == "Male")
                cmd.CommandText = "Select * from WFA_Boys where Day='" + nDays + "'";
            else
                cmd.CommandText = "Select * from WFA_Girls where Day='" + nDays + "'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
            {
                strStatus = CalculateSendinal(myDataSet, dWeight);
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Register Number.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return strStatus;
        }

        public string GetHCFA(int nDays, decimal dHeadCir, string strGender)
        {
            string strStatus = string.Empty;
            if(nDays >1856)
            {

                return "NA";
            }
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            if (strGender == "Male")
                cmd.CommandText = "Select * from HCFA_Boys where Day='" + nDays + "'";
            else
                cmd.CommandText = "Select * from HCFA_Girls where Day='" + nDays + "'";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            if (myDataSet.Rows.Count > 0)
            {
                strStatus = CalculateSendinal(myDataSet, dHeadCir);
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Register Number.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return strStatus;
        }


        public DataTable GetDrugsList()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select * from Drugs";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public DataTable GetCaseHistoryFromCaseId(int nRegNo,int nCaseId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from CaseHistory where RegNo=@RegNo and CaseId=@CaseId";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public DataTable GetAllCaseHistory()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from CaseHistory";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public byte[] SerializeList<T>(List<T> list)
        {
            MemoryStream ms = new MemoryStream();
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, list);
            ms.Position = 0;
            byte[] serializedList = new byte[ms.Length];
            ms.Read(serializedList, 0, (int)ms.Length);
            ms.Close();
            return serializedList;
        }

        public List<T> DeserializeList<T>(byte[] data)
        {
            try
            {
                MemoryStream ms = new MemoryStream();
                ms.Write(data, 0, data.Length);
                ms.Position = 0;
                BinaryFormatter bf = new BinaryFormatter();
                List<T> list = bf.Deserialize(ms) as List<T>;
                return list;
            }
            catch (SerializationException ex)
            {
                // Handle deserialization problems here.
                return null;
            }

        }

        public DataTable GetPaymentInfoForPatient(int nRegNo)
        {
            DateTime today = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where RegNo=@RegNo";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public DataTable GetPaymentInfoForNotPaidPatient(int nRegNo)
        {
            DateTime today = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where RegNo=@RegNo and PaidStatus<>@PaidStatus";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@PaidStatus", "Paid");
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public bool AddPaymentCollection(PaymentCollection oPayment)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO Payment_Collection(RegNo,Name,ConsultDate,PaidDate,Medicine,Consultation,Balance,PaidStatus,Miscellaneous,BalancePaid,PaidAmount,BillNo)VALUES(@RegNo,@Name,@ConsultDate,@PaidDate,@Medicine,@Consultation,@Balance,@PaidStatus,@Miscellaneous,@BalancePaid,@PaidAmount,@BillNo)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", oPayment.RegNo);
            cmd.Parameters.AddWithValue("@Name", oPayment.PatientName);
            cmd.Parameters.AddWithValue("@PaidDate", oPayment.PaidDate);
            cmd.Parameters.AddWithValue("@ConsultDate", oPayment.ConsultDate);
            cmd.Parameters.AddWithValue("@Medicine", oPayment.Medicine);
            cmd.Parameters.AddWithValue("@Consultation", oPayment.Consultation);
            cmd.Parameters.AddWithValue("@Balance", oPayment.Balance);
            cmd.Parameters.AddWithValue("@PaidStatus  ", oPayment.Status);
            cmd.Parameters.AddWithValue("@Miscellaneous", oPayment.Miscellaneous);
            cmd.Parameters.AddWithValue("@BalancePaid  ", oPayment.BalancePaid);
            cmd.Parameters.AddWithValue("@PaidAmount  ", oPayment.PaidAmount);
            cmd.Parameters.AddWithValue("@BillNo  ", oPayment.BillNo);
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }
        }

        public bool CheckAlreadyInBillNo(string BillNo)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment_Collection where BillNo=@BillNo";
            cmd.Parameters.AddWithValue("@BillNo", BillNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public bool CheckAlreadyInCaseHistorySameDay(int nRegNo,int nCaseId)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from CaseHistory where RegNo=@RegNo and CaseId=@CaseId";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public DataTable GetMiscItemForPatient(int nRegNo, DateTime dtBoughtDate)
        {
            DateTime today = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from MiscItem where RegNo=@RegNo and  CAST(BoughtDate as date)=@BoughtDate";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@BoughtDate", dtBoughtDate.Date);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }
        public bool AddMiscItem(int nRegNo, DateTime dtOldBoughtDate,DateTime dtNewBoughtDate, byte[] oMisc)
        {
            bool bRet = false;
            if(CheckAlreadyInMiscItem(nRegNo, dtOldBoughtDate))
            {
                if (UpdateMiscItem(nRegNo, dtOldBoughtDate, dtNewBoughtDate, oMisc))
                {
                    bRet= true;
                }
                else
                    bRet= false;
            }
            else
            {
                if(AddNewMiscItem(nRegNo, dtNewBoughtDate, oMisc))
                {
                    bRet = true;
                }
                else
                    bRet = false;
            }
            return bRet;
        }

        public bool AddNewMiscItem(int nRegNo, DateTime dtBoughtDate,byte[] oMisc)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "INSERT INTO MiscItem(RegNo,BoughtDate,Miscellaneous)VALUES(@RegNo,@BoughtDate,@Miscellaneous)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@BoughtDate", dtBoughtDate.Date);
            if (oMisc == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Miscellaneous", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Miscellaneous", SqlDbType.Binary, oMisc.Length);
                param.Value = oMisc;
                cmd.Parameters.Add(param);
            }
          
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }
        }

        public bool UpdateMiscItem(int nRegNo, DateTime dtOldBoughtDate, DateTime dtnewBoughtDate, byte[] oMisc)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE MiscItem SET Miscellaneous=@Miscellaneous,BoughtDate=@BoughtDate  WHERE RegNo=@RegNo and CAST(BoughtDate as date)=@BoughtDateOld";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@BoughtDate", dtnewBoughtDate.Date);
            cmd.Parameters.AddWithValue("@BoughtDateOld", dtOldBoughtDate.Date);
            if (oMisc == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Miscellaneous", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Miscellaneous", SqlDbType.Binary, oMisc.Length);
                param.Value = oMisc;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool CheckAlreadyInMiscItem(int nRegNo, DateTime dtPaidDate)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from MiscItem where RegNo=@RegNo and CAST(BoughtDate as date)=@BoughtDate";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@BoughtDate", dtPaidDate.Date);

            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public int GetPaymentIdFromConsultDate(int nRegNo, int nCaseId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where RegNo=@RegNo and CaseId=@CaseId and PaidStatus=@PaidStatus";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@PaidStatus", "NP");
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            int PaymentId = 0;
            if (myDataSet.Rows.Count > 0)
            {
                PaymentId = int.Parse(myDataSet.Rows[0]["Id"].ToString());
            }
            else
            {
                PaymentId = 0;
            }
            return PaymentId;
        }

        public bool UpdateMedicineToCaseHistory(int nRegNo, int nCaseId, byte[] strMedicineCaseHistory)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE CaseHistory SET Medicine=@Medicine  WHERE CaseId=@CaseId and RegNo=@RegNo";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public DataTable GetPaymentInfoFromConsultDate(int nRegNo, int nCaseId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where RegNo=@RegNo and CaseId=@CaseId and PaidStatus=@PaidStatus";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@PaidStatus", "NP");
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
           
            return myDataSet;
        }

        public bool DeletePayment(int nPayemntId)
        {
            string strCategory = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "DELETE from Payment where Id=@Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@Id", nPayemntId);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                //System.Windows.MessageBox.Show("User Deleted.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return true;

            }
            catch (Exception e)
            {
                // System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }

        }

        public int GetBalanceAmountFromPaymentId(int nPaymentId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where Id=@Id";
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            int BalanceAmount = 0;
            if (myDataSet.Rows.Count > 0)
            {
                BalanceAmount = int.Parse(myDataSet.Rows[0]["BalanceAmount"].ToString());
            }
            else
            {
                BalanceAmount = 0;
            }
            return BalanceAmount;
        }


        public DataTable GetPaymentHistory()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public bool UpdateMedicineBillStatusToCaseHistory(string strPaymentId,byte[] strMedicineCaseHistory)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE CaseHistory SET Medicine=@Medicine  WHERE  PaymentId LIKE'" + strPaymentId + "%'";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@PaymentId", strPaymentId);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateMedicineBillStatusToPayment(int nPaymentId, byte[] strMedicineCaseHistory,byte[] strMisc)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine,Miscellaneous=@Miscellaneous  WHERE  Id=@Id";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

            if (strMisc == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Miscellaneous", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Miscellaneous", SqlDbType.Binary, strMisc.Length);
                param.Value = strMisc;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public DataTable GetTodayPrescription(int nRegNo,DateTime dtConsultDate)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from CaseHistory where RegNo=@RegNo and CAST(ConsultDate as date)=@ConsultDate";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@ConsultDate", dtConsultDate.Date);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public int GetMaxCaseId(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select MAX(CaseId) as MaxCaseId from CaseHistory where RegNo=@RegNo ";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            int nMaxCaseId = 0;
            if(myDataSet.Rows[0]["MaxCaseId"] == DBNull.Value)
            {
                return nMaxCaseId;
            }
            if (myDataSet.Rows.Count > 0)
            {
                nMaxCaseId = int.Parse(myDataSet.Rows[0]["MaxCaseId"].ToString());
            }
            else
            {
                nMaxCaseId = 0;
            }
            return nMaxCaseId;
        }

        public int GetMaxPaymentId(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select MAX(Id) as MaxPaymentId from Payment where RegNo=@RegNo ";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            int nMaxPaymentId = 0;
            if (myDataSet.Rows[0]["MaxPaymentId"] == DBNull.Value)
            {
                return nMaxPaymentId;
            }
            if (myDataSet.Rows.Count > 0)
            {
                nMaxPaymentId = int.Parse(myDataSet.Rows[0]["MaxPaymentId"].ToString());
            }
            else
            {
                nMaxPaymentId = 0;
            }
            return nMaxPaymentId;
        }

        public int GetCaseIdFromPaymentId(int nRegNo, string strPaymentId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from CaseHistory where RegNo=@RegNo and PaymentId LIKE'"+ strPaymentId +"%'";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            int nCaseId = 0;
            if (myDataSet.Rows.Count > 0)
            {
                nCaseId = int.Parse(myDataSet.Rows[0]["CaseId"].ToString());
            }
            else
            {
                nCaseId = 0;
            }
            return nCaseId;
        }

        public bool UpdateCaseIdToPayment(int nPaymentId, int nCaseId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET CaseId=@CaseId  WHERE  Id=@Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool AddDrugsItem(MasterDrugsItem oItem)
        {
            bool bAlreadyAdded = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
           cmd.CommandText = "INSERT INTO Drugs(DrugName,Rate,TotalStock,SoldStock,AvailableStock,ItemDate)VALUES(@DrugName,@Rate,@TotalStock,@SoldStock,@AvailableStock,@ItemDate)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@DrugName", oItem.DrugName);
            cmd.Parameters.AddWithValue("@Rate", oItem.Rate);
            cmd.Parameters.AddWithValue("@TotalStock", oItem.TotalStock);
            cmd.Parameters.AddWithValue("@SoldStock", oItem.SoldStock);
            cmd.Parameters.AddWithValue("@AvailableStock", oItem.AvailableStock);
            cmd.Parameters.AddWithValue("@ItemDate", oItem.ItemDate.Date);

            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                if (ex.Number == 2627)
                {
                    bAlreadyAdded = true;
                }

                if (bAlreadyAdded)
                {
                    MasterDrugsItem oTemp = oItem;
                    if (AddDrugsItem(oTemp))
                        return true;
                    else
                        return false;
                }
                else
                    return false;
            }
        }

        public DataTable GetAllDrugsItem()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;

        }

        public bool UpdateDrugsItem(MasterDrugsItem oItem)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Drugs SET DrugName=@DrugName,Rate=@Rate,TotalStock=@TotalStock,AvailableStock=@AvailableStock,ItemDate=@ItemDate  WHERE DrugId=@DrugId";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@DrugId", oItem.DrugId);
            cmd.Parameters.AddWithValue("@DrugName", oItem.DrugName);
            cmd.Parameters.AddWithValue("@Rate", oItem.Rate);
            cmd.Parameters.AddWithValue("@TotalStock", oItem.TotalStock);
            cmd.Parameters.AddWithValue("@AvailableStock", oItem.AvailableStock);
            cmd.Parameters.AddWithValue("@ItemDate", oItem.ItemDate.Date);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public bool DeleteDrugItem(int nDrugId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "DELETE FROM Drugs WHERE DrugId=@DrugId";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@DrugId", nDrugId);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Deletion failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }
        public int GetRateForDrugs(string strMedicineName)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select Rate from Drugs where DrugName=@DrugName";
            cmd.Parameters.AddWithValue("@DrugName", strMedicineName);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            int fRate = 0;
            if (dt.Rows.Count > 0)
            {
                fRate = Convert.ToInt32(dt.Rows[0]["Rate"].ToString());
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Drugs Name.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return fRate;
        }

        public DataTable GetDrugItemList()
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select * from Drugs";
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            return dt;
        }

        public bool CheckAlreadDrugItemExist(string strDrugName)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs where DrugName=@DrugName ";
            cmd.Parameters.AddWithValue("@DrugName", strDrugName);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public bool CheckAlreadDrugsyItemExistForUpdate(string strDrugName, int nDrugId)
        {
            bool b = false;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs where DrugName=@DrugName and DrugId<>@DrugId ";
            cmd.Parameters.AddWithValue("@DrugName", strDrugName);
            cmd.Parameters.AddWithValue("@DrugId", nDrugId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();

            if (dt.Rows.Count > 0)
                b = true;
            else
                b = false;
            return b;
        }

        public int GetDrugsAvailableStockList(int nDrugId)
        {
            int nStock = 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs where DrugId=@DrugId";
            cmd.Parameters.AddWithValue("@DrugId", nDrugId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                nStock = int.Parse(dt.Rows[0]["AvailableStock"].ToString());
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Drug Name.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return nStock;
        }

        public int GetDrugsSoldStockList(int nDrugId)
        {
            int nStock = 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs where DrugId=@DrugId";
            cmd.Parameters.AddWithValue("@DrugId", nDrugId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                nStock = int.Parse(dt.Rows[0]["SoldStock"].ToString());
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Drug Name.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return nStock;
        }

        public int GetDrugsTotalStockList(int nDrugId)
        {
            int nStock = 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs where DrugId=@DrugId";
            cmd.Parameters.AddWithValue("@DrugId", nDrugId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                nStock = int.Parse(dt.Rows[0]["TotalStock"].ToString());
            }
            else
            {
                System.Windows.MessageBox.Show("Invalid Item Name.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return nStock;
        }

        public bool UpdateDrugsStockList(int nDrugId, int nSoldStock, int nAvailableStock)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Drugs SET SoldStock=@SoldStock,AvailableStock=@AvailableStock  WHERE DrugId=@DrugId";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@DrugId", nDrugId);
            cmd.Parameters.AddWithValue("@SoldStock", nSoldStock);
            cmd.Parameters.AddWithValue("@AvailableStock", nAvailableStock);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public int GetDrugsId(string strDrugName)
        {
            int nDrugId = 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Drugs where DrugName=@DrugName";
            cmd.Parameters.AddWithValue("@DrugName", strDrugName);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                nDrugId = int.Parse(dt.Rows[0]["DrugId"].ToString());
            }
            else
            {
                //System.Windows.MessageBox.Show("Invalid Drug Name.", GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return nDrugId;
        }

        public int GetPaidAmount(int nCaseId,int nPaymentId)
        {
            int nPaidAmount = 0;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where Id=@Id and CaseId=@CaseId";
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            if (dt.Rows.Count > 0)
            {
                nPaidAmount = int.Parse(dt.Rows[0]["PaidAmount"].ToString());
            }
            return nPaidAmount;
        }

        public bool UpdateMedicinePrescriptionStatusToPayment(int nPaymentId, byte[] strMedicineCaseHistory)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine  WHERE  Id=@Id";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

          
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateMedicineBillStatusToPaymentForPrescription(int nPaymentId, byte[] strMedicineCaseHistory)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET Medicine=@Medicine  WHERE  Id=@Id";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateMedicineBillStatusToCaseHistoryForPrescription(string strPaymentId, byte[] strMedicineCaseHistory)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE CaseHistory SET Medicine=@Medicine  WHERE  PaymentId LIKE'" + strPaymentId + "%'";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@PaymentId", strPaymentId);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateMedicineToCaseHistoryForPrescription(int nCaseId, byte[] strMedicineCaseHistory)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE CaseHistory SET Medicine=@Medicine  WHERE  CaseId=@CaseId";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            if (strMedicineCaseHistory == null)
            {
                SqlParameter imageParameter = new SqlParameter("@Medicine", SqlDbType.Binary);
                imageParameter.Value = DBNull.Value;
                cmd.Parameters.Add(imageParameter);
            }
            else
            {
                SqlParameter param = new SqlParameter("@Medicine", SqlDbType.Binary, strMedicineCaseHistory.Length);
                param.Value = strMedicineCaseHistory;
                cmd.Parameters.Add(param);
            }

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool UpdateMedicineTotalAmountToPayment(int nPaymentId, int nTotal)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET TotalAmount=@TotalAmount  WHERE  Id=@Id";
            cmd.Connection = m_conn;

            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            cmd.Parameters.AddWithValue("@TotalAmount", nTotal);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }

        }

        public bool AddBillPrintData(BillPrintData oBillPrint)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "INSERT INTO BillPrintData(RegNo,BillNo,Name,PaymentId,PaidAmount,BalanceAmount,PaidDate,PaidStatus)VALUES(@RegNo,@BillNo,@Name,@PaymentId,@PaidAmount,@BalanceAmount,@PaidDate,@PaidStatus)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", oBillPrint.RegNo);
            cmd.Parameters.AddWithValue("@BillNo", oBillPrint.BillNo);
            cmd.Parameters.AddWithValue("@Name", oBillPrint.Name);
            cmd.Parameters.AddWithValue("@PaymentId", oBillPrint.PaymentId);
            cmd.Parameters.AddWithValue("@PaidAmount", oBillPrint.PaidAmount);
            cmd.Parameters.AddWithValue("@BalanceAmount", oBillPrint.BalanceAmount);
            cmd.Parameters.AddWithValue("@PaidDate", oBillPrint.PaidDate);
            cmd.Parameters.AddWithValue("@PaidStatus", oBillPrint.PaidStatus);
            
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                 return false;
            }
        }


        public DataTable GetBillPrintDataFromRegNo(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from BillPrintData where RegNo=@RegNo order by PaidDate";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public bool DeleteBillPrintData(int nRegNo,string strBillNo)
        {
            string strCategory = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();

            cmd.CommandText = "DELETE from BillPrintData where RegNo=@RegNo and BillNo=@BillNo";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@BillNo", strBillNo);

            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();         
                return true;

            }
            catch (Exception e)
            {       
                CloseMySqlConnection();
                return false;
            }
        }


        public bool AddPrescriptionPrintData(PrescriptionPrintData oPresPrint)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "INSERT INTO PrescriptionPrintData(RegNo,Name,PaymentId,ConsultDate,MainComplaint)VALUES(@RegNo,@Name,@PaymentId,@ConsultDate,@MainComplaint)";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", oPresPrint.RegNo);
            cmd.Parameters.AddWithValue("@Name", oPresPrint.Name);
            cmd.Parameters.AddWithValue("@PaymentId", oPresPrint.PaymentId);
            cmd.Parameters.AddWithValue("@ConsultDate", oPresPrint.ConsultDate);
            cmd.Parameters.AddWithValue("@MainComplaint", oPresPrint.MainComplaint);
            
            try
            {
                cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                CloseMySqlConnection();
                return false;
            }
        }


        public DataTable GetPrescriptionPrintDataFromRegNo(int nRegNo)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "Select * from Payment where RegNo=@RegNo and PrescriptionIssued=@PrescriptionIssued";
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@PrescriptionIssued", "false");
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable myDataSet = new DataTable();
            Adpdata.Fill(myDataSet);
            CloseMySqlConnection();
            return myDataSet;
        }

        public bool DeletePrescriptionPrintData(int nRegNo, int nPaymentId)
        {
            string strCategory = string.Empty;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "DELETE from PrescriptionPrintData where RegNo=@RegNo and PaymentId=@PaymentId";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@PaymentId", nPaymentId);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                CloseMySqlConnection();
                return false;
            }

        }


        public bool UpdatePrescriptionIssuedStatusToPayment(int nRegNo,int nPaymentId,string strStatus)
        {
            DateTime dtTodayDate = DateTime.Today.Date;
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "UPDATE Payment SET PrescriptionIssued=@PrescriptionIssued  WHERE RegNo=@RegNo and Id=@Id";
            cmd.Connection = m_conn;
            cmd.Parameters.AddWithValue("@Id", nPaymentId);
            cmd.Parameters.AddWithValue("@RegNo", nRegNo);
            cmd.Parameters.AddWithValue("@PrescriptionIssued", strStatus);
            try
            {
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    //MessageBox.Show("Invalid Register Number.Please verify the Register number ");
                    CloseMySqlConnection();
                    return false;
                }
                CloseMySqlConnection();
                return true;

            }
            catch (Exception e)
            {
                System.Windows.MessageBox.Show("Update failed on entries " + e.Message, GlobalVariables.MsgCaption, MessageBoxButton.OK, MessageBoxImage.Error);
                CloseMySqlConnection();
                return false;
            }
        }

        public string GetMainComplaint(int nCaseId)
        {
            OpenMySqlConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = m_conn;
            cmd.CommandText = "select MainComment from CaseHistory where CaseId=@CaseId";
            cmd.Parameters.AddWithValue("@CaseId", nCaseId);
            SqlDataAdapter Adpdata = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adpdata.Fill(dt);
            CloseMySqlConnection();
            string strMainComplaint = "";
            if (dt.Rows.Count > 0)
            {
                strMainComplaint = dt.Rows[0]["MainComment"].ToString();
            }
           
            return strMainComplaint;
        }

    }
}
