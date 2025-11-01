using System;
using System.Data;
using TtTelSteelShop;
using CmnTelSteelShop;
using System.Collections;

namespace PCSTTL.BusinessLayer
{
	/// <summary>
	/// This class holds the necessary functions for calculating the 
	/// proper temperature of the heat in order that it can reach the 
	/// CCM for casting at predefined time
	/// </summary>
	public class CBackwardCalTemp
	{
		#region Fields
		private static string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;
		public DataLayer.CHeat objHeat;
		public DataLayer.CRawDBInfo objRawDBInfo;
		//A.F Added 880802
		public DataLayer.CEntityManager objEntityMng ; //
		/// <summary>
		/// time of running backward
		/// </summary>
		private DateTime mtmClock;
		public int nTmpAdjLETandPreHeat_LfExit ;
		public int nTmpAdjLETandPreHeat_Tap ;
		public int nTmpAdjLadleSkull_LfExit ;
		public int nTmpAdjLadleSkull_Tap ;
		public int nLadleThermalSts ;
		public ArrayList arrlst_HeatTmpParams;
		public ArrayList nSteelCodeList;
		/// <summary>
		/// the last item Heat in arrlst_HeatTmpParams
		/// </summary>
		public short idxLast; 
		/// <summary>
		/// if true we fill HeatTempParams and then save that
		/// </summary>
		public bool bHtTempRegister;

		#endregion

		#region Properties
		
		#endregion

		#region Constructor
		public CBackwardCalTemp(CCommLayer pobjCommLayer)
			
		{
			mstrVersion = "CBackwardCalTemp Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			objRawDBInfo = new DataLayer.CRawDBInfo( mpCommLayer );
			objHeat = new DataLayer.CHeat( mpCommLayer );
			//A.F Added 880802 --------------------------------
			objEntityMng = new PCSTTL.DataLayer.CEntityManager( mpCommLayer ) ;
			nTmpAdjLadleSkull_LfExit = 0 ;
			nTmpAdjLETandPreHeat_LfExit = 0 ;
			nTmpAdjLadleSkull_Tap = 0 ;
			nTmpAdjLETandPreHeat_Tap = 0 ;
			nLadleThermalSts = 0 ;
			//-----------------------------------
			arrlst_HeatTmpParams = new ArrayList();//A.F 900923

			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)" + mstrVersion );
		}
		#endregion

