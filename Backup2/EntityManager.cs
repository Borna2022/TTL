using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace PCSTTL.DataLayer
{
	/// <summary>
	/// This class is responsible to retrieve data for business classes
	/// </summary>
	public class CEntityManager
	{
		struct TempAdj
		{
			float duration;
			float CID;
		};
		#region Fields
		private static string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;

		#endregion

		#region Constructor
		public CEntityManager(CCommLayer pobjCommLayer)
		{
			mstrVersion = "CEntityManager Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL) (CEntityManager) ver "+mstrVersion );

		}
		#endregion

 		#region Methods
		/// <summary>
		/// This function reads the heat information needed to fill the
		/// CHeat data and then it will return an array list by the size of the number
		/// of in-production heats
		/// </summary>
		/// <returns></returns>
		public ArrayList ReadInProdHeats(out bool bFlag)
		{
			bFlag = true;
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityManager) ReadInProdHeats Function Called" );

			SqlConnection objScnnHeat = new SqlConnection( CTiTeLoManager.strConnection );
			//SqlConnection objScnnSeq=new SqlConnection(CTiTeLoManager.strConnection);
			
			SqlCommand objScmdHeat = new SqlCommand( "",objScnnHeat );
			//SqlCommand objScmdSeq=new SqlCommand("",objScnnSeq);

			ArrayList objArrayList = new ArrayList();

			objScmdHeat.CommandType = CommandType.StoredProcedure;
			//objScmdSeq.CommandType=CommandType.StoredProcedure;


			objScmdHeat.CommandText = "usp_TtReadInProdHeat";
			//objScmdSeq.CommandText="usp_TtPreNxSeq";

//			objScmdSeq.Parameters.Add("@LFNo",SqlDbType.TinyInt);
//			objScmdSeq.Parameters["@LFNo"].Direction=ParameterDirection.Input;
//
//			objScmdSeq.Parameters.Add("@Seq",SqlDbType.TinyInt);
//			objScmdSeq.Parameters["@Seq"].Direction=ParameterDirection.Input;
			try
			{
				objScnnHeat.Open();
				//objScnnSeq.Open();
				SqlDataReader objSdrHeat = objScmdHeat.ExecuteReader();

				while( objSdrHeat.Read() )
				{
					CHeat objHeat = new CHeat( mpCommLayer );
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_DailyLineNo") ) )
						objHeat.lDailyLineNo = Convert.ToInt64( objSdrHeat["Fth_DailyLineNo"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_HeatMetallurgicalNo") ) )
						objHeat.lMetLine = Convert.ToInt64( objSdrHeat["Fth_HeatMetallurgicalNo"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftsc_SteelGroup") ) )
						objHeat.nSteelGroupNo = Convert.ToInt32( objSdrHeat["Ftsc_SteelGroup"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_SteelGrade") ) )
						objHeat.nSteelGrade = Convert.ToInt32( objSdrHeat["Fth_SteelGrade"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_LastTempMeasured") ) )
						objHeat.nLastTemp = Convert.ToInt32( objSdrHeat["Fth_LastTempMeasured"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_LastTempMeasTime") ) )
						objHeat.tmLastTempTime = Convert.ToDateTime( objSdrHeat["Fth_LastTempMeasTime"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_LastTempMeasStage") ) )
						objHeat.nLastTempStage = Convert.ToInt32( objSdrHeat["Fth_LastTempMeasStage"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_HeatStage") ) )
						objHeat.nHeatStage = Convert.ToInt32( objSdrHeat["Fth_HeatStage"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleEmptyTime") ) )
						objHeat.nLadleEmptyTime = Convert.ToInt32( objSdrHeat["LadleEmptyTime"] );
					else//880803 Added by A.F
						objHeat.nLadleEmptyTime = 0 ;

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("NewLadle") ) )
						objHeat.bNewLadle = Convert.ToBoolean( objSdrHeat["NewLadle"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleSkull") ) )
						objHeat.nLadleSkull = Convert.ToInt32( objSdrHeat["LadleSkull"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleWait") ) )
						objHeat.nLadleWait = Convert.ToInt32( objSdrHeat["LadleWait"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleRefractory") ) )
						objHeat.nLadleRefractory = Convert.ToInt32( objSdrHeat["LadleRefractory"] );


					//deriving from third class starts from here
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_EAFno") ) )
						objHeat.objHeatEAF.nPuNo = Convert.ToInt32( objSdrHeat["Fthe_EAFno"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_TapBeg") ) )
						objHeat.objHeatEAF.tmStartTime = Convert.ToDateTime( objSdrHeat["Fthe_TapBeg"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_TapEnd") ) )
						objHeat.objHeatEAF.tmEndTime = Convert.ToDateTime( objSdrHeat["Fthe_TapEnd"] );
				
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_EAFEndTemp_Actual") ) )
						objHeat.objHeatEAF.mnEndActualTemp = Convert.ToInt32( objSdrHeat["Fthe_EAFEndTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_EAFEndTemp") ) )
						objHeat.objHeatEAF.nEstimated_EndTemp = Convert.ToInt32( objSdrHeat["Fthe_EAFEndTemp"] );
				
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_StirringNo") ) )
						objHeat.objHeatAR.nPuNo = Convert.ToInt32( objSdrHeat["Ftha_StirringNo"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_Begin") ) )
						objHeat.objHeatAR.tmStartTime = Convert.ToDateTime( objSdrHeat["Ftha_Begin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_End") ) )
						objHeat.objHeatAR.tmEndTime = Convert.ToDateTime( objSdrHeat["Ftha_End"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_PrevAr") ) )
						objHeat.objHeatAR.nPrePuNo = (CConst.PUID)( objSdrHeat["Ftha_PrevAr"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_StartTranspAR") ) )
						objHeat.objHeatAR.tmTrStart=Convert.ToDateTime(objSdrHeat["Ftha_StartTranspAR"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_ARBegTemp_Actual") ) )
						objHeat.objHeatAR.nBegActualTemp=Convert.ToInt32(objSdrHeat["Ftha_ARBegTemp_Actual"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_AREndTemp_Actual") ) )
						objHeat.objHeatAR.nEndActualTemp=Convert.ToInt32(objSdrHeat["Ftha_AREndTemp_Actual"]);
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_ARBegTemp") ) )
						objHeat.objHeatAR.nEstimated_BegTemp=Convert.ToInt32(objSdrHeat["Ftha_ARBegTemp"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_AREndTemp") ) )
						objHeat.objHeatAR.nEstimated_EndTemp=Convert.ToInt32(objSdrHeat["Ftha_AREndTemp"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_CCMno") ) )
						objHeat.objHeatCCM.nPuNo = Convert.ToInt32( objSdrHeat["Fthc_CCMno"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_CastBegin") ) )
						objHeat.objHeatCCM.tmStartTime = Convert.ToDateTime( objSdrHeat["Fthc_CastBegin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_CastEnd") ) )
						objHeat.objHeatCCM.tmEndTime = Convert.ToDateTime( objSdrHeat["Fthc_CastEnd"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("TundishSeq") ) )
						objHeat.objHeatCCM.nRunSeq = Convert.ToInt32( objSdrHeat["TundishSeq"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_PrevCcm") ) )
						objHeat.objHeatCCM.nPrePuNo = (CConst.PUID)( objSdrHeat["Fthc_PrevCcm"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_StartTranspCcm") ) )
						objHeat.objHeatCCM.tmTrStart = Convert.ToDateTime( objSdrHeat["Fthc_StartTranspCcm"] );

//					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_StartTranspCcm") ) )
//						objHeat.objHeatCCM.tmTrStart = Convert.ToDateTime( objSdrHeat["Fthc_StartTranspCcm"] );



					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFNumber") ) )
						objHeat.objHeatLF.nPuNo = Convert.ToInt32( objSdrHeat["Fthl_LFNumber"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFBegin") ) )
						objHeat.objHeatLF.tmStartTime = Convert.ToDateTime( objSdrHeat["Fthl_LFBegin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFEnd") ) )
						objHeat.objHeatLF.tmEndTime = Convert.ToDateTime( objSdrHeat["Fthl_LFEnd"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_PrevLf") ) )
						objHeat.objHeatLF.nPrePuNo = (CConst.PUID)( objSdrHeat["Fthl_PrevLf"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_HeatLFSeq") ) )
						objHeat.objHeatLF.nRunSeq = Convert.ToInt32( objSdrHeat["Fthl_HeatLFSeq"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_StartTranspLf") ) ) 
						objHeat.objHeatLF.tmTrStart = Convert.ToDateTime( objSdrHeat["Fthl_StartTranspLf"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFBegTemp_Actual") ) ) 
						objHeat.objHeatLF.nBegActualTemp = Convert.ToInt32( objSdrHeat["Fthl_LFBegTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFEndTemp_Actual") ) ) 
						objHeat.objHeatLF.nEndActualTemp = Convert.ToInt32( objSdrHeat["Fthl_LFEndTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFEndTemp") ) )
						objHeat.objHeatLF.nEstimated_EndTemp = Convert.ToInt32( objSdrHeat["Fthl_LFEndTemp"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFBegTemp") ) )
						objHeat.objHeatLF.nEstimated_BegTemp = Convert.ToInt32( objSdrHeat["Fthl_LFBegTemp"] );

					//objScmdSeq.Parameters["@LFNo"].Value=objHeat.objHeatLF.nPuNo;

						
					//objScmdSeq.Parameters["@Seq"].Value=objHeat.objHeatLF.nRunSeq;
					//SqlDataReader objSdrSeq=objScmdSeq.ExecuteReader();
//					if(objSdrSeq.Read())
//					{
//						if(!objSdrSeq.IsDBNull(objSdrSeq.GetOrdinal("PreSeqTime")))
//						{
//							objHeat.objHeatLF.tmPreSeqEndTime=Convert.ToDateTime(objSdrSeq["PreSeqTime"]);
//							objHeat.objHeatLF.bPreSeqEndTimeIsNull=false;
//						}
//						else
//							objHeat.objHeatLF.bPreSeqEndTimeIsNull=true;
//						if(!objSdrSeq.IsDBNull(objSdrSeq.GetOrdinal("NxSeqTime")))
//						{
//							objHeat.objHeatLF.tmNxSeqBegTime=Convert.ToDateTime(objSdrSeq["NxSeqTime"]);
//							objHeat.objHeatLF.bNxSeqBegTimeIsNull=false;
//						}
//						else
//							objHeat.objHeatLF.bNxSeqBegTimeIsNull=true;
//
//						objSdrSeq.Close();
//					}
					

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUNO") ) )
						objHeat.objHeatSMU.nPuNo = Convert.ToInt32( objSdrHeat["Fths_SMUNO"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_Begin") ) )
						objHeat.objHeatSMU.tmStartTime = Convert.ToDateTime( objSdrHeat["Fths_Begin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_End") ) )
						objHeat.objHeatSMU.tmEndTime = Convert.ToDateTime( objSdrHeat["Fths_End"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_PrevSmu") ) )
						objHeat.objHeatSMU.nPrePuNo = (CConst.PUID)( objSdrHeat["Fths_PrevSmu"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_StartTranspSmu") ) )
						objHeat.objHeatSMU.tmTrStart = Convert.ToDateTime( objSdrHeat["Fths_StartTranspSmu"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUBegTemp_Actual") ) )
						objHeat.objHeatSMU.mnBegActualTemp = Convert.ToInt32( objSdrHeat["Fths_SMUBegTemp_Actual"] );

					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUEndTemp_Actual") ) )
						objHeat.objHeatSMU.mnEndActualTemp = Convert.ToInt32( objSdrHeat["Fths_SMUEndTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUBegTemp") ) )
						objHeat.objHeatSMU.nEstimated_BegTemp = Convert.ToInt32( objSdrHeat["Fths_SMUBegTemp"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUEndTemp") ) )
						objHeat.objHeatSMU.nEstimated_EndTemp = Convert.ToInt32( objSdrHeat["Fths_SMUEndTemp"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("PreheatingDur") ) )
						objHeat.nLadelPreHeatingTime = Convert.ToInt32( objSdrHeat["PreheatingDur"] );
					else//880803 added by A.F
						objHeat.nLadelPreHeatingTime = 0 ;
					
					objHeat.objHeatElement = ReadELementData( objHeat.nSteelGrade );
					objArrayList.Add( objHeat );
				}
				objSdrHeat.Close();
			}
			catch( Exception e )
			{
				bFlag = false;
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnnHeat.Close();
				//objScnnSeq.Close();
			}
			return objArrayList;
		}


		public ArrayList ReadSteelCodeStandard()
		{
			
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityManager) ReadInProdHeats Function Called" );
			CSteelCodeStandard objSteelCode = new CSteelCodeStandard();

			SqlConnection objScnnHeat = new SqlConnection( CTiTeLoManager.strConnection );
			//SqlConnection objScnnSeq=new SqlConnection(CTiTeLoManager.strConnection);
			
			SqlCommand objScmdHeat = new SqlCommand( "",objScnnHeat );
			//SqlCommand objScmdSeq=new SqlCommand("",objScnnSeq);

			ArrayList objArrayList = new ArrayList();

			objScmdHeat.CommandType = CommandType.StoredProcedure;
			//objScmdSeq.CommandType=CommandType.StoredProcedure;


			objScmdHeat.CommandText = "usp_TtReadAllSteelCodeStandard";
			//objScmdSeq.CommandText="usp_TtPreNxSeq";

			//			objScmdSeq.Parameters.Add("@LFNo",SqlDbType.TinyInt);
			//			objScmdSeq.Parameters["@LFNo"].Direction=ParameterDirection.Input;
			//
			//			objScmdSeq.Parameters.Add("@Seq",SqlDbType.TinyInt);
			//			objScmdSeq.Parameters["@Seq"].Direction=ParameterDirection.Input;
			try
			{
				objScnnHeat.Open();
				//objScnnSeq.Open();
				SqlDataReader objSdrHeat = objScmdHeat.ExecuteReader();

				while( objSdrHeat.Read() )
				{
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fts_SteelCode") ) )
						objSteelCode.nSteelCode = Convert.ToInt32( objSdrHeat["Fts_SteelCode"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fts_IsDH") ) )
						objSteelCode.nIsDH = Convert.ToInt32( objSdrHeat["Fts_IsDH"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fts_IsDS") ) )
						objSteelCode.nLIsDS = Convert.ToInt32( objSdrHeat["Fts_IsDS"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fts_IsRH") ) )
						objSteelCode.nLIsRH = Convert.ToInt32( objSdrHeat["Fts_IsRH"] );
					objArrayList.Add( objSteelCode );
				}
				objSdrHeat.Close();
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnnHeat.Close();
				//objScnnSeq.Close();
			}
			return objArrayList;
		}



		public CHeat ReadInProdHeats(long DailyLineNo,out bool bFlag)
		{
			bFlag = true;
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) ReadInProdHeats(long) Function Called" );

			SqlConnection objScnnHeat = new SqlConnection( CTiTeLoManager.strConnection );
			//SqlConnection objScnnSeq=new SqlConnection(CTiTeLoManager.strConnection);

			CHeat objHeat = new CHeat( mpCommLayer );

			SqlCommand objScmdHeat = new SqlCommand( "",objScnnHeat );
			//SqlCommand objScmdSeq=new SqlCommand("",objScnnSeq);

			objScmdHeat.CommandType = CommandType.StoredProcedure;
			//objScmdSeq.CommandType=CommandType.StoredProcedure;

			objScmdHeat.CommandText = "usp_TtReadInProdHeat";
			//objScmdSeq.CommandText="usp_TtPreNxSeq";

			objScmdHeat.Parameters.Add( "@DailyLineNo",SqlDbType.BigInt );
			objScmdHeat.Parameters["@DailyLineNo"].Direction = ParameterDirection.Input;
			objScmdHeat.Parameters["@DailyLineNo"].Value = DailyLineNo;

//			objScmdSeq.Parameters.Add("@LFNo",SqlDbType.TinyInt);
//			objScmdSeq.Parameters["@LFNo"].Direction=ParameterDirection.Input;

//			objScmdSeq.Parameters.Add("@Seq",SqlDbType.TinyInt);
//			objScmdSeq.Parameters["@Seq"].Direction=ParameterDirection.Input;


			try
			{
				objScnnHeat.Open();
				//objScnnSeq.Open();
				SqlDataReader objSdrHeat = objScmdHeat.ExecuteReader();

				if( objSdrHeat.Read() )
				{
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_DailyLineNo") ) )
						objHeat.lDailyLineNo = Convert.ToInt64( objSdrHeat["Fth_DailyLineNo"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_HeatMetallurgicalNo") ) )
						objHeat.lMetLine = Convert.ToInt64( objSdrHeat["Fth_HeatMetallurgicalNo"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftsc_SteelGroup") ) )
						objHeat.nSteelGroupNo = Convert.ToInt32( objSdrHeat["Ftsc_SteelGroup"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_SteelGrade") ) )
						objHeat.nSteelGrade = Convert.ToInt32( objSdrHeat["Fth_SteelGrade"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_LastTempMeasured") ) )
						objHeat.nLastTemp = Convert.ToInt32( objSdrHeat["Fth_LastTempMeasured"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_LastTempMeasTime") ) )
						objHeat.tmLastTempTime = Convert.ToDateTime( objSdrHeat["Fth_LastTempMeasTime"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_LastTempMeasStage") ) )
						objHeat.nLastTempStage = Convert.ToInt32( objSdrHeat["Fth_LastTempMeasStage"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fth_HeatStage") ) )
						objHeat.nHeatStage = Convert.ToInt32( objSdrHeat["Fth_HeatStage"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleEmptyTime") ) )
						objHeat.nLadleEmptyTime = Convert.ToInt32( objSdrHeat["LadleEmptyTime"] );
					else // A.F 880802 Added
						objHeat.nLadleEmptyTime = 0 ;

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("NewLadle") ) )
						objHeat.bNewLadle = Convert.ToBoolean( objSdrHeat["NewLadle"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleSkull") ) )
						objHeat.nLadleSkull = Convert.ToInt32( objSdrHeat["LadleSkull"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleWait") ) )
						objHeat.nLadleWait = Convert.ToInt32( objSdrHeat["LadleWait"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("LadleRefractory") ) )
						objHeat.nLadleRefractory = Convert.ToInt32( objSdrHeat["LadleRefractory"] );
					


					//deriving from third class starts from here
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_EAFno") ) )
						objHeat.objHeatEAF.nPuNo = Convert.ToInt32( objSdrHeat["Fthe_EAFno"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_TapBeg") ) )
						objHeat.objHeatEAF.tmStartTime = Convert.ToDateTime( objSdrHeat["Fthe_TapBeg"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_TapEnd") ) )
						objHeat.objHeatEAF.tmEndTime = Convert.ToDateTime( objSdrHeat["Fthe_TapEnd"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_EAFEndTemp_Actual") ) )
						objHeat.objHeatEAF.mnEndActualTemp = Convert.ToInt32( objSdrHeat["Fthe_EAFEndTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthe_EAFEndTemp") ) )
						objHeat.objHeatEAF.nEstimated_EndTemp = Convert.ToInt32( objSdrHeat["Fthe_EAFEndTemp"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_StirringNo") ) )
						objHeat.objHeatAR.nPuNo = Convert.ToInt32( objSdrHeat["Ftha_StirringNo"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_Begin") ) )
						objHeat.objHeatAR.tmStartTime = Convert.ToDateTime( objSdrHeat["Ftha_Begin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_End") ) )
						objHeat.objHeatAR.tmEndTime = Convert.ToDateTime( objSdrHeat["Ftha_End"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_PrevAr") ) )
						objHeat.objHeatAR.nPrePuNo = (CConst.PUID)( objSdrHeat["Ftha_PrevAr"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_StartTranspAR") ) )
						objHeat.objHeatAR.tmTrStart = Convert.ToDateTime( objSdrHeat["Ftha_StartTranspAR"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_ARBegTemp_Actual") ) )
						objHeat.objHeatAR.nBegActualTemp=Convert.ToInt32(objSdrHeat["Ftha_ARBegTemp_Actual"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_AREndTemp_Actual") ) )
						objHeat.objHeatAR.nEndActualTemp=Convert.ToInt32(objSdrHeat["Ftha_AREndTemp_Actual"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_ARBegTemp") ) )
						objHeat.objHeatAR.nEstimated_BegTemp=Convert.ToInt32(objSdrHeat["Ftha_ARBegTemp"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Ftha_AREndTemp") ) )
						objHeat.objHeatAR.nEstimated_EndTemp=Convert.ToInt32(objSdrHeat["Ftha_AREndTemp"]);

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_CCMno") ) )
						objHeat.objHeatCCM.nPuNo = Convert.ToInt32( objSdrHeat["Fthc_CCMno"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_CastBegin") ) )
						objHeat.objHeatCCM.tmStartTime = Convert.ToDateTime( objSdrHeat["Fthc_CastBegin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_CastEnd") ) )
						objHeat.objHeatCCM.tmEndTime = Convert.ToDateTime( objSdrHeat["Fthc_CastEnd"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("TundishSeq") ) )
						objHeat.objHeatCCM.nRunSeq = Convert.ToInt32( objSdrHeat["TundishSeq"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_PrevCcm") ) )
						objHeat.objHeatCCM.nPrePuNo = (CConst.PUID)( objSdrHeat["Fthc_PrevCcm"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthc_StartTranspCcm") ) )
						objHeat.objHeatCCM.tmTrStart = Convert.ToDateTime( objSdrHeat["Fthc_StartTranspCcm"] );
					
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFNumber") ) )
						objHeat.objHeatLF.nPuNo = Convert.ToInt32( objSdrHeat["Fthl_LFNumber"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFBegin") ) )
						objHeat.objHeatLF.tmStartTime = Convert.ToDateTime( objSdrHeat["Fthl_LFBegin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFEnd") ) )
						objHeat.objHeatLF.tmEndTime = Convert.ToDateTime( objSdrHeat["Fthl_LFEnd"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_HeatLFSeq") ) )
						objHeat.objHeatLF.nRunSeq = Convert.ToInt32( objSdrHeat["Fthl_HeatLFSeq"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_PrevLf") ) )
						objHeat.objHeatLF.nPrePuNo = (CConst.PUID)( objSdrHeat["Fthl_PrevLf"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_StartTranspLf") ) )
						objHeat.objHeatLF.tmTrStart = Convert.ToDateTime( objSdrHeat["Fthl_StartTranspLf"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFBegTemp_Actual") ) ) 
						objHeat.objHeatLF.nBegActualTemp = Convert.ToInt32( objSdrHeat["Fthl_LFBegTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFEndTemp_Actual") ) ) 
						objHeat.objHeatLF.nEndActualTemp = Convert.ToInt32( objSdrHeat["Fthl_LFEndTemp_Actual"] );
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFEndTemp") ) )
						objHeat.objHeatLF.nEstimated_EndTemp = Convert.ToInt32( objSdrHeat["Fthl_LFEndTemp"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fthl_LFBegTemp") ) )
						objHeat.objHeatLF.nEstimated_BegTemp = Convert.ToInt32( objSdrHeat["Fthl_LFBegTemp"] );

					//objScmdSeq.Parameters["@LFNo"].Value=objHeat.objHeatLF.nPuNo;

						
//					objScmdSeq.Parameters["@Seq"].Value=objHeat.objHeatLF.nRunSeq;
//					SqlDataReader objSdrSeq=objScmdSeq.ExecuteReader();
//					if(objSdrSeq.Read())
//					{
//						if(!objSdrSeq.IsDBNull(objSdrSeq.GetOrdinal("PreSeqTime")))
//						{
//							objHeat.objHeatLF.tmPreSeqEndTime=Convert.ToDateTime(objSdrSeq["PreSeqTime"]);
//							objHeat.objHeatLF.bPreSeqEndTimeIsNull=false;
//						}
//						else
//							objHeat.objHeatLF.bPreSeqEndTimeIsNull=true;
//						if(!objSdrSeq.IsDBNull(objSdrSeq.GetOrdinal("NxSeqTime")))
//						{
//							objHeat.objHeatLF.tmNxSeqBegTime=Convert.ToDateTime(objSdrSeq["NxSeqTime"]);
//							objHeat.objHeatLF.bNxSeqBegTimeIsNull=false;
//						}
//						else
//							objHeat.objHeatLF.bNxSeqBegTimeIsNull=true;
//
//						objSdrSeq.Close();
//					}
					

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUNO") ) )
						objHeat.objHeatSMU.nPuNo = Convert.ToInt32( objSdrHeat["Fths_SMUNO"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_Begin") ) )
						objHeat.objHeatSMU.tmStartTime = Convert.ToDateTime( objSdrHeat["Fths_Begin"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_End") ) )
						objHeat.objHeatSMU.tmEndTime = Convert.ToDateTime( objSdrHeat["Fths_End"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_PrevSmu") ) )
						objHeat.objHeatSMU.nPrePuNo = (CConst.PUID)( objSdrHeat["Fths_PrevSmu"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_StartTranspSmu") ) )
						objHeat.objHeatSMU.tmTrStart = Convert.ToDateTime( objSdrHeat["Fths_StartTranspSmu"] );
					
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("PreheatingDur") ) )
						objHeat.nLadelPreHeatingTime = Convert.ToInt32( objSdrHeat["PreheatingDur"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUBegTemp_Actual") ) )
						objHeat.objHeatSMU.mnBegActualTemp = Convert.ToInt32( objSdrHeat["Fths_SMUBegTemp_Actual"] );
					
					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUEndTemp_Actual") ) )
						objHeat.objHeatSMU.mnEndActualTemp = Convert.ToInt32( objSdrHeat["Fths_SMUEndTemp_Actual"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUBegTemp") ) )
						objHeat.objHeatSMU.nEstimated_BegTemp = Convert.ToInt32( objSdrHeat["Fths_SMUBegTemp"] );

					if( !objSdrHeat.IsDBNull( objSdrHeat.GetOrdinal("Fths_SMUEndTemp") ) )
						objHeat.objHeatSMU.nEstimated_EndTemp = Convert.ToInt32( objSdrHeat["Fths_SMUEndTemp"] );
					objHeat.objHeatElement = ReadELementData( objHeat.nSteelGrade );
				}
				objSdrHeat.Close();
			}
			catch( Exception e )
			{
				bFlag = false;
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnnHeat.Close();
				//objScnnSeq.Close();
			}
			return objHeat;
		}
		/// <summary>
		/// This function read all existed materials and their temp effect on
		/// heat temperature
		/// </summary>
		/// <returns></returns>
		public DataTable ReadMaterialsTempFactor()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) ReadMaterialsTempFactor Function Called" );

			DataTable objDt = new DataTable();
			
			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );

			SqlCommand objScmd = new SqlCommand( "",objScnn );
			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtReadMaterialsTempFactor";
			SqlDataAdapter objSda = new SqlDataAdapter( objScmd );
			
			try
			{
				objScnn.Open();
				objSda.Fill( objDt );
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return objDt;
		}
		/// <summary>
		/// This function read all existed heat elements and their effect
		/// on heat temperature
		/// </summary>
		/// <returns></returns>
		public DataTable ReadELementData(int SteelGrade)
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) ReadELementData Function Called" );

			DataTable objDt = new DataTable();

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );

			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtReadELementTemp";
			objScmd.Parameters.Add( "@SteelGrade",SqlDbType.SmallInt );
			objScmd.Parameters["@SteelGrade"].Direction = ParameterDirection.Input;
			objScmd.Parameters["@SteelGrade"].Value = SteelGrade;
			SqlDataAdapter objSda = new SqlDataAdapter( objScmd );
			
			try
			{
				objScnn.Open();
				objSda.Fill( objDt );
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return objDt;
		}
		/// <summary>
		/// This function read all existed heat feroaloys and their effect
		/// on heat temperature
		/// </summary>
		/// <returns></returns>
		public DataTable ReadMaterialsValue()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) ReadMaterialsValue Function Called" );

			DataTable objDt = new DataTable();

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );

			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtReadMaterialsValue";
			SqlDataAdapter objSda = new SqlDataAdapter(objScmd);
			
			try
			{
				objScnn.Open();
				objSda.Fill( objDt );
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return objDt;
		}

		
		public DataTable ReadStCodeTapAdditive()
		{

			DataTable objDt = new DataTable();

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );

			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtReadStCodeTapAdditive";
			SqlDataAdapter objSda = new SqlDataAdapter(objScmd);
			
			try
			{
				objScnn.Open();
				objSda.Fill( objDt );
			}
			catch( Exception e )
			{
					mpCommLayer.WriteLog( "Error in ReadStCodeTapAdditive: "+e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return objDt;
		}

		
		/// <summary>
		/// This funcion updates the LF and EAF leaving temperature
		/// for heats in PCS database
		/// </summary>
		/// <param name="pHeats"></param>
		/// <returns></returns>
		public bool UpdateTemperature(CHeat[] pHeats)
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) UpdateTemperature Function Called" );

			bool bFlag = true;
			
			SqlConnection objScnn=new SqlConnection(CTiTeLoManager.strConnection);

			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtUpdateTemperature";

			objScmd.Parameters.Add( "@DailyLineNo",SqlDbType.BigInt );
			objScmd.Parameters["@DailyLineNo"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@CurrentTargetTemp",SqlDbType.Int );
			objScmd.Parameters["@CurrentTargetTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@CurrentEstimatedTemp",SqlDbType.Int );
			objScmd.Parameters["@CurrentEstimatedTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@EAFEndTemp",SqlDbType.Int );
			objScmd.Parameters["@EAFEndTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@EAFEndTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@EAFEndTemp_Estimated"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@ARBegTemp",SqlDbType.Int );
			objScmd.Parameters["@ARBegTemp"].Direction = ParameterDirection.Input;
			
			objScmd.Parameters.Add( "@ARBegTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@ARBegTemp_Estimated"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@AREndTemp",SqlDbType.Int );
			objScmd.Parameters["@AREndTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@AREndTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@AREndTemp_Estimated"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@LFBegTemp",SqlDbType.Int );
			objScmd.Parameters["@LFBegTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@LFBegTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@LFBegTemp_Estimated"].Direction = ParameterDirection.Input;
			
			objScmd.Parameters.Add( "@LFEndTemp",SqlDbType.Int );
			objScmd.Parameters["@LFEndTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@LFEndTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@LFEndTemp_Estimated"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@SMUBegTemp",SqlDbType.Int );
			objScmd.Parameters["@SMUBegTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@SMUBegTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@SMUBegTemp_Estimated"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@SMUEndTemp",SqlDbType.Int );
			objScmd.Parameters["@SMUEndTemp"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@SMUEndTemp_Estimated",SqlDbType.Int );
			objScmd.Parameters["@SMUEndTemp_Estimated"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@CCMBegTemp",SqlDbType.Int );
			objScmd.Parameters["@CCMBegTemp"].Direction = ParameterDirection.Input;

			try
			{
				objScnn.Open();
				for( int i=0; i<pHeats.Length; i++ )
				{
					try
					{
			
						objScmd.Parameters["@DailyLineNo"].Value = pHeats[i].lDailyLineNo;

						objScmd.Parameters["@CurrentTargetTemp"].Value = Convert.ToInt32(pHeats[i].fBackTemp);

						objScmd.Parameters["@CurrentEstimatedTemp"].Value = Convert.ToInt32(pHeats[i].fTxClockTemp);

						objScmd.Parameters["@EAFEndTemp"].Value = pHeats[i].objHeatEAF.nTarget_EndTemp;
						objScmd.Parameters["@EAFEndTemp_Estimated"].Value = pHeats[i].objHeatEAF.nEstimated_EndTemp;

						objScmd.Parameters["@ARBegTemp"].Value = pHeats[i].objHeatAR.nTarget_BegTemp;
						objScmd.Parameters["@ARBegTemp_Estimated"].Value = pHeats[i].objHeatAR.nEstimated_BegTemp;

						objScmd.Parameters["@AREndTemp"].Value = pHeats[i].objHeatAR.nTarget_EndTemp;
						objScmd.Parameters["@AREndTemp_Estimated"].Value = pHeats[i].objHeatAR.nEstimated_EndTemp;

						objScmd.Parameters["@LFBegTemp"].Value = pHeats[i].objHeatLF.nTarget_BegTemp;
						objScmd.Parameters["@LFBegTemp_Estimated"].Value = pHeats[i].objHeatLF.nEstimated_BegTemp;
					
						objScmd.Parameters["@LFEndTemp"].Value = pHeats[i].objHeatLF.nTarget_EndTemp;
						objScmd.Parameters["@LFEndTemp_Estimated"].Value = pHeats[i].objHeatLF.nEstimated_EndTemp;

						objScmd.Parameters["@SMUBegTemp"].Value = pHeats[i].objHeatSMU.nTarget_BegTemp;
						objScmd.Parameters["@SMUBegTemp_Estimated"].Value = pHeats[i].objHeatSMU.nEstimated_BegTemp;

						objScmd.Parameters["@SMUEndTemp"].Value = pHeats[i].objHeatSMU.nTarget_EndTemp;
						objScmd.Parameters["@SMUEndTemp_Estimated"].Value = pHeats[i].objHeatSMU.nEstimated_EndTemp;

						objScmd.Parameters["@CCMBegTemp"].Value = pHeats[i].objHeatCCM.nTarget_BegTemp;

						objScmd.ExecuteNonQuery();
						;

					}
					catch( Exception e )
					{
						if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
							mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
						bFlag = false;
					}
				}

			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
				bFlag = false;
			}
			finally
			{
				objScnn.Close();
			}
			return bFlag;
		}
		public void SaveOTTC(DateTime tmOTTC,long lDailyLineNo)
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) SaveOTTC Function Called" );

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );

			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtUpdateOTTC";

			objScmd.Parameters.Add( "@OTTC",SqlDbType.DateTime );
			objScmd.Parameters["@OTTC"].Direction = ParameterDirection.Input;

			objScmd.Parameters.Add( "@DailyLineNo",SqlDbType.BigInt );
			objScmd.Parameters["@DailyLineNo"].Direction = ParameterDirection.Input;


			try
			{
				objScnn.Open();
				objScmd.Parameters["@OTTC"].Value = tmOTTC;
				objScmd.Parameters["@DailyLineNo"].Value = lDailyLineNo;
				objScmd.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
		}
		/// <summary>
		/// Returns AR Stirring factors depends PUType
		/// </summary>
		/// <returns></returns>
		public DataTable ReadARFactors()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) ReadARFactors Function Called" );

			DataTable objDt = new DataTable();

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );

			SqlCommand objScmd = new SqlCommand( "",objScnn );

			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_TtReadARFactors";
			SqlDataAdapter objSda = new SqlDataAdapter( objScmd );
			
			try
			{
				objScnn.Open();
				objSda.Fill( objDt );
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return objDt;
		}
		

		/// <summary>
		/// Get Temperature Increasing because Ladle Empty Time at LF Exit Time or Tapping
		/// and Calculate PreHeating 
		/// </summary>
		/// <param name="DailyLineNo"></param>
		/// <returns></returns>
		public int GetTmpIncForLETandPreHeat(int LETDuration , int PreHeating , CConst.PointforCalcTemp CalcTempPoint , out int nLdlThermalSts )
		{
			int TmpInc = 0 ;
			nLdlThermalSts = 0 ;
			SqlConnection objScnn = null;
			try
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) GetTmpIncForLETandPreHeat Function Called" );

				objScnn = new SqlConnection( CTiTeLoManager.strConnection );

				SqlCommand objScmd = new SqlCommand( "",objScnn );
				objScmd.CommandType = CommandType.StoredProcedure;
				objScmd.CommandText = "usp_TtGetTmpIncforLETandPreHeat";

				objScmd.Parameters.Add("@LETDuration" , SqlDbType.Int );
				objScmd.Parameters["@LETDuration"].Direction = ParameterDirection.Input ;
				objScmd.Parameters["@LETDuration"].Value = LETDuration ;

				objScmd.Parameters.Add("@DurInPreHeat" , SqlDbType.Int );
				objScmd.Parameters["@DurInPreHeat"].Direction = ParameterDirection.Input ;
				objScmd.Parameters["@DurInPreHeat"].Value = PreHeating ;

				objScmd.Parameters.Add("@Stage" , SqlDbType.Int );
				objScmd.Parameters["@Stage"].Direction = ParameterDirection.Input ;
				objScmd.Parameters["@Stage"].Value = (int)CalcTempPoint ;

				objScmd.Parameters.Add("@ThermalSts" , SqlDbType.Int );
				objScmd.Parameters["@ThermalSts"].Direction = ParameterDirection.Output ;

				objScnn.Open();
				TmpInc = Convert.ToInt32(objScmd.ExecuteScalar()) ;
                nLdlThermalSts =Convert.ToInt32(objScmd.Parameters["@ThermalSts"].Value) ;
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( "GetTmpIncForLETandPreHeat : "+e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return TmpInc ;	
		}


		/// <summary>
		/// Get Temperature Increasing because of Ladle Skull weight
		/// </summary>
		/// <param name="DailyLineNo"></param>
		/// <returns></returns>
		public int GetTmpAdjForLadleSkull(int LadleSkull , CConst.PointforCalcTemp CalcTempPoint)
		{
			int TmpInc = 0 ;
			SqlConnection objScnn = null;
			try
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) GetTmpAdjForLadleSkull Function Called" );

				objScnn = new SqlConnection( CTiTeLoManager.strConnection );

				SqlCommand objScmd = new SqlCommand( "",objScnn );
				objScmd.CommandType = CommandType.StoredProcedure;
				objScmd.CommandText = "usp_TtGetTmpAdjforLadleSkull";

				objScmd.Parameters.Add("@LadleSkull" , SqlDbType.Int );
				objScmd.Parameters["@LadleSkull"].Direction = ParameterDirection.Input ;
				objScmd.Parameters["@LadleSkull"].Value = LadleSkull ;

				objScmd.Parameters.Add("@Sts" , SqlDbType.Int );
				objScmd.Parameters["@Sts"].Direction = ParameterDirection.Input ;
				objScmd.Parameters["@Sts"].Value = (int)CalcTempPoint ;
				
				objScnn.Open();
				TmpInc = Convert.ToInt32(objScmd.ExecuteScalar()) ;
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( "GetTmpAdjForLadleSkull : "+e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return TmpInc ;	
		}


		public int GetCid(DateTime StartTime , DateTime EndTime ,int SteelGroup )
		{
			int Cid = 0 ;
			SqlConnection objScnn = null;
			try
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) GetCid Function Called" );

				TimeSpan ts = EndTime.Subtract(StartTime) ;
				float Duration = Convert.ToInt32(ts.TotalMinutes) ;

					#region A.F: datas in Table is not used
				//p.s 1395/06/24: according to technical office, now a linear diagram is used
				if (SteelGroup == 1)
			    Duration = Duration + 0.1f * Duration; //M.B 920201
				//objScnn = new SqlConnection( CTiTeLoManager.strConnection );
				//SqlCommand objScmd = new SqlCommand( "",objScnn );
				//objScmd.CommandType = CommandType.StoredProcedure;
				//objScmd.CommandText = "usp_TtGetCid";

				//objScmd.Parameters.Add("@Duration" , SqlDbType.Int );
     			//objScmd.Parameters["@Duration"].Direction = ParameterDirection.Input ;
				//objScmd.Parameters["@Duration"].Value = Duration ;
				//objScnn.Open();
				//Cid = Convert.ToInt32(objScmd.ExecuteScalar()) ;
				#endregion A.F, datas in Table is not used
				
					SqlConnection objScnn1 = null;
					DataTable dt_TempAdj = new DataTable();
					
					#region SQLCommand Parameters definition
					objScnn1 = new SqlConnection( CTiTeLoManager.strConnection );

					SqlCommand objScmd1 = new SqlCommand( "",objScnn1 );
					objScmd1.CommandType = CommandType.StoredProcedure;
					objScmd1.CommandText = "usp_TtReadAllCastingTempAdj";

					SqlDataAdapter sda_tempadj = new SqlDataAdapter(objScmd1);
                
					#endregion SQLCommand Parameters definition
				
					#region SQLCommand Parameters initialize and Running
				
					if(objScnn1.State != ConnectionState.Open)
						objScnn1.Open();
					sda_tempadj.Fill(dt_TempAdj);
				
					#endregion SQLCommand Parameters initialize
					int i=0;
				
				foreach (DataRow row in dt_TempAdj.Rows) // Loop over the rows.
				{
					int Lower=Convert.ToInt32( row["Ftctt_LowerCastingDur"]);
					int Upper=Convert.ToInt32( row["Ftctt_UpperCastingDur"]);
					double cid2=Convert.ToInt32( row["Ftctt_TmpAdjAtLfExit"]);
					if( Lower <= Duration && Duration <= Upper )
					{
						Cid=Convert.ToInt32(row["Ftctt_TmpAdjAtLfExit"]);
						break;
					}
					else if(Duration < Lower && i!=0)
					{
						int x1= Convert.ToInt32(dt_TempAdj.Rows[i-1]["Ftctt_UpperCastingDur"]);
						int y1=Convert.ToInt32(dt_TempAdj.Rows[i-1]["Ftctt_TmpAdjAtLfExit"]);
						Cid =Convert.ToInt32( Math.Round(y1+(Duration-x1)*((double)(cid2-y1)/(double)(Lower-x1))));
						break;
					}
					else if(Duration < Lower && i==0)
					{
						Cid=Convert.ToInt32(row["Ftctt_TmpAdjAtLfExit"]);
					}
					else if(Duration > Upper && i==dt_TempAdj.Rows.Count-1)
					{
						Cid=Convert.ToInt32(row["Ftctt_TmpAdjAtLfExit"]);

					}
					i++;
					//Console.WriteLine("--- Row ---"); // Print separator.
							
				}

					
				
				//#region 900613, A.F: according to technical office, now a linear diagram is used
			//	//new instruction is using a linear diagram that across from two points:

				//if (SteelGroup == 1)
                //    Duration = Duration + 0.1f * Duration; //M.B 920201

				//	if (Duration <= 30) 		            
					//	Cid = -12;
					//else if ((Duration > 30)&(Duration <= 45))//A.F 950218, changedto 45 from 55 
					//	Cid = (int)Math.Round((.48f*Duration)-26.4f) ;
					//else if ((Duration > 45)&(Duration <= 80)) //A.F 950218, changedto 45 from 55
						////Cid = (int)Math.Round((.64f*Duration)-35.2f) ; A.F 950218
					//	Cid = (int)Math.Round((.457f*Duration)-20.565f) ;
					//else                  
					//	Cid = 16;
					
				
			
				//#endregion 900613, A.F: according to technical office, now a linear diagram is used
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( "GetCid : "+e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				//objScnn.Close();
			}
			return Cid ;	
		}

		
		/// <summary>
		/// Read Temperature Adjustment for ArStirring status
		/// 881014
		/// </summary>
		/// <param name="ArStr_OnTurret_Type"></param>
		/// <returns></returns>
		public int ReadTmpAdj_ArStr_OnTurret(CConst.ArStrOnTurrt ArStr_OnTurret_Type)
		{
			int TmpAdj_ArStr_OnTurret = 0 ;
			SqlConnection objScnn = null;
			try
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( "---->(PCSTTL)(CEntityMnager) ReadTmpAdj_ArStr_OnTurret Function Called" );

				objScnn = new SqlConnection( CTiTeLoManager.strConnection );

				SqlCommand objScmd = new SqlCommand( "",objScnn );
				objScmd.CommandType = CommandType.StoredProcedure;
				objScmd.CommandText = "usp_TtReadArStr_OnTurret";

				objScmd.Parameters.Add("@ArStrType" , SqlDbType.TinyInt );
				objScmd.Parameters["@ArStrType"].Direction = ParameterDirection.Input ;
				objScmd.Parameters["@ArStrType"].Value = Convert.ToInt16(ArStr_OnTurret_Type) ;

				objScnn.Open();
				TmpAdj_ArStr_OnTurret = Convert.ToInt32(objScmd.ExecuteScalar()) ;
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( "ReadTmpAdj_ArStr_OnTurret : "+e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return TmpAdj_ArStr_OnTurret ;
		}

		public void InsertHeatTemps(ArrayList arrLst)
		{
			SqlConnection objScnn = null;
			try
			{
				#region SQLCommand Parameters definition
				objScnn = new SqlConnection( CTiTeLoManager.strConnection );

				SqlCommand objScmd = new SqlCommand( "",objScnn );
				objScmd.CommandType = CommandType.StoredProcedure;
				objScmd.CommandText = "usp_TtInsertHeatTemps";

				objScmd.Parameters.Add("@MetLine" , SqlDbType.BigInt );
				objScmd.Parameters["@MetLine"].Direction = ParameterDirection.Input ;

				objScmd.Parameters.Add("@DPLine" , SqlDbType.BigInt );
				objScmd.Parameters["@DPLine"].Direction = ParameterDirection.Input ;

				objScmd.Parameters.Add("@DateTime" , SqlDbType.DateTime );
				objScmd.Parameters["@DateTime"].Direction = ParameterDirection.Input ;

				objScmd.Parameters.Add("@SteelGrade" , SqlDbType.Int );
				objScmd.Parameters["@SteelGrade"].Direction = ParameterDirection.Input ;
				

				objScmd.Parameters.Add("@LadleNo" , SqlDbType.SmallInt );
				objScmd.Parameters["@LadleNo"].Direction = ParameterDirection.Input ;

				objScmd.Parameters.Add("@LfExitTemp" , SqlDbType.Int );
				objScmd.Parameters["@LfExitTemp"].Direction = ParameterDirection.Input ;

				objScmd.Parameters.Add("@CCMArriveTemp" , SqlDbType.Int );
				objScmd.Parameters["@CCMArriveTemp"].Direction = ParameterDirection.Input ;

				objScmd.Parameters.Add("@LiqTemp" , SqlDbType.Int );
				objScmd.Parameters["@LiqTemp"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@SuperHeat" , SqlDbType.SmallInt );
				objScmd.Parameters["@SuperHeat"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@CCMNo" , SqlDbType.SmallInt );
				objScmd.Parameters["@CCMNo"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@CastingDur" , SqlDbType.SmallInt );
				objScmd.Parameters["@CastingDur"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_CastingDur" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_CastingDur"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TundishSeq" , SqlDbType.SmallInt );
				objScmd.Parameters["@TundishSeq"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_FirstOrFly" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_FirstOrFly"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_MiddleSeq" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_MiddleSeq"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_TnshToLdle" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_TnshToLdle"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@LadleEmptyDur" , SqlDbType.Int );
				objScmd.Parameters["@LadleEmptyDur"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@LadlePreHtDur" , SqlDbType.Int );
				objScmd.Parameters["@LadlePreHtDur"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_LdlEmp_PreHt_LFExt" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_LdlEmp_PreHt_LFExt"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@LadleSkull" , SqlDbType.Int );
				objScmd.Parameters["@LadleSkull"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_LdlSkl_LFExt" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_LdlSkl_LFExt"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@LdleThermalSts" , SqlDbType.SmallInt );
				objScmd.Parameters["@LdleThermalSts"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@LfToCCMDur" , SqlDbType.SmallInt );
				objScmd.Parameters["@LfToCCMDur"].Direction = ParameterDirection.Input ;
				
				objScmd.Parameters.Add("@TmpAdj_ArStr_OnTurret" , SqlDbType.SmallInt );
				objScmd.Parameters["@TmpAdj_ArStr_OnTurret"].Direction = ParameterDirection.Input ;
				#endregion SQLCommand Parameters definition
				
				#region SQLCommand Parameters initialize and Running
				for(int i=0;i<arrLst.Count;i++)
				{
					CHtTmpParams HeatTempParams = arrLst[i] as CHtTmpParams;
	
					objScmd.Parameters["@MetLine"].Value = HeatTempParams.lMetLine;
					objScmd.Parameters["@DPLine"].Value = HeatTempParams.lDPLine;
					objScmd.Parameters["@DateTime"].Value = HeatTempParams.tmDateTime;
					objScmd.Parameters["@SteelGrade"].Value = HeatTempParams.nSteelGrade;
					objScmd.Parameters["@LadleNo"].Value = HeatTempParams.nLadleNo;
					objScmd.Parameters["@LfExitTemp"].Value = HeatTempParams.nLfExit_Temp;
					objScmd.Parameters["@CCMArriveTemp"].Value = HeatTempParams.nCCMArrive_Temp;
					objScmd.Parameters["@LiqTemp"].Value = HeatTempParams.nLiq_Temp;
					objScmd.Parameters["@SuperHeat"].Value = HeatTempParams.nSuperHeat;
					objScmd.Parameters["@CCMNo"].Value = HeatTempParams.nCCMNo;
					objScmd.Parameters["@CastingDur"].Value = HeatTempParams.nCastingDuration;
					objScmd.Parameters["@TmpAdj_CastingDur"].Value = HeatTempParams.nTmpAdj_CastingDur;
					objScmd.Parameters["@TundishSeq"].Value = HeatTempParams.nTundishSeq;
					objScmd.Parameters["@TmpAdj_FirstOrFly"].Value = HeatTempParams.nTmpAdj_FirstOrFly;
					objScmd.Parameters["@TmpAdj_MiddleSeq"].Value = HeatTempParams.nTmpAdj_MiddleSeq;
					objScmd.Parameters["@TmpAdj_TnshToLdle"].Value = HeatTempParams.nTmpAdj_Tndsh_to_Ldl;
					objScmd.Parameters["@LadleEmptyDur"].Value = HeatTempParams.nLadleEmptyDur;
					objScmd.Parameters["@LadlePreHtDur"].Value = HeatTempParams.nLadlePrHtDur;
					objScmd.Parameters["@TmpAdj_LdlEmp_PreHt_LFExt"].Value = HeatTempParams.nTmpAdj_LdlEmp_PrHt_LfExt;
					objScmd.Parameters["@LadleSkull"].Value = HeatTempParams.nLadleSkull;
					objScmd.Parameters["@TmpAdj_LdlSkl_LFExt"].Value = HeatTempParams.nTmpAdj_LdlSkl_LfExt;
					objScmd.Parameters["@LdleThermalSts"].Value = HeatTempParams.nLdleThrmlSts;
					objScmd.Parameters["@LfToCCMDur"].Value = HeatTempParams.nLf_to_CCM_Dur;
					objScmd.Parameters["@TmpAdj_ArStr_OnTurret"].Value = HeatTempParams.nTmpAdj_ArStr_OnTurret;


					if(objScnn.State != ConnectionState.Open)
						objScnn.Open();
					objScmd.ExecuteNonQuery();
				}
				#endregion SQLCommand Parameters initialize
			}
			catch(SqlException SQLex)
			{
				mpCommLayer.WriteLog( "SQLError in InsertHeatTemps : "+SQLex.Message+" , "+SQLex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			catch(Exception ex)
			{
				mpCommLayer.WriteLog( "Error in InsertHeatTemps : "+ex.Message+" , "+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
		}
		/// <summary>
		/// Getting Steel Grades with DH Cycle from D.B.
		/// </summary>
		/// <param name="arrLst"></param>
		public DataTable ReadSteelGrades_DH_RealCycle()
		{
			SqlConnection objScnn = null;
			DataTable dt_StlGrdDH = new DataTable();
			try
			{
				#region SQLCommand Parameters definition
				objScnn = new SqlConnection( CTiTeLoManager.strConnection );

				SqlCommand objScmd = new SqlCommand( "",objScnn );
				objScmd.CommandType = CommandType.StoredProcedure;
				objScmd.CommandText = "usp_TtReadStlGrdDH_cycle";

				SqlDataAdapter sda_StlGrdDH = new SqlDataAdapter(objScmd);
                
				#endregion SQLCommand Parameters definition
				
				#region SQLCommand Parameters initialize and Running
				
				if(objScnn.State != ConnectionState.Open)
					objScnn.Open();
				sda_StlGrdDH.Fill(dt_StlGrdDH);
				
				#endregion SQLCommand Parameters initialize
			}
			catch(SqlException SQLex)
			{
				mpCommLayer.WriteLog( "SQLError in ReadSteelGrades_DH_RealCycle : "+SQLex.Message+" , "+SQLex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			catch(Exception ex)
			{
				mpCommLayer.WriteLog( "Error in ReadSteelGrades_DH_RealCycle : "+ex.Message+" , "+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return dt_StlGrdDH;
		}



		/// <summary>
		/// Getting Steel Grades with DS Cycle from D.B.
		/// </summary>
		/// <param name="arrLst"></param>
		public DataTable ReadSteelGrades_DS_RealCycle()
		{
			SqlConnection objScnn = null;
			DataTable dt_StlGrdDS = new DataTable();
			try
			{
				#region SQLCommand Parameters definition
				objScnn = new SqlConnection( CTiTeLoManager.strConnection );

				SqlCommand objScmd = new SqlCommand( "",objScnn );
				objScmd.CommandType = CommandType.StoredProcedure;
				objScmd.CommandText = "usp_TtReadStlGrdDS_cycle";

				SqlDataAdapter sda_StlGrdDS = new SqlDataAdapter(objScmd);
                
				#endregion SQLCommand Parameters definition
				
				#region SQLCommand Parameters initialize and Running
				
				if(objScnn.State != ConnectionState.Open)
					objScnn.Open();
				sda_StlGrdDS.Fill(dt_StlGrdDS);
				
				#endregion SQLCommand Parameters initialize
			}
			catch(SqlException SQLex)
			{
				mpCommLayer.WriteLog( "SQLError in ReadSteelGrades_DS_RealCycle : "+SQLex.Message+" , "+SQLex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			catch(Exception ex)
			{
				mpCommLayer.WriteLog( "Error in ReadSteelGrades_DS_RealCycle : "+ex.Message+" , "+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			finally
			{
				objScnn.Close();
			}
			return dt_StlGrdDS;
		}

		#endregion
	}
}
