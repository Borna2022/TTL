using System;
using System.Data;
using System.Data.SqlClient;

namespace PCSTTL.DataLayer
{
	/// <summary>
	/// This class holds the necessary information for a heat in order that 
	/// TiTeLo calculate the temperature for It.
	/// It also contains the outputs to be saved in database
	/// </summary>
	public class CHeat
	{
		#region Fields
		private static string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;
		public long lDailyLineNo;
		public long lMetLine;
		public DateTime tmLastTempTime;
		public int nLastTemp;
		public int nSteelGrade;
		public int nSteelGroupNo;
		public int nLastTempStage;
		public CHeatPU objHeatEAF;
		public CHeatPU objHeatLF;
		public CHeatPU objHeatCCM;
		public CHeatPU objHeatSMU;
		public CHeatPU objHeatAR;
		public DataTable objHeatElement;
		public int nHeatStage;
		public int nLFArcTime;
		public float fTxClockTemp; // forward algorthm calculated temperature value
		public float fBackTemp;
		public int nLFEndTx;
		public int nLadleEmptyTime;
		public int nLadelPreHeatingTime;
		public bool bNewLadle;
		public int nLadleSkull;
		public int nLadleWait;
		public int nLadleRefractory;
		#endregion

		#region Properties
		#endregion

		#region Constructor
		public CHeat(CCommLayer pobjCommLayer)
		{
			mstrVersion = "CHeat Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			objHeatEAF = new CHeatPU( mpCommLayer );
			objHeatLF = new CHeatPU( mpCommLayer );
			objHeatCCM = new CHeatPU( mpCommLayer );
			objHeatSMU = new CHeatPU( mpCommLayer );
			objHeatAR = new CHeatPU( mpCommLayer );
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CHeat) ver " + mstrVersion );
		}
		#endregion

		#region Methods

		public bool IsFlyTundish( long lDailyLineNo )
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) IsFlyTundish(long) Function Called" );
			
			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );
			SqlCommand objScmd = new SqlCommand( "",objScnn );
			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtIsFlyTundish";

			objScmd.Parameters.Add("@DailyLineNo", SqlDbType.BigInt);
			objScmd.Parameters["@DailyLineNo"].Direction = ParameterDirection.Input;
			objScmd.Parameters["@DailyLineNo"].Value = lDailyLineNo;

			objScmd.Parameters.Add("@IsFly", SqlDbType.TinyInt);
			objScmd.Parameters["@IsFly"].Direction = ParameterDirection.Output;

			try
			{
				objScnn.Open();
				objScmd.ExecuteNonQuery();

				if( (byte)objScmd.Parameters["@IsFly"].Value == 1 )
					return true;
				else
					return false;
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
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