		#region Methods
		/// <summary>
		/// It makes the variables initialization for temperature calculation
		/// </summary>
		public void BackwardTempInit(ArrayList SteelCodeList)
		{
			if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4)!=0)
				mpCommLayer.WriteLog("---->(PCSTTL)(CBackwardCalTemp) BackwardTempInit Function Called");
			
			objHeat.fBackTemp = 0;
			mtmClock = DateTime.Now;
			nSteelCodeList=SteelCodeList;
			//880802 added by A.F----------------------------------------------------------
			if( (objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.LF ) && 
				( objHeat.nHeatStage < (byte)(CConst.HeatStages.hInTRtoCCM )) )
			{
				if(objHeat.nLadleEmptyTime != 0)
					nTmpAdjLETandPreHeat_LfExit = objEntityMng.GetTmpIncForLETandPreHeat(objHeat.nLadleEmptyTime ,objHeat.nLadelPreHeatingTime , CConst.PointforCalcTemp.LFExit , out nLadleThermalSts);

				if(objHeat.nLadleSkull != 0)
					nTmpAdjLadleSkull_LfExit = objEntityMng.GetTmpAdjForLadleSkull(objHeat.nLadleSkull , CConst.PointforCalcTemp.LFExit);
			}
			if( objHeat.nHeatStage < (int)CConst.HeatStages.hInTapping )
			{
				if(objHeat.nLadleEmptyTime != 0)//880802 added by A.F
					nTmpAdjLETandPreHeat_Tap = objEntityMng.GetTmpIncForLETandPreHeat(objHeat.nLadleEmptyTime ,objHeat.nLadelPreHeatingTime , CConst.PointforCalcTemp.Taping ,out nLadleThermalSts);

				if(objHeat.nLadleSkull != 0)//880802 added by A.F
					nTmpAdjLadleSkull_Tap = objEntityMng.GetTmpAdjForLadleSkull(objHeat.nLadleSkull , CConst.PointforCalcTemp.Taping);
			}
			//----------------------------------------------------------------------------
			#region Heat Temp Register
			if(bHtTempRegister)
			{
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).lMetLine = objHeat.lMetLine;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).lDPLine = objHeat.lDailyLineNo;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nSteelGrade = objHeat.nSteelGrade;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).tmDateTime = DateTime.Now;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_LdlEmp_PrHt_LfExt = (short)nTmpAdjLETandPreHeat_LfExit;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLadleEmptyDur = objHeat.nLadleEmptyTime;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLadlePrHtDur = objHeat.nLadelPreHeatingTime;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLdleThrmlSts = (short)nLadleThermalSts;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLadleSkull = (short)objHeat.nLadleSkull;
				(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_LdlSkl_LfExt = (short)nTmpAdjLadleSkull_LfExit;
			}
			#endregion Heat Temp Register

		}
		/// <summary>
		/// It calculates the heat proper temperature on turret
		/// </summary>
		public void OnTurretTemp()
		{
			if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4)!=0)
				mpCommLayer.WriteLog("---->(PCSTTL)(CBackwardCalTemp) OnTurretTemp Function Called");

			float CiD = 0;
			int T_liq_Min = 0;
			int T_liq_Max = 0;
			int T_liq_Total = 0;//based on average of T_liq_Min and T_liq_Max
			double Al = 0;
			double C = 0;
			double Si = 0;
			double Mn = 0;
			double P = 0;
			double S = 0;
			double Ni = 0;
			double Cr = 0;
			double Cu = 0;
			int nFirstFly = 0;
			int nTundishCapacity = 0;

			try
			{
				if( objHeat.nHeatStage < (int)CConst.HeatStages.hInCasting )
				{
					// following calculations is based on T_Liq temperature formula
					// 88-01-29 casting duration changed to 55 from 60 by A.Fathi
					//880805 A.F Modified-------------------------------
//					if( objHeat.objHeatCCM.nDuration > 55 )
//						CiD = objRawDBInfo.objTiTeLoParams.nCDI;
					CiD = objEntityMng.GetCid(objHeat.objHeatCCM.tmStartTime , objHeat.objHeatCCM.tmEndTime ,objHeat.nSteelGroupNo);//M.B 920201 added objHeat.nSteelGroupNo in argument
					//-----------------------------------------------------
					// based on technical request
//					else if (( objHeat.objHeatCCM.nDuration < 45 )&&( objHeat.objHeatCCM.nRunSeq!=1 ))
//						CiD = objRawDBInfo.objTiTeLoParams.nCDD;
//					else
//						CiD = 0;
				
					//931015 A.F: According to Technical Office, Negative effect has been commented
//					if(CiD < 0 
//						&& (objHeat.objHeatCCM.nPuNo == 2 //930821,A.F: According to Technical Office, this condition Added
//						|| objHeat.nSteelGroupNo==1))//930828,A.F: According to Technical Office, this condition Added
//						CiD = 0; //M.B 920229
					
					//980307 (1)-> set to comment because of modification on effect of Casting Duration on Temperature 
					//by Request of Tech. Office(Mr Khosravan)
//					if(CiD < 0)//931015 , A.F
//						CiD = 0;

					if( objHeat.objHeatCCM.nRunSeq == 1 )/*||
						objHeat.IsFlyTundish( objHeat.lDailyLineNo ) )*/ //A.F set to comment because 
																		 //one heat with tundish sequence equal 2 
																		 //and with 10 minutes Preparation suppose as Fly Tundish 
					{
						//980307 (2)-> Remove from comment because of modification on effect of Casting Duration on Temperature 
						//by Request of Tech. Office(Mr Khosravan)
						if(CiD < 0)
							CiD = 0;  
						//p.s 1395/06/07
						if(objHeat.objHeatCCM.nPuNo == 1)
							nFirstFly = objRawDBInfo.objTiTeLoParams.nCCM1_FirstOrFly[objHeat.nSteelGroupNo-1];
						else if(objHeat.objHeatCCM.nPuNo == 2)
							nFirstFly = objRawDBInfo.objTiTeLoParams.nCCM2_FirstOrFly[objHeat.nSteelGroupNo-1];
						else if(objHeat.objHeatCCM.nPuNo == 3)
							nFirstFly = objRawDBInfo.objTiTeLoParams.nCCM3_FirstOrFly[objHeat.nSteelGroupNo-1];
						else if(objHeat.objHeatCCM.nPuNo ==4)
							nFirstFly = objRawDBInfo.objTiTeLoParams.nCCM4_FirstOrFly[objHeat.nSteelGroupNo-1];
						else if(objHeat.objHeatCCM.nPuNo ==5)
							nFirstFly = objRawDBInfo.objTiTeLoParams.nCCM5_FirstOrFly[objHeat.nSteelGroupNo-1];
						//else
							//nFirstFly = objRawDBInfo.objTiTeLoParams.nFirstOrFly[objHeat.nSteelGroupNo-1];
					}
					else //900224, A.F: by Request of Technical Office 
					{
						if(objHeat.objHeatCCM.nPuNo == 1)
							nTundishCapacity = objRawDBInfo.objTiTeLoParams.nTempDrop_MiddleSeq[objHeat.nSteelGroupNo-1,0];
						else if(objHeat.objHeatCCM.nPuNo == 2)
							nTundishCapacity = objRawDBInfo.objTiTeLoParams.nTempDrop_MiddleSeq[objHeat.nSteelGroupNo-1,1];
						else if(objHeat.objHeatCCM.nPuNo == 3)
							nTundishCapacity = objRawDBInfo.objTiTeLoParams.nTempDrop_MiddleSeq[objHeat.nSteelGroupNo-1,2];
						else if(objHeat.objHeatCCM.nPuNo == 4)
							nTundishCapacity = objRawDBInfo.objTiTeLoParams.nTempDrop_MiddleSeq[objHeat.nSteelGroupNo-1,3];
						//p.s 1395/05/27
						else if(objHeat.objHeatCCM.nPuNo == 5)
							nTundishCapacity = objRawDBInfo.objTiTeLoParams.nTempDrop_MiddleSeq[objHeat.nSteelGroupNo-1,4];
					}

					foreach( DataRow dr in objHeat.objHeatElement.Rows )
					{
						switch( ( CConst.ElementIds )( dr["Ftstf_ElementId"] ) )
						{
							case CConst.ElementIds.Al:
								Al = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.C:
								C = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.Cr:
								Cr = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.Cu:
								Cu = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.Mn:
								Mn = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.Ni:
								Ni = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.P:
								P = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.S:
								S = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							case CConst.ElementIds.Si:
								Si = Convert.ToDouble( dr["Ftstf_LowVal"] );
								break;
							
						}
					}
					T_liq_Min = 1538 - (int)( 55*C + 80*C*C + 13*Si +
						5*Mn + 30*(P+S) + 4*Ni + 1.5*Cr + 5*Cu + 37*Al );// value based on percent

					foreach( DataRow dr in objHeat.objHeatElement.Rows )
					{
						switch( ( CConst.ElementIds )( dr["Ftstf_ElementId"] ) )
						{
							case CConst.ElementIds.Al:
								Al = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.C:
								C = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.Cr:
								Cr = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.Cu:
								Cu = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.Mn:
								Mn = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.Ni:
								Ni = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.P:
								P = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.S:
								S = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							case CConst.ElementIds.Si:
								Si = Convert.ToDouble( dr["Ftstf_HighVal"] );
								break;
							
						}
					}
					T_liq_Max = 1538 - (int)( 55*C + 80*C*C + 13*Si +
						5*Mn + 30*(P+S) + 4*Ni + 1.5*Cr + 5*Cu + 37*Al );

					T_liq_Total = ( T_liq_Max + T_liq_Min )/2;
					
					int TmpAdj_ArStr_OnTurret = GetTmpAdj_ArStr_OnTurret();
 
					objHeat.fBackTemp = T_liq_Total + objRawDBInfo.objTiTeLoParams.nSH + objRawDBInfo.objTiTeLoParams.nTLT + 
							CiD + nFirstFly /* + objRawDBInfo.ExtractARFactor(CConst.PUType.CCM) *
						objRawDBInfo.ExtractARFlow(CConst.PUType.CCM)* objRawDBInfo.ExtractARTime(CConst.PUType.CCM)*/
							+ TmpAdj_ArStr_OnTurret + nTundishCapacity;


					objHeat.objHeatCCM.nTarget_BegTemp = (int)objHeat.fBackTemp;
					#region Heat Temp Register
					if(bHtTempRegister)
					{
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLiq_Temp = T_liq_Total;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nSuperHeat = (short)objRawDBInfo.objTiTeLoParams.nSH;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nCCMNo = (short)objHeat.objHeatCCM.nPuNo;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTundishSeq = (short)objHeat.objHeatCCM.nRunSeq;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nCastingDuration = (short)(((TimeSpan)objHeat.objHeatCCM.tmEndTime.Subtract(objHeat.objHeatCCM.tmStartTime)).TotalMinutes);
						if(objHeat.nSteelGroupNo == 1)  //M.B 920201
							(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nCastingDuration = (short)((arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nCastingDuration + (int)(0.1f*((arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nCastingDuration)));
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_CastingDur = (short)CiD;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_ArStr_OnTurret = (short)TmpAdj_ArStr_OnTurret;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_FirstOrFly = (short)nFirstFly;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_MiddleSeq = (short)nTundishCapacity;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nTmpAdj_Tndsh_to_Ldl = (short)objRawDBInfo.objTiTeLoParams.nTLT;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLf_to_CCM_Dur = ((TimeSpan)objHeat.objHeatCCM.tmStartTime.Subtract(objHeat.objHeatLF.tmEndTime)).Minutes;
						(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nCCMArrive_Temp = objHeat.objHeatCCM.nTarget_BegTemp;
					}
					#endregion Heat Temp Register
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			
		}
		/// <summary>
		/// It calculates the heat temperature change when 
		/// transporting from CCM to CCM
		/// </summary>
		public void TRCCMtoCCMTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRCCMtoCCMTemp Function Called" );

			
			try
			{
				if( ( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM ) &&
					( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.CCM ) )
				{
					TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( mtmClock );
					objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrCCMToCCM * (int) TN.TotalMinutes;
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			
		}
		/// <summary>
		/// It calculates the heat proper temperature at SMU end time
		/// </summary>
		public void TRSMUtoCCMTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRSMUtoCCMTemp Function Called" );

			try
			{
				if( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.SMU )
					if( objHeat.nHeatStage <= (byte)( CConst.HeatStages.hInTRtoCCM ) )
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )&& objHeat.objHeatSMU!=null )
						{
							int	nSMUTemp = objHeat.objHeatSMU.nEstimated_EndTemp;
							int	nDiff =Math.Abs((int)objHeat.objHeatSMU.mnEndActualTemp - nSMUTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nSMULimit ) )
							{
								if(objHeat.objHeatSMU.mnEndActualTemp < nSMUTemp)
									GetAlarmInfo( CConst.PUType.SMU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.SMU, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );

							}
						}

						if( objHeat.nHeatStage == (byte)( CConst.HeatStages.hInTRtoCCM ) )
						{
							TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( mtmClock );

							if( objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU1 )
								objHeat.fBackTemp -= (int) TN.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrDHToCCM;
							//p.s 1395/6/31
							else if( objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU3 )
								objHeat.fBackTemp -= (int) TN.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrDSToCCM;
							else  
								objHeat.fBackTemp -= (int) TN.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrRHToCCM;
						}
						else
						{
							TimeSpan TP = objHeat.objHeatCCM.tmStartTime.Subtract( objHeat.objHeatSMU.tmEndTime );

							if( objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU1 )
								objHeat.fBackTemp -= (int) TP.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrDHToCCM;
								//p.s 1395/6/31
							else if( objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU3 )
								objHeat.fBackTemp -= (int) TP.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrDSToCCM;
							else
								objHeat.fBackTemp -= (int) TP.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrRHToCCM;

							objHeat.objHeatSMU.nEstimated_EndTemp = (int)objHeat.fBackTemp;
							objHeat.objHeatSMU.nTarget_EndTemp = PUEndTempEvaluation( CConst.PUType.SMU ,(int)objHeat.fBackTemp );
							objHeat.fBackTemp = objHeat.objHeatSMU.nTarget_EndTemp;
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog(e.Message+e.StackTrace,(byte)CConst.LogPriority.Error);
			}

		}
				
		/// <summary>
		/// It calculates the heat proper temperature at LF end time
		/// </summary>
		public void TRLFtoCCMTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRLFtoCCMTemp Function Called" );

			try
			{
				if( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.LF )
					if( objHeat.nHeatStage <= (byte)(CConst.HeatStages.hInTRtoCCM ) )
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )&& objHeat.objHeatLF!=null )
						{
							int	nLFTemp = objHeat.objHeatLF.nEstimated_EndTemp;
											
							int	nDiff =Math.Abs((int)objHeat.objHeatLF.mnEndActualTemp - nLFTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLFLimit ) )
							{
								
								if(objHeat.objHeatLF.mnEndActualTemp < nLFTemp)
									GetAlarmInfo( CConst.PUType.LF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.LF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );

							}
						}
						if( objHeat.nHeatStage == (byte)( CConst.HeatStages.hInTRtoCCM ) )
						{
							TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( mtmClock );

							objHeat.fBackTemp -= (int) TN.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
						}
						else
						{
							TimeSpan TP = objHeat.objHeatCCM.tmStartTime.Subtract( objHeat.objHeatLF.tmEndTime );

							objHeat.fBackTemp -= (int) TP.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrLFToCCM;

							objHeat.fBackTemp += nTmpAdjLETandPreHeat_LfExit ;							
							objHeat.fBackTemp += nTmpAdjLadleSkull_LfExit ;

							objHeat.objHeatLF.nEstimated_EndTemp = (int)objHeat.fBackTemp;
							objHeat.objHeatLF.nTarget_EndTemp = PUEndTempEvaluation( CConst.PUType.LF,(int)objHeat.fBackTemp );
							objHeat.fBackTemp = objHeat.objHeatLF.nTarget_EndTemp;

						}
						#region Heat Temp Register
						if(bHtTempRegister)
							(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLfExit_Temp = objHeat.objHeatLF.nTarget_EndTemp;
						#endregion Heat Temp Register
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat proper temperature at AR end time
		/// </summary>
		public void TRARtoCCMTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRARtoCCMTemp Function Called" );


			try
			{
				if( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.ARSTRRING )
					if( objHeat.nHeatStage <= (byte)( CConst.HeatStages.hInTRtoCCM ) )
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )&& objHeat.objHeatAR!=null )
						{
							int	nARTemp = objHeat.objHeatAR.nEstimated_EndTemp;
							int	nDiff =Math.Abs((int)objHeat.objHeatAR.mnEndActualTemp - nARTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nStrringLimit ) )
							{
								if(objHeat.objHeatAR.mnEndActualTemp < nARTemp)
									GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}

						if( objHeat.nHeatStage == (byte)(CConst.HeatStages.hInTRtoCCM ) )
						{
							TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( mtmClock );

							objHeat.fBackTemp -= (int) TN.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrARToCCM;
						}
						else
						{
							TimeSpan TP = objHeat.objHeatCCM.tmStartTime.Subtract( objHeat.objHeatAR.tmEndTime );

							objHeat.fBackTemp -= (int) TP.TotalMinutes*objRawDBInfo.objTiTeLoParams.fTrARToCCM;

							objHeat.objHeatAR.nEstimated_EndTemp = (int)objHeat.fBackTemp;
							objHeat.objHeatAR.nTarget_EndTemp = PUEndTempEvaluation( CConst.PUType.ARSTRRING,(int)objHeat.fBackTemp );
							objHeat.fBackTemp = objHeat.objHeatAR.nTarget_EndTemp;
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat proper temperature at SMU begin time
		/// </summary>
		public void InSMUTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) InSMUTemp Function Called" );

			try
			{
				if( objHeat.objHeatSMU.nPuNo > 0 )
					if( objHeat.nHeatStage < (int)CConst.HeatStages.hInSMU )
					{
						float A=0;

						if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
						{
							int nDHCycle=0;
							for(int i=0;i<nSteelCodeList.Count;i++)
							{
								if(((CSteelCodeStandard)(nSteelCodeList[i])).nIsDH==1)
								{
									if(objHeat.nSteelGrade==((CSteelCodeStandard)(nSteelCodeList[i])).nSteelCode)
									{
										nDHCycle=70;
									}
									else
										nDHCycle=20;
								}
								i++;
							}
//							switch( objHeat.nSteelGrade )
//							{
//								case 1121:
//								case 1122:
//								case 1322:
//									nDHCycle=70;
//									break;
//								default:
//									nDHCycle=20;
//									break;
//							}
/* we could write a stored procedure to join Elements Temp Factor and Elements value for specified PU ,
   StCode and FerroId then multiply each rows together, but that way means n times connection to DB and 
	is time consuming , but in used manner we read all of data for every run ( 1 time ) and search nedded 
	data n times results in faster speed. */
//p.s
							A= nDHCycle * objRawDBInfo.objTiTeLoParams.fDHCycle+objRawDBInfo.objTiTeLoParams.fKinDH +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeSi, CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeSi, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.Graphite, CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
								objRawDBInfo.ExtractWeight( CConst.Materials.Graphite, objHeat.nSteelGrade, CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium, CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium, objHeat.nSteelGrade, CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
								objRawDBInfo.ExtractFactor( CConst.Materials.AlDrop, CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
								objRawDBInfo.ExtractWeight( CConst.Materials.AlDrop, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeVa, CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeVa, objHeat.nSteelGrade, CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeNb, CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeNb, objHeat.nSteelGrade, CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeMo, CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeMo, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeTi, CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeTi, objHeat.nSteelGrade, CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
								objRawDBInfo.objTiTeLoParams.fDHDur * objHeat.objHeatSMU.nDuration +
								objRawDBInfo.ExtractARFactor( CConst.PUType.SMU ) * objRawDBInfo.ExtractARFlow( CConst.PUType.SMU ) *
								objRawDBInfo.ExtractARTime( CConst.PUType.SMU );
						}
						if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
						{
							int nDSCycle=0;

							for(int i=0;i<nSteelCodeList.Count;i++)
							{
								if(((CSteelCodeStandard)(nSteelCodeList[i])).nLIsDS==1)
								{
									if(objHeat.nSteelGrade==((CSteelCodeStandard)(nSteelCodeList[i])).nSteelCode)
									{
										nDSCycle=70;
									}
									else
										nDSCycle=0;
								}
								i++;
							}
//							switch( objHeat.nSteelGrade )
//							{
//								case 1121:
//								case 1122:
//								case 1322:
//									nDSCycle=70;
//									break;
//								default:
//									nDSCycle=20;
//									break;
//							}
							/* we could write a stored procedure to join Elements Temp Factor and Elements value for specified PU ,
							   StCode and FerroId then multiply each rows together, but that way means n times connection to DB and 
								is time consuming , but in used manner we read all of data for every run ( 1 time ) and search nedded 
								data n times results in faster speed. */

							A= nDSCycle * objRawDBInfo.objTiTeLoParams.fDSCycle+objRawDBInfo.objTiTeLoParams.fKinDS +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeSi, CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeSi, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.Graphite, CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.Graphite, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium, CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.AlDrop, CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.AlDrop, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeVa, CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeVa, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeNb, CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeNb, objHeat.nSteelGrade, CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeMo, CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeMo, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeTi, CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeTi, objHeat.nSteelGrade, CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
								objRawDBInfo.objTiTeLoParams.fDSDur * objHeat.objHeatSMU.nDuration +
								objRawDBInfo.ExtractARFactor( CConst.PUType.SMU ) * objRawDBInfo.ExtractARFlow( CConst.PUType.SMU ) *
								objRawDBInfo.ExtractARTime( CConst.PUType.SMU );
						}

						/* For calculating RH*********************************************************************
						else
							A=?
						*/
					
						//951106, A.F: by request of Technical Office the LFT unit Arriving Temperature changed , and it 
						//calculated by Liq. Temperature
						//objHeat.fBackTemp -= A;
						int nSuperHeat = 0;
						for(int i=0;i<nSteelCodeList.Count;i++)
						{
							if(objHeat.nSteelGrade==((CSteelCodeStandard)(nSteelCodeList[i])).nSteelCode)
							{
								if(((CSteelCodeStandard)(nSteelCodeList[i])).nLIsRH==1)
								{
									nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_RHArrive_RHCycle;
								}
								else if(((CSteelCodeStandard)(nSteelCodeList[i])).nLIsDS==1)
								{
									nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_DSArrive_DSCycle;
								}
								else if(((CSteelCodeStandard)(nSteelCodeList[i])).nIsDH==1)
								{
									nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_DHArrive_DHCycle;
								}
							}
						}
						if(nSuperHeat == 0)
						{
							nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_DHArrive_AR_LDHCycle;
						}

						#region Calculating Liquidus Temperature
						
						int T_liq_Total = 0 ;
						CalculatingTLiq(objHeat, out T_liq_Total);

						#endregion Calculating Liquidus Temperature

						objHeat.fBackTemp = T_liq_Total + nSuperHeat;

						objHeat.objHeatSMU.nEstimated_BegTemp = (int)objHeat.fBackTemp;
						objHeat.objHeatSMU.nTarget_BegTemp = PUBegTempEvaluation( CConst.PUType.SMU ,(int)objHeat.fBackTemp );
						objHeat.fBackTemp = objHeat.objHeatSMU.nTarget_BegTemp;
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates heat proper temperature at SMU end time
		/// </summary>
		public void TRSMUtoSMUTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRSMUtoSMUTemp Function Called" );

			try
			{
				if( ( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU) &&
					( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.SMU ) )
				{
					//p.shams 1395/09/03
					if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )&& objHeat.objHeatSMU!=null )
					{
						int	nSMUTemp = objHeat.objHeatSMU.nEstimated_EndTemp;
						int	nDiff =Math.Abs((int)objHeat.objHeatSMU.mnEndActualTemp - nSMUTemp);
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nSMULimit ) )
						{
							if(objHeat.objHeatSMU.mnEndActualTemp < nSMUTemp)
								GetAlarmInfo( CConst.PUType.SMU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
							else
								GetAlarmInfo( CConst.PUType.SMU, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
						}
					}
					TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( mtmClock );
					objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrSMUToSMU;
				
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}

		}	
	
		/// <summary>
		/// It calculates the heat proper temperature at LF end time
		/// </summary>
		public void TRLFtoSMUTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRLFtoSMUTemp Function Called" );

			try
			{
				if( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.LF )
					if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTRtoSMU )
					{			
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )&& objHeat.objHeatLF!=null )
						{
							int	nLFTemp = objHeat.objHeatLF.nEstimated_EndTemp;
											
							int	nDiff =Math.Abs((int)objHeat.objHeatLF.mnEndActualTemp - nLFTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLFLimit ) )
							{
								if(objHeat.objHeatLF.mnEndActualTemp < nLFTemp)
									GetAlarmInfo( CConst.PUType.LF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.LF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
						{
						
							TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( mtmClock );
						
							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
								objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
							else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
								objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;
							else
								objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;
			
						}
						else if(objHeat.objHeatSMU.tmStartTime > objHeat.objHeatLF.tmEndTime)//921127 , A.F added this condition
						{
							TimeSpan TP = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatLF.tmEndTime );
						
							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
								objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
							else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
								objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;
							else
								objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;

							objHeat.fBackTemp += nTmpAdjLETandPreHeat_LfExit ;
                            
							objHeat.fBackTemp += nTmpAdjLadleSkull_LfExit ;
							
							objHeat.objHeatLF.nEstimated_EndTemp = (int)objHeat.fBackTemp;
							objHeat.objHeatLF.nTarget_EndTemp = PUEndTempEvaluation( CConst.PUType.LF, (int)objHeat.fBackTemp );
							objHeat.fBackTemp = objHeat.objHeatLF.nTarget_EndTemp;
						}
						#region Heat Temp Register
						if(bHtTempRegister)
							(arrlst_HeatTmpParams[idxLast] as CHtTmpParams).nLfExit_Temp = objHeat.objHeatLF.nTarget_EndTemp;
						#endregion Heat Temp Register

					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat temperature change when transporting from AR to AR
		/// </summary>
		public void TRARtoARTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRARtoARTemp Function Called" );

			try
			{

				if( ( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR ) &&
					( objHeat.objHeatAR.GetPrePUType() == CConst.PUType.ARSTRRING ) )
				{
					//p.shams 1395/09/03
					if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR )&& objHeat.objHeatAR!=null )
					{
						int	nARTemp = objHeat.objHeatAR.nEstimated_EndTemp;
						int	nDiff =Math.Abs((int)objHeat.objHeatAR.mnEndActualTemp - nARTemp);
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nStrringLimit ) )
						{
							if(objHeat.objHeatAR.mnEndActualTemp < nARTemp)
								GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
							else
								GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
						}
					}
					TimeSpan TN = objHeat.objHeatAR.tmStartTime.Subtract( mtmClock );
					objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToAR;
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}
	
		}
		/// <summary>
		/// It calculates the heat proper temperature at AR end time
		/// </summary>
		public void TRARtoSMUTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRARtoSMUTemp Function Called" );

			try
			{
				if( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.ARSTRRING )
					if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTRtoSMU )	
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )&& objHeat.objHeatAR!=null )
						{
							int	nARTemp = objHeat.objHeatAR.nEstimated_EndTemp;
							int	nDiff =Math.Abs((int)objHeat.objHeatAR.mnEndActualTemp - nARTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nStrringLimit ) )
							{
								if(objHeat.objHeatAR.mnEndActualTemp < nARTemp)
									GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
						{
							TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( mtmClock );
						
							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrARToDH * (int) TN.TotalMinutes;
							else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrARToDS * (int) TN.TotalMinutes;

							else	
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrARToRH * (int) TN.TotalMinutes;
						}
						else
						{
							TimeSpan TP = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatAR.tmEndTime );

							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
								objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToDH;
							else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrARToDS * (int) TP.TotalMinutes;
							else
								objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToRH;

							objHeat.objHeatSMU.nEstimated_EndTemp = (int)objHeat.fBackTemp;
							objHeat.objHeatSMU.nTarget_EndTemp = PUEndTempEvaluation( CConst.PUType.ARSTRRING, (int)objHeat.fBackTemp);
							objHeat.fBackTemp = objHeat.objHeatSMU.nTarget_EndTemp;
						
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat proper temperature at EAF end time
		/// </summary>
		public void TREAFtoSMUTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TREAFtoSMUTemp Function Called" );

			try
			{
				if( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.EAF )
					if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTRtoSMU )	
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU || objHeat.nHeatStage == (int)CConst.HeatStages.hInTapping)&& objHeat.objHeatEAF!=null )
						{
							int	nEAFTemp = objHeat.objHeatEAF.nEstimated_EndTemp;
											
							int	nDiff =Math.Abs((int)objHeat.objHeatEAF.mnEndActualTemp - nEAFTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nEAFLimit ) )
							{
								if(objHeat.objHeatEAF.mnEndActualTemp < nEAFTemp)
									GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
						{
							TimeSpan TP = objHeat.objHeatSMU.tmStartTime.Subtract( mtmClock );

							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrEAFToDH * (int) TP.TotalMinutes;
							else if(objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS)
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrEAFToDS * (int) TP.TotalMinutes;
							else
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrEAFToRH * (int) TP.TotalMinutes;
						}		
						else
						{
							TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatEAF.tmEndTime );
						
							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
								objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToDH;
							else if(objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS)
								objHeat.fBackTemp -= objRawDBInfo.objTiTeLoParams.fTrEAFToDS * (int) TN.TotalMinutes;
							else
								objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToRH;

							objHeat.objHeatEAF.nTarget_EndTemp = (int)objHeat.fBackTemp;
						
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}

		}
		
		/// <summary>
		/// It calculates the heat proper temperature at LF begin time
		/// </summary>
		public void InLFTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) InLFTemp Function Called" );

			try
			{
				
				if( objHeat.objHeatLF.nPuNo>0 )
					if( objHeat.nHeatStage < (int)CConst.HeatStages.hInLF )
					{
						/*
							float A=0;
						A=	objRawDBInfo.objTiTeLoParams.fKinLF + objRawDBInfo.objTiTeLoParams.fLFPowerOnFactor *
							objRawDBInfo.objTiTeLoParams.nLFPowerOn + objRawDBInfo.ExtractARFactor( CConst.PUType.LF ) *
							objRawDBInfo.ExtractARFlow( CConst.PUType.LF ) * objRawDBInfo.ExtractARTime( CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.GraphitePowder, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.GraphitePowder, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.GraphiteRod,CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.GraphiteRod, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeSi, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeSi, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeMnHigh, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeMnHigh, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.AlRod, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.AlRod, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.Lime, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.Lime, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeVa, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeVa, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeCr, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeCr, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeNb, CConst.PUType.LF ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeNb, objHeat.nSteelGrade, CConst.PUType.LF ) +
							objRawDBInfo.objTiTeLoParams.fLFDur * objHeat.objHeatLF.nDuration;
						
					
						objHeat.fBackTemp -= A;
						*/
 
						#region Calculating Liquidus Temperature
						
						int T_liq_Total = 0 ;
						CalculatingTLiq(objHeat, out T_liq_Total);

						#endregion Calculating Liquidus Temperature
						
						int nSuperHeat = 0;
						for(int i=0;i<nSteelCodeList.Count;i++)
						{
							if(objHeat.nSteelGrade==((CSteelCodeStandard)(nSteelCodeList[i])).nSteelCode)
							{
								if(((CSteelCodeStandard)(nSteelCodeList[i])).nLIsRH==1)
								{
									nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_RHArrive_RHCycle;
								}
								else if(((CSteelCodeStandard)(nSteelCodeList[i])).nLIsDS==1)
								{
									nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_DSArrive_DSCycle;
								}
								else if(((CSteelCodeStandard)(nSteelCodeList[i])).nIsDH==1)
								{
									nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_DHArrive_DHCycle;
								}
							}
						}
						if(nSuperHeat == 0)
						{
							nSuperHeat = objRawDBInfo.objTiTeLoParams.nSuperHeat_LFArrive_LFCycle;
						}
						objHeat.fBackTemp = T_liq_Total + nSuperHeat;
					
						objHeat.objHeatLF.nEstimated_BegTemp = (int)objHeat.fBackTemp;
						objHeat.objHeatLF.nTarget_BegTemp = PUBegTempEvaluation( CConst.PUType.LF ,(int)objHeat.fBackTemp );
						objHeat.fBackTemp = objHeat.objHeatLF.nTarget_BegTemp;
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!=0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat temperature change when transporting from LF to LF
		/// </summary>
		public void TRLFtoLFTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!= 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRLFtoLFTemp Function Called" );

			try
			{
				if( ( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF ) &&
					( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.LF ) )
				{
					//p.shams 1395/09/03
					if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )&& objHeat.objHeatLF!=null )
					{
						int	nLFTemp = objHeat.objHeatLF.nEstimated_EndTemp;
											
						int	nDiff =Math.Abs((int)objHeat.objHeatLF.mnEndActualTemp - nLFTemp);
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLFLimit ) )
						{
							if(objHeat.objHeatLF.mnEndActualTemp < nLFTemp)
								GetAlarmInfo( CConst.PUType.LF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
							else
								GetAlarmInfo( CConst.PUType.LF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
						}
					}
					TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( mtmClock );
					objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToLF;
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!= 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace, (byte)CConst.LogPriority.Error );
			}
	
		}
		/// <summary>
		/// It calculates the heat temperature change when transporting from CCM to LF
		/// </summary>
		public void BacktoLFfromCCMTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 )!= 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) BacktoLFfromCCMTemp Function Called" );

			try
			{
				if( ( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF ) &&
					( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.CCM ) )
				{

					TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( mtmClock );
					objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
				
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
	
		}
		/// <summary>
		/// It calculates the heat temperature change when transporting from SMU to LF
		/// </summary>
		public void BacktoLFfromSMUTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) BacktoLFfromSMUTemp Function Called" );

			try
			{
				if( ( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF ) &&
					( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.SMU ) )
				{

					TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( mtmClock );
				
					if( objHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU1 )
						objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
					else if( objHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU3 )
						objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;
					else 
						objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
	
		}
		
		/// <summary>
		/// It calculates the heat proper temperature at AR end time
		/// </summary>
		public void TRARtoLFTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TRARtoLFTemp Function Called" );

			try
			{
				if( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.ARSTRRING )
					if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTRtoLF )	
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )&& objHeat.objHeatAR!=null )
						{
							int	nARTemp = objHeat.objHeatAR.nEstimated_EndTemp;
							int	nDiff =Math.Abs((int)objHeat.objHeatAR.mnEndActualTemp - nARTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nStrringLimit) )
							{
								if(objHeat.objHeatAR.mnEndActualTemp < nARTemp)
									GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.ARSTRRING, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
						{
							TimeSpan TP = objHeat.objHeatLF.tmStartTime.Subtract( mtmClock );
							objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToLF;
						}
						else
						{
							TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatAR.tmEndTime );

							objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToLF;
							objHeat.objHeatAR.nEstimated_EndTemp = (int)objHeat.fBackTemp;
							objHeat.objHeatAR.nTarget_EndTemp = PUEndTempEvaluation( CConst.PUType.ARSTRRING,(int)objHeat.fBackTemp );
							objHeat.fBackTemp = objHeat.objHeatAR.nTarget_EndTemp;
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat proper temperature at EAF end time
		/// </summary>
		public void TREAFtoLFTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TREAFtoLFTemp Function Called" );

			try
			{
				if( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.EAF )
					if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTRtoLF )	
					{
						//p.shams 1395/09/03
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF || objHeat.nHeatStage == (int)CConst.HeatStages.hInTapping)&& objHeat.objHeatEAF!=null )
						{
							int	nEAFTemp = objHeat.objHeatEAF.nEstimated_EndTemp;
											
							int	nDiff =Math.Abs((int)objHeat.objHeatEAF.mnEndActualTemp - nEAFTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nEAFLimit ) )
							{
								if(objHeat.objHeatEAF.mnEndActualTemp < nEAFTemp)
									GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
						{
							TimeSpan TP = objHeat.objHeatLF.tmStartTime.Subtract( mtmClock );
							objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToLF;
						}
						else
						{
							TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatEAF.tmEndTime );

							objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToLF;
							objHeat.objHeatEAF.nTarget_EndTemp = (int)objHeat.fBackTemp;
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat proper temperature at AR begin time
		/// </summary>
		public void InARTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) InARTemp Function Called" );

			try
			{
				if( objHeat.objHeatAR.nPuNo>0 )
					if( objHeat.nHeatStage < (int)CConst.HeatStages.hInAR )
					{
						float A;
					
						A=	objRawDBInfo.objTiTeLoParams.fKinAR + objRawDBInfo.objTiTeLoParams.fARDur *
							objHeat.objHeatAR.nDuration + objRawDBInfo.ExtractARFactor( CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractARFlow( CConst.PUType.ARSTRRING ) * objRawDBInfo.ExtractARTime( CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeSi,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeSi,objHeat.nSteelGrade,CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.Graphite,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.Graphite,objHeat.nSteelGrade,CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium,objHeat.nSteelGrade,CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.AlDrop,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.AlDrop,objHeat.nSteelGrade,CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeVa,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeVa,objHeat.nSteelGrade,CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeTi,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeTi,objHeat.nSteelGrade,CConst.PUType.ARSTRRING ) +
							objRawDBInfo.ExtractFactor( CConst.Materials.FeNb,CConst.PUType.ARSTRRING ) *
							objRawDBInfo.ExtractWeight( CConst.Materials.FeNb,objHeat.nSteelGrade,CConst.PUType.ARSTRRING );


						objHeat.fBackTemp -= A;
						objHeat.objHeatAR.nEstimated_BegTemp = (int)objHeat.fBackTemp;
						objHeat.objHeatAR.nTarget_BegTemp = PUBegTempEvaluation( CConst.PUType.ARSTRRING, (int)objHeat.fBackTemp );
						objHeat.fBackTemp = objHeat.objHeatAR.nTarget_BegTemp;
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the heat proper temperature at EAF end time
		/// </summary>
		public void TREAFtoARTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) TREAFtoARTemp Function Called" );

			try
			{
				if( objHeat.objHeatAR.GetPrePUType() == CConst.PUType.EAF )
					if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTRtoAR  )	
					{
						//p.shams
						if((objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR || objHeat.nHeatStage == (int)CConst.HeatStages.hInTapping)&& objHeat.objHeatEAF!=null )

						{
							int	nEAFTemp = objHeat.objHeatEAF.nEstimated_EndTemp;
											
							int	nDiff =Math.Abs((int)objHeat.objHeatEAF.mnEndActualTemp - nEAFTemp);
							if( !( nDiff < objRawDBInfo.objTiTeLoParams.nEAFLimit ) )
							{
								if(objHeat.objHeatEAF.mnEndActualTemp < nEAFTemp)
									GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								else
									GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );

							}
						}

						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR )
						{
							TimeSpan TP = objHeat.objHeatAR.tmStartTime.Subtract( mtmClock );
							objHeat.fBackTemp -= (int) TP.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToAR;
						}
						else
						{
							TimeSpan TN = objHeat.objHeatAR.tmStartTime.Subtract( objHeat.objHeatEAF.tmEndTime );

							objHeat.fBackTemp -= (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToAR;
							objHeat.objHeatEAF.nTarget_EndTemp = (int)objHeat.fBackTemp;
						
						}
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It adjust the heat temperature after EAF and LF
		/// </summary>
		public void InEAFTemp()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) InEAFTemp Function Called" );
			
			try
			{
//				if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTapping ||
//					( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF &&
//					((int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF1 ||
//					(int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF2 || (int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF3 ||
//					(int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF4 || (int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF5 ||
//					(int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF6 || (int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF7 ||
//					(int)objHeat.objHeatLF.nPrePuNo==(int)CConst.PUID.EAF8)
//					)	)
//					
//				{
//					if(objHeat.objHeatEAF!=null )
//					{
//						int	nEAFTemp = objHeat.objHeatEAF.nEstimated_EndTemp;
//				
//						int	nDiff =Math.Abs((int)objHeat.objHeatEAF.mnEndActualTemp - nEAFTemp);
//						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLimit ) )
//						{
//							GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
//						}
//					}
//				}
				if( objHeat.nHeatStage <= (int)CConst.HeatStages.hInTapping ) //A.F 880810 modified from '<' to '<='
				{
					int nEAFTemp = 0;
					int nDiff = 0;
					float fRefractory = 0;

					objHeat.fBackTemp -=    objRawDBInfo.objTiTeLoParams.fKinTap +
						objRawDBInfo.objTiTeLoParams.fTapDur * objHeat.objHeatEAF.nDuration +
						objRawDBInfo.ExtractARFactor( CConst.PUType.EAF ) *
						objRawDBInfo.ExtractARFlow( CConst.PUType.EAF ) *
						objRawDBInfo.ExtractARTime( CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.CAOAl2O3,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.CAOAl2O3,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeSi,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeSi,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeMnHigh,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeMnHigh,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeMnMedium,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeMnMedium,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.Graphite,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.Graphite,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.LadleLime,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.LadleLime,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.AlDrop,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.AlDrop,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.AlIngot,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.AlIngot,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.AlRod,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.AlRod,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.AlSpheral,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.AlSpheral,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeMnLow,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeMnLow,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.Cu,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.Cu,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeCr,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeCr,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.Ni,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.Ni,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeP,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeP,objHeat.nSteelGrade,CConst.PUType.EAF )+
						objRawDBInfo.ExtractFactor( CConst.MaterialsStd.FeMo,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.MaterialsStd.FeMo,objHeat.nSteelGrade,CConst.PUType.EAF );
	
					if( !objHeat.bNewLadle )
						objRawDBInfo.objTiTeLoParams.fNewLadleTempDrop = 0;

					switch( objHeat.nLadleRefractory )
					{
						case (int)CConst.LadleRefractory.Alomina:
							fRefractory = objRawDBInfo.objTiTeLoParams.fLadleRefAlomina;
							break;
						case (int)CConst.LadleRefractory.Dolomit:
							fRefractory = objRawDBInfo.objTiTeLoParams.fLadleRefDolomit;
							break;
						case (int)CConst.LadleRefractory.Magnesite:
							fRefractory = objRawDBInfo.objTiTeLoParams.fLadleRefMagnesite;
							break;
						case (int)CConst.LadleRefractory.Speanel:
							fRefractory = objRawDBInfo.objTiTeLoParams.fLadleRefSpeanel;
							break;
					}
					
					objHeat.fBackTemp += nTmpAdjLETandPreHeat_Tap ;
					
					objHeat.fBackTemp += nTmpAdjLadleSkull_Tap ;
					
					objHeat.fBackTemp -= /*objRawDBInfo.objTiTeLoParams.fLadleEmptySituation * objHeat.nLadleEmptyTime + 
						objRawDBInfo.objTiTeLoParams.fLadleSkull * objHeat.nLadleSkull +	
						objRawDBInfo.objTiTeLoParams.fLadlePreHeating * objHeat.nLadelPreHeatingTime + */
						//951029 by A.F : + objRawDBInfo.objTiTeLoParams.fLadleWait * objHeat.nLadleWait
						+fRefractory +
						objRawDBInfo.objTiTeLoParams.fNewLadleTempDrop;
	
					nEAFTemp = (int)objHeat.fBackTemp;
					objHeat.objHeatEAF.nEstimated_EndTemp = (int)objHeat.fBackTemp;
					if( objHeat.objHeatLF.nPuNo != 0 )
					{
						if( nEAFTemp < objRawDBInfo.objTiTeLoParams.nMinTapLFEndTemp )
						{
							nEAFTemp = objRawDBInfo.objTiTeLoParams.nMinTapLFEndTemp;
							nDiff = objRawDBInfo.objTiTeLoParams.nMinTapLFEndTemp - (int)objHeat.fBackTemp;
							
							//Computing about increasing temp in LF and its alarm
							//p.shams 1395/09/03
							//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
						else if( nEAFTemp > objRawDBInfo.objTiTeLoParams.nMaxTapLFEndTemp )
						{
							nEAFTemp = objRawDBInfo.objTiTeLoParams.nMaxTapLFEndTemp;
							nDiff = (int)objHeat.fBackTemp - nEAFTemp;

							//p.shams 1395/09/03
							//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
						}
					}
						//p.s 1395/08/23 check for smus
					else if(objHeat.objHeatSMU.nPuNo !=0)
					{
						if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DH)
						{
							DataView dv_temp = new DataView(objRawDBInfo.dt_StlGrd_DH_real);
							int n = -1;
							dv_temp.Sort = "Fts_SteelCode";
							n=dv_temp.Find((object)objHeat.nSteelGrade);
							if(n != -1)
							{
								////////////////////////////////////////////////////////////////////////////////////////////////////////////////
								if( nEAFTemp < objRawDBInfo.objTiTeLoParams.nMinTapDHTemp )
								{
									nEAFTemp = objRawDBInfo.objTiTeLoParams.nMinTapDHTemp;
									nDiff = objRawDBInfo.objTiTeLoParams.nMinTapDHTemp - (int)objHeat.fBackTemp;
							
									//p.shams 1395/09/03
									//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								}
								else if( nEAFTemp > objRawDBInfo.objTiTeLoParams.nMaxTapDHTemp )
								{
									nEAFTemp = objRawDBInfo.objTiTeLoParams.nMaxTapDHTemp;
									nDiff = (int)objHeat.fBackTemp-nEAFTemp;

									//p.shams 1395/09/03
									//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
								}
								////////////////////////////////////////////////////////////////////////////////////////////////////////////////
							}
							else
							{

								if( nEAFTemp < objRawDBInfo.objTiTeLoParams.nMinTapSMUEndTemp )
								{
									nEAFTemp = objRawDBInfo.objTiTeLoParams.nMinTapSMUEndTemp;
									nDiff = objRawDBInfo.objTiTeLoParams.nMinTapSMUEndTemp - (int)objHeat.fBackTemp;
							
									//p.shams 1395/09/03
									//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								}
								else if( nEAFTemp > objRawDBInfo.objTiTeLoParams.nMaxTapSMUEndTemp )
								{
									nEAFTemp = objRawDBInfo.objTiTeLoParams.nMaxTapSMUEndTemp;
									nDiff = (int)objHeat.fBackTemp-nEAFTemp;

									//p.shams 1395/09/03
									//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
								}
							}
						}
						if(objHeat.objHeatSMU.nPuNo==(int) CConst.SMUType.RH)
						{
							if( nEAFTemp < objRawDBInfo.objTiTeLoParams.nMinTapRHTemp )
							{
								nEAFTemp = objRawDBInfo.objTiTeLoParams.nMinTapRHTemp;
								nDiff = objRawDBInfo.objTiTeLoParams.nMinTapRHTemp - (int)objHeat.fBackTemp;
							
								//p.shams 1395/09/03
								//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
							}
							else if( nEAFTemp > objRawDBInfo.objTiTeLoParams.nMaxTapRHTemp )
							{
								nEAFTemp = objRawDBInfo.objTiTeLoParams.nMaxTapRHTemp;
								nDiff = (int)objHeat.fBackTemp-nEAFTemp;

								//p.shams 1395/09/03
								//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
							}
						}
						else if(objHeat.objHeatSMU.nPuNo==(int) CConst.SMUType.DS)
						{
							
								if( nEAFTemp < objRawDBInfo.objTiTeLoParams.nMinTapEnd_DS )
								{
									nEAFTemp = objRawDBInfo.objTiTeLoParams.nMinTapEnd_DS;
									nDiff = objRawDBInfo.objTiTeLoParams.nMinTapEnd_DS - (int)objHeat.fBackTemp;
							
									//p.shams 1395/09/03
									//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
								}
								else if( nEAFTemp > objRawDBInfo.objTiTeLoParams.nMaxTapEnd_DS )
								{
									nEAFTemp = objRawDBInfo.objTiTeLoParams.nMaxTapEnd_DS;
									nDiff = (int)objHeat.fBackTemp-nEAFTemp;

									//p.shams 1395/09/03
									//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
								}
							
						}
					
					}
					else
					{
						if( nEAFTemp < objRawDBInfo.objTiTeLoParams.nMinTapSMUEndTemp )
						{
							nEAFTemp = objRawDBInfo.objTiTeLoParams.nMinTapSMUEndTemp;
							nDiff = objRawDBInfo.objTiTeLoParams.nMinTapSMUEndTemp - (int)objHeat.fBackTemp;
							
							//p.shams 1395/09/03
							//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
						else if( nEAFTemp > objRawDBInfo.objTiTeLoParams.nMaxTapSMUEndTemp )
						{
							nEAFTemp = objRawDBInfo.objTiTeLoParams.nMaxTapSMUEndTemp;
							nDiff = (int)objHeat.fBackTemp-nEAFTemp;

							//p.shams 1395/09/03
							//GetAlarmInfo( CConst.PUType.EAF, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
						}
					}
					objHeat.objHeatEAF.nTarget_EndTemp = nEAFTemp;
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It evaluates endtemp of each PU according to standards
		/// </summary>
		/// <param name="PU">PU Type</param>
		/// <param name="EndTemp">Input EndTemp</param>
		/// <returns>Evaluated EndTemp</returns>
		public int PUEndTempEvaluation(CConst.PUType PU,int nTarget_EndTemp)
		{
			int nDiff = 0;
			int nMin_Temp = 0;
			int nMax_Temp = 0;

			try
			{

				if(PU==CConst.PUType.LF && objHeat.objHeatLF.nPuNo != 0 )
				{
					nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinLMFEndLFTemp;
					nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxLMFEndLFTemp;
				}		
				else if(PU==CConst.PUType.SMU &&objHeat.objHeatSMU.nPuNo != 0)
				{
					if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.RH)
					{
						nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinEnd_RH;
						nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxEnd_RH;
					}
					else if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DS)
					{
						nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinDSEnd_DS;
						nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxDSEnd_DS;
					}
					else if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DH)
					{
						DataView dv_temp = new DataView(objRawDBInfo.dt_StlGrd_DH_real);
						int n = -1;
						dv_temp.Sort = "Fts_SteelCode";
						n=dv_temp.Find((object)objHeat.nSteelGrade);
						if(n != -1)
						{
							nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinEnd_DH;
							nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxEnd_DH;
						}
						else
						{
							nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinLMFEndSMUTemp;
							nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxLMFEndSMUTemp;
						}

					}
					
				}
//				else
//				{
//					nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinLMFEndSMUTemp;
//					nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxLMFEndSMUTemp;
//				}

				if(nTarget_EndTemp < nMin_Temp)
				{
					nDiff = nMin_Temp - nTarget_EndTemp;
					if(PU==CConst.PUType.EAF)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nEAFLimit ) )
						{
							nTarget_EndTemp = nMin_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.LF)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLFLimit ) )
						{
							nTarget_EndTemp = nMin_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)!=(int) CConst.SMUType.DS)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nSMULimit ) )
						{
							nTarget_EndTemp = nMin_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DS)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nDSLimit ) )
						{
							nTarget_EndTemp = nMin_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.ARSTRRING )
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nStrringLimit ) )
						{
							nTarget_EndTemp = nMin_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.CCM )
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLimit ) )
						{
							nTarget_EndTemp = nMin_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
//					if( !( nDiff < objRawDBInfo.objTiTeLoParams.nSMULimit ) )
//					{
//						nTarget_EndTemp = nMin_Temp;
//						SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Cold );
//						//p.shams 1395/09/03
//						//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
//					}
				}
				else if( nTarget_EndTemp > nMax_Temp )
				{
					nDiff = nTarget_EndTemp - nMax_Temp;
					if(PU==CConst.PUType.EAF)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nEAFLimit ) )
						{
							nTarget_EndTemp = nMax_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.LF)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLFLimit ) )
						{
							nTarget_EndTemp = nMax_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)!=(int) CConst.SMUType.DS)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nSMULimit ) )
						{
							nTarget_EndTemp = nMax_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DS)
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nDSLimit ) )
						{
							nTarget_EndTemp = nMax_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.ARSTRRING )
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nStrringLimit ) )
						{
							nTarget_EndTemp = nMax_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}
					else if(PU==CConst.PUType.CCM )
					{
						if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLimit ) )
						{
							nTarget_EndTemp = nMax_Temp;
							//SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
							//p.shams 1395/09/03
							//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Cold, CConst.AlarmPosition.PUEnd );
						}
					}

