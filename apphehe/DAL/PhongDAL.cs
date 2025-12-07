using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using apphehe.Entity;
using DevExpress.ClipboardSource.SpreadsheetML;
using static DevExpress.XtraEditors.Mask.MaskSettings;

namespace apphehe.DAL
{
    internal class PhongDAL:DataProvider
    {
        private static PhongDAL instance;
        public new static PhongDAL Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PhongDAL();
                }
                return instance;
            }
            private set => instance = value;
        }
        private PhongDAL() { }

        public DataTable GetPhongTrong(DateTime NgayDen, DateTime NgayDi,String MaLoaiPhong)
        {
            SqlParameter[] pr =
           {
                new SqlParameter("@NgayDen", NgayDen),
                new SqlParameter("@NgayTra", NgayDi),
                new SqlParameter("@MaLoaiPhong", MaLoaiPhong)
             };

            DataTable dt = DataProvider.Instance.CallProcQuery("sp_CheckPhongTrong", pr);

            if (dt.Rows.Count == 0)
                return null; // Sai tài khoản hoặc mật khẩu

            return dt;
        }
        public DataTable ThongKePhongTrong()
        {
            DataTable dt = DataProvider.Instance.CallProcQuery("sp_ThongKePhong");
            if (dt.Rows.Count == 0)
                return null;
            return dt;
        }
    }
}
