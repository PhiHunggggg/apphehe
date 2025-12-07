using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace apphehe.DAL
{
    internal class LoaiPhongDAL:DataProvider
    {
        private static LoaiPhongDAL instance;
        public new static LoaiPhongDAL Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LoaiPhongDAL();
                }
                return instance;
            }
            private set => instance = value;
        }
        private LoaiPhongDAL() { }

        public DataTable GetAllLoaiPhong()
        {
            return CallProcQuery("sp_GetAllLoaiPhong");
        }
    }
}