//					if( !( nDiff < objRawDBInfo.objTiTeLoParams.nLimit ) )
//					{
//						nTarget_EndTemp = nMax_Temp;
//						SetMaxMinAlarm( PU, nDiff, CConst.EAlarmType.Hot );
//						//p.shams 1395/09/03
//						//GetAlarmInfo( PU, nDiff, CConst.EAlarmType.Hot, CConst.AlarmPosition.PUEnd );
//					}
				}
				return nTarget_EndTemp;
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog( ex.Message,(byte)CConst.LogPriority.Error );
				return 0;
			}
		}
		public int PUBegTempEvaluation( CConst.PUType PU, int nTarget_BegTemp )
		{
			int nDiff = 0;
			int nMin_Temp = 0;
			int nMax_Temp = 0;
			//int nPUNo = 0;

			try
			{
				//nPUNo = ConvertPUNumber( PU );

				if( PU==CConst.PUType.LF &&objHeat.objHeatLF.nPuNo != 0 )
				{
					nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinLMFBegLFTemp;
					nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxLMFBegLFTemp;
				}
				else if(PU==CConst.PUType.SMU &&objHeat.objHeatSMU.nPuNo != 0)
				{
					if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.RH)
					{
						nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinBeg_RH;
						nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxBeg_RH;
					}
					else if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DS)
					{
						nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinDSBeg_DS;
						nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxDSBeg_DS;
					}
					else if((objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DH)
					{
						DataView dv_temp = new DataView(objRawDBInfo.dt_StlGrd_DH_real);
						int n = -1;
						dv_temp.Sort = "Fts_SteelCode";
						n=dv_temp.Find((object)objHeat.nSteelGrade);
						if(n != -1)
						{
							nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinBeg_DH;
							nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxBeg_DH;
						}
						else
						{
							nMin_Temp = objRawDBInfo.objTiTeLoParams.nMinLMFBegSMUTemp;
							nMax_Temp = objRawDBInfo.objTiTeLoParams.nMaxLMFBegSMUTemp;
						}

					}
					
				}

				if( nTarget_BegTemp < nMin_Temp )
				{
					nDiff = nMin_Temp - nTarget_BegTemp;
					if(PU==CConst.PUType.EAF)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nEAFLimit)
							nTarget_BegTemp = nMin_Temp;

					}
					else if(PU==CConst.PUType.LF)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nLFLimit)
							nTarget_BegTemp = nMin_Temp;
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)!=(int) CConst.SMUType.DS)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nSMULimit)
							nTarget_BegTemp = nMin_Temp;
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DS)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nDSLimit)
							nTarget_BegTemp = nMin_Temp;
					}
					else if(PU==CConst.PUType.ARSTRRING)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nStrringLimit)
							nTarget_BegTemp = nMin_Temp;
					}
