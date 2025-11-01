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
		#region Fields
		private static string mstrVersion="1.0";
		private BusinessLayer.CDebugInput mpDebug;
		private SqlConnection mobjSqlConnection1;
		private SqlConnection mobjSqlConnection2;
		private SqlConnection mobjSqlConnection3;
		private SqlConnection mobjSqlConnection4;
		private SqlCommand mobjSqlCommand1;
		private SqlCommand mobjSqlCommand2;
		private SqlCommand mobjSqlCommand3;
		private SqlCommand mobjSqlCommand4;

		private SqlDataReader mobjSqlDataReader1;
		private SqlDataReader mobjSqlDataReader2;
		private SqlDataAdapter mobjSqlDataAdapter1;
		private SqlDataAdapter mobjSqlDataAdapter2;
		private CCommLayer mobjCommLayer;
		private SqlDataReader mobj1 ;
		#endregion


		#region Constructor
		public CEntityManager(PCSTTL.BusinessLayer.CDebugInput pDebugInput)
		{
			mstrVersion="CEntityManager Class Rev 1.0";
			mpDebug=pDebugInput;
			mobjCommLayer=new CCommLayer(CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic);
			mobjSqlConnection1=new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"]);
			mobjSqlConnection2=new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"]);
			mobjSqlConnection3=new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"]);
			mobjSqlConnection4=new SqlConnection(System.Configuration.ConfigurationSettings.AppSettings["ConnectionString"]);
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL3)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)"+mstrVersion);
		}
		#endregion

		#region Methods
		/// <summary>
		/// This function reads the heat information needed to fill the
		/// CHeat data and then it will return an array list by the size of the number
		/// of in-production heats
		/// </summary>
		/// <returns></returns>
		public ArrayList ReadInProdHeats(out bool Flag)
		{
			Flag=true;
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL4)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)(CEntityManager) ReadInProdHeats Function Called");

			mobjSqlCommand1=new SqlCommand("",mobjSqlConnection1);
			mobjSqlCommand2=new SqlCommand("",mobjSqlConnection3);
			mobjSqlCommand3=new SqlCommand("",mobjSqlConnection2);

			ArrayList mobjArrayList=new ArrayList();

			mobjSqlCommand1.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand2.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand3.CommandType=CommandType.StoredProcedure;


			mobjSqlCommand1.CommandText="usp_ReadTiTeLoInProdHeat";
			mobjSqlCommand2.CommandText="usp_ReadTiTeLoHeatTransport";
			mobjSqlCommand3.CommandText="usp_TiTeLoPreNxSeq";


			mobjSqlDataAdapter1=new SqlDataAdapter(mobjSqlCommand2);
			
			mobjSqlCommand2.Parameters.Add("@DailyLineNo",SqlDbType.BigInt);
			mobjSqlCommand2.Parameters["@DailyLineNO"].Direction=ParameterDirection.Input;

			mobjSqlCommand3.Parameters.Add("@LFNo",SqlDbType.TinyInt);
			mobjSqlCommand3.Parameters["@LFNo"].Direction=ParameterDirection.Input;

			mobjSqlCommand3.Parameters.Add("@Seq",SqlDbType.TinyInt);
			mobjSqlCommand3.Parameters["@Seq"].Direction=ParameterDirection.Input;
			try
			{
				mobjSqlConnection1.Open();
				mobjSqlConnection2.Open();
				mobjSqlConnection3.Open();
				//mobjSqlDataReader1= mobjSqlCommand1.ExecuteReader();
				
				mobj1 =  mobjSqlCommand1.ExecuteReader();

//				while(mobj1.Read())
//				{
//					CHeat objHeat=new CHeat(mpDebug);
//					if(!mobj1.IsDBNull(0))
//						objHeat.lDailyLineNo=Convert.ToInt64(mobj1["Fth_DailyLineNo"]);
//				}

				while(mobj1.Read())
				{
					CHeat objHeat=new CHeat(mpDebug);
					//if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fth_DailyLineNo")))
					if(!mobj1.IsDBNull(0))
							objHeat.lDailyLineNo=Convert.ToInt64(mobj1["Fth_DailyLineNo"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fth_SteelGrade")))
						objHeat.nSteelGrade=Convert.ToInt32(mobj1["Fth_SteelGrade"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fth_LastTempMeasured")))
						objHeat.nLastTemp=Convert.ToInt32(mobj1["Fth_LastTempMeasured"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fth_LastTempMeasTime")))
						objHeat.tmLastTempTime=Convert.ToDateTime(mobj1["Fth_LastTempMeasTime"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fth_LastTempMeasStage")))
						objHeat.nLastTempStage=Convert.ToInt32(mobj1["Fth_LastTempMeasStage"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fth_HeatStage")))
						objHeat.nHeatStage=Convert.ToInt32(mobj1["Fth_HeatStage"]);

					/* must be readed from one table that added later
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("LadleEmptyTime")))
						objHeat.nLadleEmptyTime=(int)(Convert.ToInt16(mobj1["LadleEmptyTime"]));
					*/


					// cheking sp from here
					//deriving from third class starts from here
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthe_EAFno")))
						objHeat.objHeatEAF.nPuNo=Convert.ToInt32(mobj1["Fthe_EAFno"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthe_TapBeg")))
						objHeat.objHeatEAF.tmStartTime=Convert.ToDateTime(mobj1["Fthe_TapBeg"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthe_TapEnd")))
						objHeat.objHeatEAF.tmEndTime=Convert.ToDateTime(mobj1["Fthe_TapEnd"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthe_TappingDur")))
						objHeat.objHeatEAF.nDuration=Convert.ToInt32(mobj1["Fthe_TappingDur"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthe_InEAFWait")))
						objHeat.objHeatEAF.nWait=Convert.ToInt32(mobj1["Fthe_InEAFWait"]);

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthe_TapARFlowRate")))
						objHeat.objHeatEAF.fArgonFlow=(float)(Convert.ToDouble(mobj1["Fthe_TapARFlowRate"]));
					
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Ftha_StirringNo")))
						objHeat.objHeatAR.nPuNo=Convert.ToInt32(mobj1["Ftha_StirringNo"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Ftha_Begin")))
						objHeat.objHeatAR.tmStartTime=Convert.ToDateTime(mobj1["Ftha_Begin"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Ftha_End")))
						objHeat.objHeatAR.tmEndTime=Convert.ToDateTime(mobj1["Ftha_End"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Ftha_Duration")))
						objHeat.objHeatAR.nDuration=Convert.ToInt32(mobj1["Ftha_Duration"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Ftha_BeforeStirringWait")))
						objHeat.objHeatAR.nWait=Convert.ToInt32(mobj1["Ftha_BeforeStirringWait"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Ftha_ARFlowRate")))
						objHeat.objHeatAR.fArgonFlow=(float)(Convert.ToDouble(mobj1["Ftha_ARFlowRate"]));

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_CCMno")))
						objHeat.objHeatCCM.nPuNo=Convert.ToInt32(mobj1["Fthc_CCMno"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_CastBegin")))
						objHeat.objHeatCCM.tmStartTime=Convert.ToDateTime(mobj1["Fthc_CastBegin"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_CastEnd")))
						objHeat.objHeatCCM.tmEndTime=Convert.ToDateTime(mobj1["Fthc_CastEnd"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_Duration")))
						objHeat.objHeatCCM.nDuration=Convert.ToInt32(mobj1["Fthc_Duration"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_BeforeCCMWait")))
						objHeat.objHeatCCM.nWait=Convert.ToInt32(mobj1["Fthc_BeforeCCMWait"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_OnTurretARFlowRate")))
						objHeat.objHeatCCM.fArgonFlow=(float)(Convert.ToDouble(mobj1["Fthc_OnTurretARFlowRate"]));
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthc_RunSeqInGroup")))
						objHeat.objHeatCCM.nRunSeq=(int)(Convert.ToInt16(mobj1["Fthc_RunSeqInGroup"]));

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthl_LFNumber")))
						objHeat.objHeatLF.nPuNo=Convert.ToInt32(mobj1["Fthl_LFNumber"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthl_LFBegin")))
						objHeat.objHeatLF.tmStartTime=Convert.ToDateTime(mobj1["Fthl_LFBegin"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthl_LFEnd")))
						objHeat.objHeatLF.tmEndTime=Convert.ToDateTime(mobj1["Fthl_LFEnd"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthl_Duration")))
						objHeat.objHeatLF.nDuration=Convert.ToInt32(mobj1["Fthl_Duration"]);
					//if(!mobj1.IsDBNull(mobj1.GetOrdinal("Wait")))
					//	objHeat.objHeatLF.nWait=(int)(Convert.ToInt32(mobj1["Wait"]));
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fthl_ARFlowRate")))
						objHeat.objHeatLF.fArgonFlow=(float)(Convert.ToDouble(mobj1["Fthl_ARFlowRate"]));

					mobjSqlCommand3.Parameters["@LFNo"].Value=objHeat.objHeatLF.nPuNo;

						
					mobjSqlCommand3.Parameters["@Seq"].Value=objHeat.objHeatLF.nRunSeq;
					mobjSqlDataReader2=mobjSqlCommand3.ExecuteReader();
					if(mobjSqlDataReader2.Read())
					{
						if(!mobjSqlDataReader2.IsDBNull(mobjSqlDataReader2.GetOrdinal("PreSeqTime")))
						{
							objHeat.objHeatLF.tmPreSeqEndTime=Convert.ToDateTime(mobjSqlDataReader2["PreSeqTime"]);
							objHeat.objHeatLF.bPreSeqEndTimeIsNull=false;
						}
						else
							objHeat.objHeatLF.bPreSeqEndTimeIsNull=true;
						if(!mobjSqlDataReader2.IsDBNull(mobjSqlDataReader2.GetOrdinal("NxSeqTime")))
						{
							objHeat.objHeatLF.tmNxSeqBegTime=Convert.ToDateTime(mobjSqlDataReader2["NxSeqTime"]);
							objHeat.objHeatLF.bNxSeqBegTimeIsNull=false;
						}
						else
							objHeat.objHeatLF.bNxSeqBegTimeIsNull=true;

						mobjSqlDataReader2.Close();
					}
					

					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fths_SMUNO")))
						objHeat.objHeatSMU.nPuNo=Convert.ToInt32(mobj1["Fths_SMUNO"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fths_Begin")))
						objHeat.objHeatSMU.tmStartTime=Convert.ToDateTime(mobj1["Fths_Begin"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fths_End")))
						objHeat.objHeatSMU.tmEndTime=Convert.ToDateTime(mobj1["Fths_End"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fths_Duration")))
						objHeat.objHeatSMU.nDuration=Convert.ToInt32(mobj1["Fths_Duration"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fths_BeforeSMUWait")))
						objHeat.objHeatSMU.nWait=Convert.ToInt32(mobj1["Fths_BeforeSMUWait"]);
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("Fths_HeatARFlowRate")))
						objHeat.objHeatSMU.fArgonFlow=(float)(Convert.ToDouble(mobj1["Fths_HeatARFlowRate"]));

					
					
					if(!mobj1.IsDBNull(mobj1.GetOrdinal("PreheatingDur")))
						objHeat.nLadelPreHeatingTime=Convert.ToInt32((mobj1["PreheatingDur"]));
					
					
					mobjSqlCommand2.Parameters["@DailyLineNo"].Value=objHeat.lDailyLineNo;
					//mobjSqlDataAdapter1.Fill(objHeat.objHeatTR);
					objHeat.objHeatElement=ReadELementData(objHeat.nSteelGrade);
					mobjArrayList.Add(objHeat);
				}
				mobj1.Close();
			}
			catch(SqlException e)
			{
				Flag=false;
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			catch(Exception e)
			{
				Flag=false;
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			finally
			{
				mobjSqlConnection1.Close();
				mobjSqlConnection2.Close();
				mobjSqlConnection3.Close();
			}
			return mobjArrayList;
		}
		public CHeat ReadInProdHeats(long DailyLineNo,out bool Flag)
		{
			Flag=true;
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL4)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)(CEntityMnager) ReadInProdHeats(long) Function Called");
			CHeat objHeat=new CHeat(mpDebug);
			mobjSqlCommand1=new SqlCommand("",mobjSqlConnection1);
			mobjSqlCommand2=new SqlCommand("",mobjSqlConnection3);
			mobjSqlCommand3=new SqlCommand("",mobjSqlConnection2);

			mobjSqlCommand1.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand2.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand3.CommandType=CommandType.StoredProcedure;

			mobjSqlCommand1.CommandText="usp_ReadTiTeLoInProdHeat";
			mobjSqlCommand2.CommandText="usp_ReadTiTeLoHeatTransport";
			mobjSqlCommand3.CommandText="usp_TiTeLoPreNxSeq";

			mobjSqlDataAdapter1=new SqlDataAdapter(mobjSqlCommand2);

			mobjSqlCommand1.Parameters.Add("@DailyLineNo",SqlDbType.BigInt);
			mobjSqlCommand1.Parameters["@DailyLineNo"].Direction=ParameterDirection.Input;
			mobjSqlCommand1.Parameters["@DailyLineNo"].Value=DailyLineNo;

			mobjSqlCommand2.Parameters.Add("@DailyLineNo",SqlDbType.BigInt);
			mobjSqlCommand2.Parameters["@DailyLineNo"].Direction=ParameterDirection.Input;
			mobjSqlCommand2.Parameters["@DailyLineNo"].Value=DailyLineNo;

			mobjSqlCommand3.Parameters.Add("@LFNo",SqlDbType.TinyInt);
			mobjSqlCommand3.Parameters["@LFNo"].Direction=ParameterDirection.Input;

			mobjSqlCommand3.Parameters.Add("@Seq",SqlDbType.TinyInt);
			mobjSqlCommand3.Parameters["@Seq"].Direction=ParameterDirection.Input;


			try
			{
				mobjSqlConnection1.Open();
				mobjSqlConnection2.Open();
				mobjSqlConnection3.Open();
				mobjSqlDataReader1=mobjSqlCommand1.ExecuteReader();

				if(mobjSqlDataReader1.Read())
				{
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fth_DailyLineNo")))
						objHeat.lDailyLineNo=Convert.ToInt64(mobjSqlDataReader1["Fth_DailyLineNo"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftsc_SteelGroup")))
						objHeat.nSteelGroupNo=Convert.ToInt32(mobjSqlDataReader1["Ftsc_SteelGroup"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fth_SteelGrade")))
						objHeat.nSteelGrade=Convert.ToInt32(mobjSqlDataReader1["Fth_SteelGrade"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fth_LastTempMeasured")))
						objHeat.nLastTemp=Convert.ToInt32(mobjSqlDataReader1["Fth_LastTempMeasured"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fth_LastTempMeasTime")))
						objHeat.tmLastTempTime=Convert.ToDateTime(mobjSqlDataReader1["Fth_LastTempMeasTime"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fth_LastTempMeasStage")))
						objHeat.nLastTempStage=Convert.ToInt32(mobjSqlDataReader1["Fth_LastTempMeasStage"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fth_HeatStage")))
						objHeat.nHeatStage=Convert.ToInt32(mobjSqlDataReader1["Fth_HeatStage"]);

					/* must be readed from one table that added later
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("LadleEmptyTime")))
						objHeat.nLadleEmptyTime=(int)(Convert.ToInt16(mobjSqlDataReader1["LadleEmptyTime"]));
					*/


					// cheking sp from here
					//deriving from third class starts from here
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthe_EAFno")))
						objHeat.objHeatEAF.nPuNo=Convert.ToInt32(mobjSqlDataReader1["Fthe_EAFno"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthe_TapBeg")))
						objHeat.objHeatEAF.tmStartTime=Convert.ToDateTime(mobjSqlDataReader1["Fthe_TapBeg"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthe_TapEnd")))
						objHeat.objHeatEAF.tmEndTime=Convert.ToDateTime(mobjSqlDataReader1["Fthe_TapEnd"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthe_TappingDur")))
						objHeat.objHeatEAF.nDuration=Convert.ToInt32(mobjSqlDataReader1["Fthe_TappingDur"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthe_InEAFWait")))
						objHeat.objHeatEAF.nWait=Convert.ToInt32(mobjSqlDataReader1["Fthe_InEAFWait"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthe_TapARFlowRate")))
						objHeat.objHeatEAF.fArgonFlow=(float)(Convert.ToDouble(mobjSqlDataReader1["Fthe_TapARFlowRate"]));
					
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftha_StirringNo")))
						objHeat.objHeatAR.nPuNo=Convert.ToInt32(mobjSqlDataReader1["Ftha_StirringNo"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftha_Begin")))
						objHeat.objHeatAR.tmStartTime=Convert.ToDateTime(mobjSqlDataReader1["Ftha_Begin"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftha_End")))
						objHeat.objHeatAR.tmEndTime=Convert.ToDateTime(mobjSqlDataReader1["Ftha_End"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftha_Duration")))
						objHeat.objHeatAR.nDuration=Convert.ToInt32(mobjSqlDataReader1["Ftha_Duration"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftha_BeforeStirringWait")))
						objHeat.objHeatAR.nWait=Convert.ToInt32(mobjSqlDataReader1["Ftha_BeforeStirringWait"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Ftha_ARFlowRate")))
						objHeat.objHeatAR.fArgonFlow=(float)(Convert.ToDouble(mobjSqlDataReader1["Ftha_ARFlowRate"]));

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_CCMno")))
						objHeat.objHeatCCM.nPuNo=Convert.ToInt32(mobjSqlDataReader1["Fthc_CCMno"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_CastBegin")))
						objHeat.objHeatCCM.tmStartTime=Convert.ToDateTime(mobjSqlDataReader1["Fthc_CastBegin"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_CastEnd")))
						objHeat.objHeatCCM.tmEndTime=Convert.ToDateTime(mobjSqlDataReader1["Fthc_CastEnd"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_Duration")))
						objHeat.objHeatCCM.nDuration=Convert.ToInt32(mobjSqlDataReader1["Fthc_Duration"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_BeforeCCMWait")))
						objHeat.objHeatCCM.nWait=Convert.ToInt32(mobjSqlDataReader1["Fthc_BeforeCCMWait"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_OnTurretARFlowRate")))
						objHeat.objHeatCCM.fArgonFlow=(float)(Convert.ToDouble(mobjSqlDataReader1["Fthc_OnTurretARFlowRate"]));
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthc_RunSeqInGroup")))
						objHeat.objHeatCCM.nRunSeq=Convert.ToInt32(mobjSqlDataReader1["Fthc_RunSeqInGroup"]);

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthl_LFNumber")))
						objHeat.objHeatLF.nPuNo=Convert.ToInt32(mobjSqlDataReader1["Fthl_LFNumber"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthl_LFBegin")))
						objHeat.objHeatLF.tmStartTime=Convert.ToDateTime(mobjSqlDataReader1["Fthl_LFBegin"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthl_LFEnd")))
						objHeat.objHeatLF.tmEndTime=Convert.ToDateTime(mobjSqlDataReader1["Fthl_LFEnd"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthl_Duration")))
						objHeat.objHeatLF.nDuration=Convert.ToInt32(mobjSqlDataReader1["Fthl_Duration"]);
					//if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Wait")))
					//	objHeat.objHeatLF.nWait=(int)(Convert.ToInt32(mobjSqlDataReader1["Wait"]));
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthl_ARFlowRate")))
						objHeat.objHeatLF.fArgonFlow=(float)(Convert.ToDouble(mobjSqlDataReader1["Fthl_ARFlowRate"]));
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fthl_HeatLFSeq")))
						objHeat.objHeatLF.nRunSeq=Convert.ToInt32(mobjSqlDataReader1["Fthl_HeatLFSeq"]);
					

					mobjSqlCommand3.Parameters["@LFNo"].Value=objHeat.objHeatLF.nPuNo;

						
					mobjSqlCommand3.Parameters["@Seq"].Value=objHeat.objHeatLF.nRunSeq;
					mobjSqlDataReader2=mobjSqlCommand3.ExecuteReader();
					if(mobjSqlDataReader2.Read())
					{
						if(!mobjSqlDataReader2.IsDBNull(mobjSqlDataReader2.GetOrdinal("PreSeqTime")))
						{
							objHeat.objHeatLF.tmPreSeqEndTime=Convert.ToDateTime(mobjSqlDataReader2["PreSeqTime"]);
							objHeat.objHeatLF.bPreSeqEndTimeIsNull=false;
						}
						else
							objHeat.objHeatLF.bPreSeqEndTimeIsNull=true;
						if(!mobjSqlDataReader2.IsDBNull(mobjSqlDataReader2.GetOrdinal("NxSeqTime")))
						{
							objHeat.objHeatLF.tmNxSeqBegTime=Convert.ToDateTime(mobjSqlDataReader2["NxSeqTime"]);
							objHeat.objHeatLF.bNxSeqBegTimeIsNull=false;
						}
						else
							objHeat.objHeatLF.bNxSeqBegTimeIsNull=true;

						mobjSqlDataReader2.Close();
					}
					

					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fths_SMUNO")))
						objHeat.objHeatSMU.nPuNo=Convert.ToInt32(mobjSqlDataReader1["Fths_SMUNO"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fths_Begin")))
						objHeat.objHeatSMU.tmStartTime=Convert.ToDateTime(mobjSqlDataReader1["Fths_Begin"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fths_End")))
						objHeat.objHeatSMU.tmEndTime=Convert.ToDateTime(mobjSqlDataReader1["Fths_End"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fths_Duration")))
						objHeat.objHeatSMU.nDuration=Convert.ToInt32(mobjSqlDataReader1["Fths_Duration"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fths_BeforeSMUWait")))
						objHeat.objHeatSMU.nWait=Convert.ToInt32(mobjSqlDataReader1["Fths_BeforeSMUWait"]);
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("Fths_HeatARFlowRate")))
						objHeat.objHeatSMU.fArgonFlow=(float)(Convert.ToDouble(mobjSqlDataReader1["Fths_HeatARFlowRate"]));

					
					
					if(!mobjSqlDataReader1.IsDBNull(mobjSqlDataReader1.GetOrdinal("PreheatingDur")))
						objHeat.nLadelPreHeatingTime=Convert.ToInt32((mobjSqlDataReader1["PreheatingDur"]));
					
					
					mobjSqlDataAdapter1.Fill(objHeat.objHeatTR);
					objHeat.objHeatElement=ReadELementData(objHeat.nSteelGrade);
				}
				mobjSqlDataReader1.Close();
			}
			catch(SqlException e)
			{
				Flag=false;
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			catch(Exception e)
			{
				Flag=false;
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			finally
			{
				mobjSqlConnection1.Close();
				mobjSqlConnection2.Close();
				mobjSqlConnection3.Close();
			}
			return objHeat;
		}
		/// <summary>
		/// This function read all existed additives and their effect on
		/// heat temperature
		/// </summary>
		/// <returns></returns>
		public DataSet ReadAdditiveData()
		{
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL4)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)(CEntityMnager) ReadAdditiveData Function Called");
			DataSet objDataSet=new DataSet();
			mobjSqlCommand1=new SqlCommand("",mobjSqlConnection1);
			mobjSqlCommand1.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand1.CommandText="usp_ReadAdditiveTemp";
			mobjSqlDataAdapter1=new SqlDataAdapter(mobjSqlCommand1);
			try
			{
				mobjSqlConnection1.Open();
				mobjSqlDataAdapter1.Fill(objDataSet);
			}
			catch(SqlException e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			catch(Exception e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			finally
			{
				mobjSqlConnection1.Close();
			}
			return objDataSet;
		}
		/// <summary>
		/// This function read all existed heat elements and their effect
		/// on heat temperature
		/// </summary>
		/// <returns></returns>
		public DataSet ReadELementData(int SteelGrade)
		{
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL4)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)(CEntityMnager) ReadELementData Function Called");
			DataSet objDataSet=new DataSet();
			mobjSqlCommand4=new SqlCommand("",mobjSqlConnection4);
			mobjSqlCommand4.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand4.CommandText="usp_ReadELementTemp";
			mobjSqlCommand4.Parameters.Add("@SteelGrade",SqlDbType.SmallInt);
			mobjSqlCommand4.Parameters["@SteelGrade"].Direction=ParameterDirection.Input;
			mobjSqlCommand4.Parameters["@SteelGrade"].Value=SteelGrade;
			mobjSqlDataAdapter2=new SqlDataAdapter(mobjSqlCommand4);
			try
			{
				mobjSqlConnection4.Open();
				mobjSqlDataAdapter2.Fill(objDataSet);
			}
			catch(SqlException e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			catch(Exception e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			finally
			{
				mobjSqlConnection4.Close();
			}
			return objDataSet;
		}
		/// <summary>
		/// This function read all existed heat feroaloys and their effect
		/// on heat temperature
		/// </summary>
		/// <returns></returns>
		public DataSet ReadFerroAlloyData()
		{
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL4)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)(CEntityMnager) ReadFerroAlloyData Function Called");
			DataSet objDataSet=new DataSet();
			mobjSqlCommand1=new SqlCommand("",mobjSqlConnection1);
			mobjSqlCommand1.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand1.CommandText="usp_ReadFerroAlloyTemp";
			mobjSqlDataAdapter1=new SqlDataAdapter(mobjSqlCommand1);
			try
			{
				mobjSqlConnection1.Open();
				mobjSqlDataAdapter1.Fill(objDataSet);
			}
			catch(SqlException e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			catch(Exception e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
			}
			finally
			{
				mobjSqlConnection1.Close();
			}
			return objDataSet;
		}
		/// <summary>
		/// This funcion updates the LF and EAF leaving temperature
		/// for heats in PCS database
		/// </summary>
		/// <param name="pHeats"></param>
		/// <returns></returns>
		public void UpdateTemperature(CHeat[] pHeats,out bool Flag)
		{
			if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL4)!=0)
				mobjCommLayer.WriteLog("---->(PCSTTL)(CEntityMnager) UpdateTemperature Function Called");

			Flag=true;
			mobjSqlCommand1=new SqlCommand("",mobjSqlConnection1);
			mobjSqlCommand1.CommandType=CommandType.StoredProcedure;
			mobjSqlCommand1.CommandText="usp_UpdateTemperature";

			mobjSqlCommand1.Parameters.Add("@DailyLineNo",SqlDbType.BigInt);
			mobjSqlCommand1.Parameters["@DailyLineNo"].Direction=ParameterDirection.Input;

			mobjSqlCommand1.Parameters.Add("@EAFEndTemp",SqlDbType.Int);
			mobjSqlCommand1.Parameters["@EAFEndTemp"].Direction=ParameterDirection.Input;

			mobjSqlCommand1.Parameters.Add("@LFEndTemp",SqlDbType.Int);
			mobjSqlCommand1.Parameters["@LFEndTemp"].Direction=ParameterDirection.Input;

			try
			{
				mobjSqlConnection1.Open();
				for(int i=0;i<pHeats.Length;i++)
				{
					mobjSqlCommand1.Parameters["@DailyLineNo"].Value=pHeats[i].lDailyLineNo;

					mobjSqlCommand1.Parameters["@EAFEndTemp"].Value=pHeats[i].objHeatEAF.nEndTemp;

					mobjSqlCommand1.Parameters["@LFEndTemp"].Value=pHeats[i].objHeatLF.nEndTemp;
				
					mobjSqlCommand1.ExecuteNonQuery();
				}
			}
			catch(SqlException e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
				Flag=false;
			}
			catch(Exception e)
			{
				if((mpDebug.eGroupPattern&PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(e.Message,(byte)PCSTTL.CConst.LogPriority.Error);
				Flag=false;
			}
			finally
			{
				mobjSqlConnection1.Close();
			}
		}
		
		#endregion
	}
}
