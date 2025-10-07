using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public static class DataReaderExtensions
    {
       // private static ILog //logger = LogManager.Get//logger(typeof(DataReaderExtensions));

        public static string GetString(this IDataReader reader, string columnName)
        {

            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return string.Empty;
                }

                object o = reader[index];
                if (o != null)
                    return o.ToString();

                try
                {
                    return (string)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to String. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return string.Empty;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return string.Empty;
            }

        }


        public static string GetNullableString(this IDataReader reader, string columnName)
        {
            try
            {

                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }
                object o = reader[index];
                try
                {
                    return (string)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to String. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }

        public static Guid? GetNullableGuid(this IDataReader reader, string columnName)
        {
            try
            {

                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }
                object o = reader[index];
                try
                {
                    return (Guid)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Guid. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }

        public static Guid GetGuid(this IDataReader reader, string columnName)
        {
            try
            {

                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    throw new Exception(String.Format("'{0}' field is null! Please use nullable method!", columnName));
                }
                object o = reader[index];
                try
                {
                    return (Guid)o;
                }
                catch (InvalidCastException cex)
                {
                    String msg = String.Format("'{0}' field couldn't be cast to Guid. TypeOfObject:{1}", columnName, o.GetType());
                    //logger.Error(msg, cex);
                    throw new Exception(msg, cex);
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                String msg = String.Format("'{0}' field couldn't be found in resultset", columnName);
                //logger.Error(msg, inex);
                throw new Exception(msg, inex);
            }
        }
        public static Nullable<Int32> GetNullableInt32(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }

                object o = reader[index];
                try
                {
                    return (Int32)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int32. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }

        public static Nullable<Int16> GetNullableInt16(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }

                object o = reader[index];
                try
                {
                    return (Int16)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int16. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }

        public static Nullable<byte> GetNullableByte(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }
                object o = reader[index];
                try
                {
                    return (byte)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Byte. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }



        public static byte GetByte(this IDataReader reader, string columnName, byte defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }

                object o = reader[index];
                try
                {
                    return (byte)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Byte. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }
        }

        public static byte GetByte(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (byte)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Byte. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }
        }

        public static Int16 GetInt16(this IDataReader reader, string columnName, Int16 defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }
                object o = reader[index];
                try
                {
                    return (Int16)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int16. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }
        }

        public static Int16 GetInt16(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (Int16)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int16. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }

        }

        public static Int32 GetInt32(this IDataReader reader, string columnName, Int32 defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }

                object o = reader[index];
                try
                {
                    return (Int32)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int32. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }
        }
        public static Int32 GetInt32(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (Int32)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int32. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }

        }

        public static Int32 GetInt32ForEmptyColumn(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (Int32)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int32. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                return 0;
            }
        }

        public static string GetStringForEmptyColumn(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (String)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to String. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                return null;
            }
        }

        public static Int64 GetInt64(this IDataReader reader, string columnName, Int64 defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }
                object o = reader[index];
                try
                {
                    return (Int64)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int64. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }
        }
        public static Int64 GetInt64(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (Int64)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Int64. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }

            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }

        }
        public static float GetFloat(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (float)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Float. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }
        }

        public static float GetFloat(this IDataReader reader, string columnName, float defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }
                object o = reader[index];
                try
                {
                    return (float)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Float. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }
        }

        public static Double GetDouble(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);

                object o = reader[index];
                try
                {
                    return Convert.ToDouble(o);
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Double. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }

        }

        public static Guid GetGUID(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return Guid.Empty;
                }
                object o = reader[index];
                try
                {
                    return (Guid)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to GUID. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return Guid.Empty;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return Guid.Empty;
            }
        }

        public static double GetDouble(this IDataReader reader, string columnName, double defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }

                object o = reader[index];
                try
                {
                    return Convert.ToDouble(o);
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Double. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }
        }

        public static decimal GetDecimal(this IDataReader reader, string columnName, decimal defaultValue)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return defaultValue;
                }

                object o = reader[index];
                try
                {
                    return Convert.ToDecimal(o);
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Decimal. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return defaultValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return defaultValue;
            }

        }

        public static decimal? GetNullableDecimal(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }

                object o = reader[index];
                try
                {
                    return Convert.ToDecimal(o);
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Decimal. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }

        public static Decimal GetDecimal(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                object o = reader[index];
                try
                {
                    return (Decimal)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Decimal. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }

        }

        public static DateTime? GetNullableDateTime(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }

                object o = reader[index];
                try
                {
                    return (DateTime)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to DateTime. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }
        public static DateTime? GetNullableDateTime(this IDataReader reader, int index)
        {
            try
            {
                if (reader.IsDBNull(index))
                {
                    return null;
                }
                object o = reader[index];
                try
                {
                    return (DateTime)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("Field couldn't be cast to DateTime. FieldIndex:{0} TypeOfObject:{1}", index, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("field couldn't be found in resultset. FieldIndex: {0}", index), inex);
                return null;
            }
        }

        public static DateTime GetDateTime(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return DateTime.MinValue;
                }

                object o = reader[index];
                try
                {
                    return (DateTime)o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to DateTime. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return DateTime.MinValue;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return DateTime.MinValue;
            }
        }

        public static byte[] GetBytes(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return null;
                }
                object o = reader[index];
                try
                {
                    return (byte[])o;
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to byte[]. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    return null;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                return null;
            }
        }

        public static bool GetBoolean(this IDataReader reader, string columnName)
        {
            try
            {
                int index = reader.GetOrdinal(columnName);
                if (reader.IsDBNull(index))
                {
                    return false;
                }
                object o = reader[index];
                try
                {
                    return Convert.ToBoolean(o);
                }
                catch (InvalidCastException cex)
                {
                    //logger.Error(String.Format("'{0}' field couldn't be cast to Boolean. TypeOfObject:{1}", columnName, o.GetType()), cex);
                    throw;
                }
            }
            catch (IndexOutOfRangeException inex)
            {
                //logger.Error(String.Format("'{0}' field couldn't be found in resultset", columnName), inex);
                throw;
            }
        }


    }
}