//					if( nDiff > objRawDBInfo.objTiTeLoParams.nLimit )
//					{
//						//p.shams 1395/09/03
//						//if(PU == CConst.PUType.LF)
//							//GetAlarmInfo(PU,nDiff,CConst.EAlarmType.Cold, CConst.AlarmPosition.PUBeg);
//					}
				}
				else if( nTarget_BegTemp > nMax_Temp )
				{
					nDiff = nTarget_BegTemp - nMax_Temp;
					if(PU==CConst.PUType.EAF)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nEAFLimit)
							nTarget_BegTemp = nMax_Temp;

					}
					else if(PU==CConst.PUType.LF)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nLFLimit)
							nTarget_BegTemp = nMax_Temp;
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)!=(int) CConst.SMUType.DS)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nSMULimit)
							nTarget_BegTemp = nMax_Temp;
					}
					else if(PU==CConst.PUType.SMU && (objHeat.objHeatSMU.nPuNo)==(int) CConst.SMUType.DS)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nDSLimit)
							nTarget_BegTemp = nMax_Temp;
					}
					else if(PU==CConst.PUType.ARSTRRING)
					{
						if(nDiff > objRawDBInfo.objTiTeLoParams.nStrringLimit)
							nTarget_BegTemp = nMax_Temp;
					}




