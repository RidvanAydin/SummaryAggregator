using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IcmalHazirlama
{
    public abstract class EntityBaseDataAccess<T> : BaseDataAccess
    {
        public delegate void onEntityCreated(Int32 entityId);
        public event onEntityCreated OnEntityCreated;

        protected EntityBaseDataAccess()
        {
        }

        protected EntityBaseDataAccess(String database) : base(database)
        {
        }

        /// <summary>
        /// loads the entity given by the paramaters using stored procedure supplied
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        protected T GetEntity(string spName, params object[] parameters)
        {
            using (IDataReader dataReader = GetReader(spName, parameters))
            {
                if (dataReader.Read())
                {
                    return GetItemFromReader(dataReader);
                }
            }

            return default;
        }

        /// <summary>
        /// loads the entity given by the paramaters using stored procedure supplied
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        protected async Task<T> GetEntityAsync(string spName, params object[] parameters)
        {
            using (IDataReader dataReader = await GetReaderAsync(spName, parameters))
            {
                if (dataReader.Read())
                {
                    return GetItemFromReader(dataReader);
                }
            }

            return default;
        }

        /// <summary>
        /// Bir sp birden fazla resultset dönüyorsa ve current resultset bir list ise reader.NextResult() dönen 
        /// current list'i handle edebilmek amacıyla yazıldı. (Bülent)
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        public List<T> GetEntityListByDataReader(IDataReader reader)
        {
            var itemList = new List<T>();

            while (reader.Read())
            {
                T item = GetItemFromReader(reader);

                if (item != null)
                {
                    itemList.Add(item);
                }
            }

            return itemList;
        }

        /// <summary>
        /// Bir sp birden fazla resultset dönüyorsa ve current resultset bir scalar value ise reader.NextResult() dönen 
        /// değeri handle edebilmek amacıyla yazıldı. Dönüş tipi generic olarak set edilmeli (Bulent)
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>

        public K GetScalarByDataReader<K>(IDataReader reader)
        {
            if (reader.Read())
            {
                var item = reader[0];

                if (item is K)
                {
                    return (K)item;
                }
            }

            return default;
        }

        /// <summary>
        /// loads the entity using the sqlstatment supplied
        /// </summary>
        /// <param name="entitySelectorSql"></param>
        /// <returns></returns>
        protected T GetEntitybySqlStatement(string entitySelectorSql)
        {
            using (IDataReader dataReader = GetSqlReader(entitySelectorSql))
            {
                if (dataReader.Read())
                {
                    return GetItemFromReader(dataReader);

                }
            }

            return default;
        }

        /// <summary>
        /// loads the list of entities using the sqlstatement supplied
        /// </summary>
        /// <param name="entityListSelectorSql"></param>
        /// <returns></returns>
        protected List<T> GetEntityListbySqlStatement(string entityListSelectorSql)
        {
            List<T> itemList = new List<T>();

            using (IDataReader dataReader = GetSqlReader(entityListSelectorSql))
            {
                while (dataReader.Read())
                {
                    T item = GetItemFromReader(dataReader);

                    if (item != null)
                    {
                        itemList.Add(item);
                    }
                }
            }
            return itemList;
        }

        /// <summary>
        /// loads a list of entities by using the given stored procedure and provided parameters
        /// </summary>
        /// <param name="entityListSelectorSql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        protected List<T> GetEntityList(string entityListSelectorspName, params object[] parameters)
        {
            List<T> itemList = new List<T>();

            using (IDataReader dataReader = GetReader(entityListSelectorspName, parameters))
            {
                while (dataReader.Read())
                {
                    T item = GetItemFromReader(dataReader);

                    if (item != null)
                    {
                        itemList.Add(item);
                    }
                }
            }

            return itemList;
        }

        /// <summary>
        /// loads a list of entities by using the given stored procedure and provided parameters
        /// </summary>
        /// <param name="entityListSelectorSql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
    
        /// <summary>
        /// loads a list of entities by using the given stored procedure and provided parameters
        /// </summary>
        /// <param name="entityListSelectorSql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
       

        public List<T> GetItems(IDataReader dataReader)
        {
            List<T> itemList = new List<T>();

            while (dataReader.Read())
            {

                T item = GetItemFromReader(dataReader);

                if (item != null)
                {
                    itemList.Add(item);
                }
            }

            return itemList;
        }

        public T GetItem(IDataReader dataReader)
        {
            if (dataReader.Read())
            {
                return GetItemFromReader(dataReader);

            }

            return default(T);
        }

        protected async Task<int> InsertEntityAsync(string entityInserterspName, params object[] parameters)
        {
            object entityId = await base.ExecuteScalarAsync(entityInserterspName, parameters);

            if (entityId != null && entityId != DBNull.Value)
            {
                var entityIdInt32 = Convert.ToInt32(entityId);

                OnEntityCreated?.Invoke(entityIdInt32);

                return entityIdInt32;
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// inserts the entity using the given paramaters and stored procedures
        /// </summary>
        /// <param name="entityInserterSql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        protected int InsertEntity(string entityInserterspName, params object[] parameters)
        {
            object entityId = base.ExecuteScalar(entityInserterspName, parameters);

            if (entityId != null && entityId != DBNull.Value)
            {
                var entityIdInt32 = Convert.ToInt32(entityId);

                OnEntityCreated?.Invoke(entityIdInt32);

                return entityIdInt32;
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// inserts the entity using the given sqlstatement
        /// </summary>
        /// <param name="entityInserterSql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        protected Int32 InsertEntity(string entityInserterSql)
        {
            object entityId = base.ExecuteScalarFromSql(entityInserterSql);

            if (entityId != null && entityId != DBNull.Value)
            {
                var entityIdInt32 = Convert.ToInt32(entityId);

                OnEntityCreated?.Invoke(entityIdInt32);

                return entityIdInt32;
            }
            else
            {
                return -1;
            }
        }

        protected abstract T GetItemFromReader(IDataReader dataReader);
       

    }

    public class BaseDataAccess
    {
        private readonly String dataBaseConfigName = null;
      //  private readonly ILog logger;

        protected BaseDataAccess(String dataBase)
        {
            this.dataBaseConfigName = dataBase;
         //   this.logger = LogManager.GetLogger("CommonLibrary");

        }
        protected BaseDataAccess()
        {
          //  this.logger = LogManager.GetLogger("CommonLibrary");
        }

        protected Database GetDB()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            return factory.Create(dataBaseConfigName);
        }

        protected DbCommand CreateCommand(Database db, String spName, params object[] parameters)
        {
            if (parameters == null)
                return db.GetStoredProcCommand(spName);
            else
                return db.GetStoredProcCommand(spName, parameters);

        }

        public IDataReader GetReader(string sql)
        {
            Database db = this.GetDB();
            DbCommand dbCommand = db.GetSqlStringCommand(sql);
            return db.ExecuteReader(dbCommand);
        }

        public IDataReader GetReader(string sql, params object[] parameters)
        {
            Database db = this.GetDB();
            DbCommand dbCommand = this.CreateCommand(db, sql, parameters);
            dbCommand.CommandTimeout = 1800;

            foreach (SqlParameter parameter in dbCommand.Parameters)
            {
                if (parameter.SqlDbType != SqlDbType.Structured)
                {
                    continue;
                }
                string name = parameter.TypeName;
                int index = name.IndexOf(".");
                if (index == -1)
                {
                    continue;
                }
                name = name.Substring(index + 1);
                if (name.Contains("."))
                {
                    parameter.TypeName = name;
                }
            }

            return db.ExecuteReader(dbCommand);
        }

        public IDataReader GetSqlReader(string sqlString)
        {
            Database db = this.GetDB();
            DbCommand dbCommand = db.GetSqlStringCommand(sqlString);

            return db.ExecuteReader(dbCommand);
        }

        public Task<IDataReader> GetReaderAsync(string sql)
        {
            var tcs = new TaskCompletionSource<IDataReader>();
            Database db = this.GetDB();
            DbCommand dbCommand = db.GetSqlStringCommand(sql);

            db.BeginExecuteReader(dbCommand, (asyncResult) =>
            {
                try
                {
                    tcs.TrySetResult(db.EndExecuteReader(asyncResult));
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }, null);

            return tcs.Task;
        }

        public Task<IDataReader> GetReaderAsync(string sql, params object[] parameters)
        {
            var tcs = new TaskCompletionSource<IDataReader>();
            Database db = this.GetDB();
            DbCommand dbCommand = this.CreateCommand(db, sql, parameters);

            dbCommand.CommandTimeout = 500;

            foreach (SqlParameter parameter in dbCommand.Parameters)
            {
                if (parameter.SqlDbType != SqlDbType.Structured)
                {
                    continue;
                }

                string name = parameter.TypeName;
                int index = name.IndexOf(".");

                if (index == -1)
                {
                    continue;
                }

                name = name.Substring(index + 1);

                if (name.Contains("."))
                {
                    parameter.TypeName = name;
                }
            }

            db.BeginExecuteReader(dbCommand, (asyncResult) => {
                try
                {
                    tcs.SetResult(db.EndExecuteReader(asyncResult));
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }, null);

            return tcs.Task;
        }

        public Task<IDataReader> GetSqlReaderAsync(string sqlString)
        {
            var tcs = new TaskCompletionSource<IDataReader>();
            Database db = this.GetDB();
            DbCommand dbCommand = db.GetSqlStringCommand(sqlString);

            db.BeginExecuteReader(dbCommand, (asyncResult) => {
                try
                {
                    tcs.TrySetResult(db.EndExecuteReader(asyncResult));
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }, null);

            return tcs.Task;
        }

        /// <summary>
        /// returns a DataTable by executing given store procedure with parameters
        /// </summary>
        /// <param name="spName">stored procedure name to be executed</param>
        /// <param name="parameters">parameters to be passed to DB</param>
        /// <returns></returns>
        protected DataTable LoadTable(String spName, params object[] parameters)
        {
            if (parameters == null)
            {
                return LoadTable(spName);
            }

            // Executes the given stores procedures which does not have any params

            using (IDataReader dataReader = GetReader(spName, parameters))
            {
                var tempTable = new DataTable();

                tempTable.Load(dataReader, System.Data.LoadOption.OverwriteChanges);

                return tempTable;
            }
        }

        protected DataTable LoadTable(String spName)
        {
            // Executes the given stores procedures which does not have any params
            var tempTable = new DataTable();

            using (IDataReader dataReader = GetReader(spName))
            {
                tempTable.Load(dataReader, System.Data.LoadOption.OverwriteChanges);
            }

            return tempTable;
        }

        protected DataTable LoadTableWithSql(String sqlString)
        {
            // Executes the given stores procedures which does not have any params
            var tempTable = new DataTable();

            using (IDataReader dataReader = GetSqlReader(sqlString))
            {
                tempTable.Load(dataReader, System.Data.LoadOption.OverwriteChanges);
            }

            return tempTable;
        }

        protected int ExecuteNonQuery(String spName, params object[] parameters)
        {
            Database myDB = GetDB();
            DbCommand dbCommand = CreateCommand(myDB, spName, parameters);
            dbCommand.CommandTimeout = 500;
            return myDB.ExecuteNonQuery(dbCommand);
        }

        protected int ExecuteNonQuery(String spName, TimeSpan timeout, params object[] parameters)
        {
            Database myDB = GetDB();
            DbCommand dbCommand = CreateCommand(myDB, spName, parameters);
            dbCommand.CommandTimeout = (int)timeout.TotalSeconds;
            return myDB.ExecuteNonQuery(dbCommand);
        }

        protected string ExecuteQuery(String spName, params object[] parameters)
        {
            object k = ExecuteScalar(spName, parameters);

            return k?.ToString();
        }

        protected Task<int> ExecuteNonQueryAsync(string spName, params object[] parameters)
        {
            var tcs = new TaskCompletionSource<int>();
            var myDB = GetDB();
            var dbCommand = CreateCommand(myDB, spName, parameters);

            dbCommand.CommandTimeout = 500;

            myDB.BeginExecuteNonQuery(dbCommand, (_asyncResult) =>
            {
                try
                {
                    tcs.TrySetResult(myDB.EndExecuteNonQuery(_asyncResult));
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }, null);

            return tcs.Task;
        }

        protected object ExecuteScalar(String spName, params object[] parameters)
        {
            Database myDB = GetDB();

            return myDB.ExecuteScalar(spName, parameters);
        }

        protected Task<object> ExecuteScalarAsync(string spName, params object[] parameters)
        {
            var tcs = new TaskCompletionSource<object>();
            var myDB = GetDB();

            myDB.BeginExecuteScalar(spName, (_asyncResult) =>
            {
                try
                {
                    tcs.TrySetResult(myDB.EndExecuteScalar(_asyncResult));
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }, null, parameters);

            return tcs.Task;
        }

        protected object ExecuteScalarFromSql(String sqlString)
        {
            Database myDB = GetDB();
            DbCommand dbCommand = myDB.GetSqlStringCommand(sqlString);

            return myDB.ExecuteScalar(dbCommand);
        }

        protected DataSet LoadDataSet(String spName, params object[] parameters)
        {
            // Executes the given stores procedures which does not have any params
            Database myDB = GetDB();
            DbCommand dbCommand = CreateCommand(myDB, spName, parameters);
            DataSet temp = myDB.ExecuteDataSet(dbCommand);

            return temp;
        }

        protected bool BulkInsert(string tableName, DataTable dt)
        {
            SqlConnection connection = null;
            bool flag = true;
            try
            {
                Database myDB = GetDB();

                connection = myDB.CreateConnection() as SqlConnection;

                var bulkCopy = new SqlBulkCopy(
                    connection,
                    SqlBulkCopyOptions.TableLock |
                    SqlBulkCopyOptions.FireTriggers |
                    SqlBulkCopyOptions.UseInternalTransaction,
                    null)
                {

                    // set the destination table name
                    DestinationTableName = tableName
                };

                connection.Open();

                // write the data in the "dataTable"
                bulkCopy.WriteToServer(dt);

            }
            catch (Exception ex)
            {
               // logger.Error(ex);
                flag = false;
            }
            finally
            {
                connection.Close();
            }

            return flag;
        }

        protected bool BulkInsert(string tableName, DataTable dt, SqlConnection connection)
        {
            try
            {
                var bulkCopy = new SqlBulkCopy(
                      connection,
                      SqlBulkCopyOptions.FireTriggers,
                      null)
                {
                    // set the destination table name
                    DestinationTableName = tableName
                };

                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                // write the data in the "dataTable"
                bulkCopy.WriteToServer(dt);
            }
            catch (Exception ex)
            {
              //  logger.Error(ex);
                return false;
            }

            return true;
        }


        protected DataTable BulkInsertTemp(string tableName, DataTable dt, string tableCreteSql, string procedureName)
        {
            SqlConnection connection = null;
            try
            {
                Database myDb = GetDB();
                connection = myDb.CreateConnection() as SqlConnection;
                if (connection != null)
                {
                    var bulkCopy = new SqlBulkCopy(
                            connection,
                            SqlBulkCopyOptions.TableLock |
                            SqlBulkCopyOptions.FireTriggers |
                            SqlBulkCopyOptions.UseInternalTransaction,
                            null)
                    {
                        DestinationTableName = tableName
                    };

                    connection.Open();

                    var command = new SqlCommand(tableCreteSql, connection);

                    command.ExecuteNonQuery();

                    bulkCopy.WriteToServer(dt);

                    var dataTable = ExecuteDataTable(procedureName, connection,
                        new SqlParameter
                        {
                            ParameterName = "@tempTableName",
                            SqlDbType = SqlDbType.VarChar,
                            Value = tableName
                        });

                    return dataTable;
                }
            }
            catch (Exception ex)
            {
               // logger.Error(ex);
            }
            finally
            {
                connection?.Close();
            }
            return null;
        }

        public DataTable ExecuteDataTable(string procedureName, SqlConnection connection, params SqlParameter[] values)
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                var ds = new DataSet();
                var cmd = new SqlCommand(procedureName, connection)
                {
                    CommandTimeout = 500,
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddRange(values);

                var da = new SqlDataAdapter(cmd);

                da.Fill(ds);

                return ds.Tables[0];
            }
            catch (Exception ex)
            {
              //  logger.Error(ex);

                return null;
            }
        }

        public DbConnection GetConnection(string sp)
        {
            Database db = this.GetDB();
            DbCommand dbCommand = this.CreateCommand(db, sp);

            db.ExecuteNonQuery(dbCommand);

            return dbCommand.Connection;
        }
    }
}
