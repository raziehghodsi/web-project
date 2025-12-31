using System;

namespace DAL
{
    internal class SqlCeCommand
    {
        private string v;
        private object con;

        public SqlCeCommand(string v, object con)
        {
            this.v = v;
            this.con = con;
        }

        internal SqlCeDataReader ExecuteReader()
        {
            throw new NotImplementedException();
        }
    }
}