//					if( nDiff > objRawDBInfo.objTiTeLoParams.nLimit )
//					{
//						nTarget_BegTemp = nMax_Temp;
//						//p.shams 1395/09/03
//						//if(PU == CConst.PUType.LF)
//							//GetAlarmInfo(PU,nDiff,CConst.EAlarmType.Hot, CConst.AlarmPosition.PUBeg);
//					}
				}
				return nTarget_BegTemp;
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog( ex.Message,(byte)CConst.LogPriority.Error );
				return 0;
			}
		}
		/// <summary>
		/// Gets heat alarm information for sending alarm  
		/// </summary>
		/// <param name="nDiff"></param>
		/// <param name="Type"></param>
		/// <returns></returns>
		public void GetAlarmInfo(CConst.PUType nPUType,int nDiff,CConst.EAlarmType Type, CConst.AlarmPosition nPos)
		{
			return;//4000130,A.F: to eliminate generation of Alarms on heats, this command was added

			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) GetAlarmInfo Function Called" );

			CHeatAlarm objHeatAlarm = new CHeatAlarm();
			try
			{
				int nPUNo = 0;
				switch( nPUType )
				{
					case CConst.PUType.EAF:
						nPUNo = objHeat.objHeatEAF.nPuNo;
						break;
					case CConst.PUType.ARSTRRING:
						nPUNo = objHeat.objHeatAR.nPuNo + 8;//evaluating number to PU number
						break;
					case CConst.PUType.LF:
						nPUNo = objHeat.objHeatLF.nPuNo + 16;
						if(objHeat.objHeatLF.nPuNo==7)
							nPUNo = 30;
						if(objHeat.objHeatLF.nPuNo==8)
							nPUNo = 31;
						break;
					case CConst.PUType.SMU:
						nPUNo = objHeat.objHeatSMU.nPuNo + 22;
						if(objHeat.objHeatSMU.nPuNo==3)
							nPUNo = 32;
						
						break;
					default:
						nPUNo = objHeat.objHeatCCM.nPuNo + 24;
						break;
				}
				
				objHeatAlarm.lDailyLineNo = objHeat.lDailyLineNo;

				objHeatAlarm.nPUNo = nPUNo;
				objHeatAlarm.nDiff = nDiff;
				objHeatAlarm.nAlarmType = (int)Type;
				objHeatAlarm.nAlarmPosition = (int)nPos;
				
				CTiTeLoBusiness.mobjTelTtHm001.objHeatAlarm.Add( objHeatAlarm );
				
			}
			catch( Exception ex )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1 ) != 0 )
				{
					mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp)Error in getting alarm info",
						(byte)CConst.LogPriority.Error );
					mpCommLayer.WriteLog( ex.Message,(byte)CConst.LogPriority.Error );
				}
			}
		}
		/// <summary>
		/// converts number of each PU to absolute number
		/// </summary>
		/// <param name="nPUType">type of PU</param>
		/// <returns>absolute PU number</returns>
		private int ConvertPUNumber(CConst.PUType nPUType, int PUNo)
		{
			int nPUNo = 0;
			switch( nPUType )
			{
				case CConst.PUType.EAF:
					nPUNo = objHeat.objHeatEAF.nPuNo;
					break;
				case CConst.PUType.ARSTRRING:
					nPUNo = objHeat.objHeatAR.nPuNo + 8;//evaluating number to PU number
					break;
				case CConst.PUType.LF:
					nPUNo = objHeat.objHeatLF.nPuNo + 16;
					if(PUNo==7)
						nPUNo = 30;
					if(PUNo==8)
						nPUNo = 31;
					break;
				case CConst.PUType.SMU:
					nPUNo = objHeat.objHeatSMU.nPuNo + 22;
					if(PUNo==3)
						nPUNo = 32;
						
					break;
				default:
					nPUNo = objHeat.objHeatCCM.nPuNo + 24;
					break;
			}
			return nPUNo;
		}
		/// <summary>
		/// Sets MaxMinAlarm for specified PU
		/// </summary>
		/// <param name="PU"></param>
		/// <param name="Diff"></param>
		private void SetMaxMinAlarm(CConst.PUType PU , int Diff , CConst.EAlarmType Type)
		{
			switch( PU )
			{
				case CConst.PUType.EAF:
					objHeat.objHeatEAF.nMax_Min_Alarm = Diff;
					objHeat.objHeatEAF.nAlarmType = Type;
					break;
				case CConst.PUType.ARSTRRING:
					objHeat.objHeatAR.nMax_Min_Alarm = Diff;
					objHeat.objHeatAR.nAlarmType = Type;
					break;
				case CConst.PUType.LF:
					objHeat.objHeatLF.nMax_Min_Alarm = Diff;
					objHeat.objHeatLF.nAlarmType = Type;
					break;
				case CConst.PUType.SMU:
					objHeat.objHeatSMU.nMax_Min_Alarm = Diff;
					objHeat.objHeatSMU.nAlarmType = Type;
					break;
				case CConst.PUType.CCM:
					objHeat.objHeatCCM.nMax_Min_Alarm = Diff;
					objHeat.objHeatCCM.nAlarmType = Type;
					break;
			}
		}

		/// <summary>
		/// Check TmpAdj_ArStr_OnTurret
		/// </summary>
		/// <returns></returns>
		private int GetTmpAdj_ArStr_OnTurret()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CBackwardCalTemp) GetTmpAdj_ArStr_OnTurret Function Called" );
			
			int TmpAdj = 0 ;
			int TmpAdj_Final = 0 ;
			try
			{
				#region Ladle Thermal Status
				if(nLadleThermalSts == (int)CConst.Ladle_Thermal_Sts.Extra_Cold )
				{
					TmpAdj = objEntityMng.ReadTmpAdj_ArStr_OnTurret(CConst.ArStrOnTurrt.Extra_Cold_Ladle) ;
					TmpAdj_Final = TmpAdj ;
				}
				else if( nLadleThermalSts == (int)CConst.Ladle_Thermal_Sts.Ultra_Cold )
				{
					TmpAdj = objEntityMng.ReadTmpAdj_ArStr_OnTurret(CConst.ArStrOnTurrt.Ultra_Cold_Ladle) ;
					if(TmpAdj_Final < TmpAdj)
						TmpAdj_Final = TmpAdj ;
				}
				#endregion Ladle Thermal Status

				#region Fly or First Heats
				
				if( objHeat.objHeatCCM.nRunSeq == 1 )/*||
					objHeat.IsFlyTundish( objHeat.lDailyLineNo ) )*/ //A.F set to comment because 
												                     //one heat with tundish sequence equal 2 
																	 //and with 10 minutes Preparation suppose as Fly Tundish 
				{
					TmpAdj = objEntityMng.ReadTmpAdj_ArStr_OnTurret(CConst.ArStrOnTurrt.Fly_Frist_Heat) ;
					if(TmpAdj_Final < TmpAdj)
						TmpAdj_Final = TmpAdj ;
				}

				#endregion Fly or First Heats

				#region Lf Exit to Gate Open

				TimeSpan ts = objHeat.objHeatCCM.tmStartTime.Subtract(objHeat.objHeatLF.tmEndTime) ;
				if(ts.TotalMinutes > 30 && ts.TotalMinutes < 45)
				{
					TmpAdj = objEntityMng.ReadTmpAdj_ArStr_OnTurret(CConst.ArStrOnTurrt._30_LfExittoGateOpen_45) ; ;
					if(TmpAdj_Final < TmpAdj)
						TmpAdj_Final = TmpAdj ;
				}
				#endregion Lf Exit to Gate Open
			}
			catch(Exception e)
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( "GetTmpAdj_ArStr_OnTurret error : "+e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return TmpAdj_Final ;
		
		}
		private void CalculatingTLiq(DataLayer.CHeat objHeat, out int T_liq_Total)
		{
			try
			{
				int T_liq_Min = 0;
				int T_liq_Max = 0;
				double Al = 0;
				double C = 0;
				double Si = 0;
				double Mn = 0;
				double P = 0;
				double S = 0;
				double Ni = 0;
				double Cr = 0;
				double Cu = 0;

				foreach( DataRow dr in objHeat.objHeatElement.Rows )
				{
					switch( ( CConst.ElementIds )( dr["Ftstf_ElementId"] ) )
					{
						case CConst.ElementIds.Al:
							Al = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.C:
							C = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.Cr:
							Cr = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.Cu:
							Cu = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.Mn:
							Mn = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.Ni:
							Ni = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.P:
							P = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.S:
							S = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
						case CConst.ElementIds.Si:
							Si = Convert.ToDouble( dr["Ftstf_LowVal"] );
							break;
							
					}
				}
				T_liq_Min = 1538 - (int)( 55*C + 80*C*C + 13*Si +
					5*Mn + 30*(P+S) + 4*Ni + 1.5*Cr + 5*Cu + 37*Al );// value based on percent

				foreach( DataRow dr in objHeat.objHeatElement.Rows )
				{
					switch( ( CConst.ElementIds )( dr["Ftstf_ElementId"] ) )
					{
						case CConst.ElementIds.Al:
							Al = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.C:
							C = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.Cr:
							Cr = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.Cu:
							Cu = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.Mn:
							Mn = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.Ni:
							Ni = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.P:
							P = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.S:
							S = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
						case CConst.ElementIds.Si:
							Si = Convert.ToDouble( dr["Ftstf_HighVal"] );
							break;
							
					}
				}
				T_liq_Max = 1538 - (int)( 55*C + 80*C*C + 13*Si +
					5*Mn + 30*(P+S) + 4*Ni + 1.5*Cr + 5*Cu + 37*Al );

				T_liq_Total = ( T_liq_Max + T_liq_Min )/2;
			}
			catch(Exception exp)
			{
				mpCommLayer.WriteLog( "error in CalculatingTLiq(): "+exp.Message+exp.StackTrace,(byte)CConst.LogPriority.Error );
				T_liq_Total = 0;
			}
		}

		#endregion
	}
}
