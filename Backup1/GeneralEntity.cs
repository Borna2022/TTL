using System;
using System.Data;
using System.Data.SqlClient;

namespace PCSTTL.DataLayer
{
	/// <summary>
	/// Summary description for GeneralEntity.
	/// </summary>
	public class CGeneralEntity
	{
		#region Fields
		private static string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;
		#endregion

		#region Constructor
		public CGeneralEntity(CCommLayer pobjCommLayer)
		{
			mstrVersion = "CGeneralEntity Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CGeneralEntity) ver" + mstrVersion );

		}
		#endregion

		#region Methods
		/// <summary>
		/// It sets model running mode bit in database.
		/// </summary>
		/// <param name="Flag"></param>
		public bool SetModelRunningMode(bool bFlag)
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CGeneralEntity) SetModelRunningMode Function Called" );

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );
			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_SetModelRunFlag";

			objScmd.Parameters.Add( "@ModelId",SqlDbType.TinyInt );
			objScmd.Parameters["@ModelId"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@RunFlag",SqlDbType.Bit );
			objScmd.Parameters["@RunFlag"].Direction = ParameterDirection.Input;
			
			try
			{
				objScnn.Open();
				objScmd.Parameters["@ModelId"].Value = CConst.ModelId.ModelId;
				if( bFlag )
					objScmd.Parameters["@RunFlag"].Value = 1;
				else
					objScmd.Parameters["@RunFlag"].Value = 0;

				objScmd.ExecuteNonQuery();
				return true;
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
				return false;
			}
			finally
			{
				objScnn.Close();
			}
		}
		/// <summary>
		/// It sets model processing mode bit in database.
		/// </summary>
		/// <param name="Flag"></param>
		public bool SetModelProcessingMode(bool bFlag)
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CGeneralEntity) SetModelProcessingMode Function Called" );

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );
			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_SetModelProcessFlag";

			objScmd.Parameters.Add( "@ModelId",SqlDbType.TinyInt );
			objScmd.Parameters["@ModelId"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@ProcessFlag",SqlDbType.Bit );
			objScmd.Parameters["@ProcessFlag"].Direction = ParameterDirection.Input;
			
			try
			{
				objScnn.Open();
				objScmd.Parameters["@ModelId"].Value = CConst.ModelId.ModelId;
				if( bFlag )
					objScmd.Parameters["@ProcessFlag"].Value = 1;
				else
					objScmd.Parameters["@ProcessFlag"].Value = 0;

				objScmd.ExecuteNonQuery();
				return true;
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
				return false;
			}
			finally
			{
				objScnn.Close();
			}
		}
		#endregion
	}
}
