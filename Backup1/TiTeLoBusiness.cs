using System;
using System.Data;
using System.Collections;
using CmnTelSteelShop;

namespace PCSTTL.BusinessLayer
{
	/// <summary>
	/// This class does the business logic of TiTeLo model function after receiving 
	/// a telegram requesting temperature calculation to the model, this class calls 
	/// the necessary process functions utilizing its objects
	/// </summary>
	public class CTiTeLoBusiness
	{
		#region Fields
		private static string mstrVersion = "1.0";
		private DataLayer.CHeat mobjCurrentHeat;
		private CBackwardCalTemp mobjBackwardCalTemp;
		private CClockCalTemp mobjClockCalTemp;
		private DataLayer.CEntityManager mobjEntityManager;
		private CCommLayer mpCommLayer;
		public static CTelTtHm001 mobjTelTtHm001;
		public bool bHeatTempRegister;
		ArrayList objTsteelcodeList=new ArrayList();

		#endregion

		#region Constructor
		public CTiTeLoBusiness(CCommLayer pobjCommLayer)
		{
			mstrVersion = "CTiTeLoBusiness Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			mobjCurrentHeat = new DataLayer.CHeat( mpCommLayer );
			mobjBackwardCalTemp = new CBackwardCalTemp( mpCommLayer );
			mobjClockCalTemp = new CClockCalTemp( mpCommLayer );
			mobjEntityManager = new DataLayer.CEntityManager( mpCommLayer );
			mobjTelTtHm001 = new CTelTtHm001();
			mobjTelTtHm001.eDllId = CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon;

			if((CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3)!=0)
				mpCommLayer.WriteLog("---->(PCSTTL)(CTiTeLoBusiness)"+mstrVersion);
		}
		#endregion

		#region Methods
		/// <summary>
		/// It does the time temperature logic for all in-production heats
		/// </summary>
		/// <returns></returns>
		public void TiTeLoTotal()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) TiTeLoTotal Function Called" );

			try
			{
				if( ReadData() )
				{
					ArrayList objArrayList = new ArrayList();

					bool bFlag;
					objArrayList = mobjEntityManager.ReadInProdHeats( out bFlag );
					objTsteelcodeList=mobjEntityManager.ReadSteelCodeStandard();
					if( bFlag )
					{
						DataLayer.CHeat[] objHeatArr = new DataLayer.CHeat[objArrayList.Count];
						mobjTelTtHm001.objHeatAlarm.Clear();// clearing all alarms
						
						short HeatsInLF_or_more = 0;
						mpCommLayer.SendTel(FillTelMfHm002( "TTL: RUN For ALL Heats",201),CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon);
						for( int i=0;i<objArrayList.Count;i++ )
						{
							objHeatArr[i] = objArrayList[i] as DataLayer.CHeat;
							mobjCurrentHeat = objHeatArr[i];
							//A.F 900923
							if(bHeatTempRegister && mobjCurrentHeat.nHeatStage == (int)CConst.HeatStages.hInLF)//A.F 900923
							{	
								mobjBackwardCalTemp.bHtTempRegister = true;
								mobjBackwardCalTemp.arrlst_HeatTmpParams.Add(new CHtTmpParams());
								mobjBackwardCalTemp.idxLast = (short)(HeatsInLF_or_more);
								HeatsInLF_or_more++;
							}
							else
								mobjBackwardCalTemp.bHtTempRegister = false;
					 	
							CalculateTemp();
						}

						if( mobjTelTtHm001.objHeatAlarm.Capacity != 0 )
							SendAlarm();//sending all alarms
					
						if( !( mobjEntityManager.UpdateTemperature( objHeatArr ) ) )
						{
							if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
								mpCommLayer.WriteLog( "--->(PCSTTL)(CTiTeLoBusiness)TiTeLoTotal Function: Error in updating temp",
									(byte)CConst.LogPriority.Error );
						}
						if(HeatsInLF_or_more != 0)
							mobjEntityManager.InsertHeatTemps(mobjBackwardCalTemp.arrlst_HeatTmpParams);
						mobjBackwardCalTemp.arrlst_HeatTmpParams.Clear();
					}
					else
					{
						if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
							mpCommLayer.WriteLog( "--->(PCSTTL)(CTiTeLoBusiness)TiTeLoTotal Function:Error in reading heat objects",
								(byte)CConst.LogPriority.Error );
					}
				}
				bHeatTempRegister = false;
			}
			catch( Exception ex )
			{
				if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
		}
		/// <summary>
		/// It does the time temperature logic for one single heat
		/// </summary>
		/// <returns></returns>
		public void TiTeLoSingle(long lDailyLineNo)
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) TiTeLoSingle Function Called" );
			
			try
			{
				if( ReadData() )
				{
					bool bFlag;
					mobjCurrentHeat.lDailyLineNo = lDailyLineNo;
					mobjCurrentHeat = mobjEntityManager.ReadInProdHeats( lDailyLineNo,out bFlag ) as DataLayer.CHeat;

					if( bFlag && ( mobjCurrentHeat.lDailyLineNo != 0 ))
					{
						mobjTelTtHm001.objHeatAlarm.Clear();// clearing all alarms
						//A.F 900923----------------------------------------------------(
						if(bHeatTempRegister && mobjCurrentHeat.nHeatStage == (int)CConst.HeatStages.hInLF)//A.F 900923
						{	
							mobjBackwardCalTemp.bHtTempRegister = true;
							mobjBackwardCalTemp.arrlst_HeatTmpParams.Clear();
							mobjBackwardCalTemp.arrlst_HeatTmpParams.Add(new CHtTmpParams());
							mobjBackwardCalTemp.idxLast = 0;
						}
						else
							mobjBackwardCalTemp.bHtTempRegister = false;
						//A.F 900923----------------------------------------------------)
						//p.s 95/12/22
						mpCommLayer.SendTel(FillTelMfHm002( "TTL: RUN For DailyLineNo= " +lDailyLineNo.ToString() ,201),CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon);
						CalculateTemp();

						if( mobjTelTtHm001.objHeatAlarm.Count != 0 )
							SendAlarm();

						DataLayer.CHeat[] objHeatArr = new DataLayer.CHeat[]{mobjCurrentHeat};
					
						if( ! ( mobjEntityManager.UpdateTemperature( objHeatArr ) ) )
						{
							if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
								mpCommLayer.WriteLog( "--->(PCSTTL)(CTiTeLoBusiness)TiTeLoSingle Function: Error in updating temp",
									(byte)CConst.LogPriority.Error );
						}
						//A.F 900923------------------------------(
						if(mobjBackwardCalTemp.arrlst_HeatTmpParams.Count != 0)
							mobjEntityManager.InsertHeatTemps(mobjBackwardCalTemp.arrlst_HeatTmpParams);
						mobjBackwardCalTemp.arrlst_HeatTmpParams.Clear();
						//A.F 900923------------------------------)
					}
					else
					{
						if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
							mpCommLayer.WriteLog( "--->(PCSTTL)(CTiTeLoBusiness)TiTeLoSingle Function:Error in reading heat objects",
								(byte)CConst.LogPriority.Error );
					}
				}
			}
			catch( Exception ex )
			{
				if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
		}
		/// <summary>
		/// This function reads all necessary data for calculating 
		/// temperature in RawDBInfo class.
		/// </summary>
		/// <returns></returns>
		private bool ReadData()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) ReadData Function Called" );
			
			if( mobjBackwardCalTemp.objRawDBInfo.Read() )
			{
				mobjClockCalTemp.objRawDBInfo = mobjBackwardCalTemp.objRawDBInfo;
				return true;
			}
			else
				return false;
		}
		/// <summary>
		/// This function calculates temperature of leaving the EAF and
		/// LF and saves them in CHeat object. If in the process there exist alarms it
		/// sends alarms to HMI.
		/// </summary>
		/// <returns></returns>
		private void CalculateTemp()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) CalculateTemp Function Called" );

			try
			{

				if( mobjCurrentHeat.nHeatStage < (int)CConst.HeatStages.hInCasting )
				{
					mobjBackwardCalTemp.objHeat = mobjCurrentHeat;

					if( mobjCurrentHeat.nLastTemp != 0 )
					{
						BackwardTemp();

						if( mobjCurrentHeat.nHeatStage >= (int)CConst.HeatStages.hInTapping )
						{
							mobjClockCalTemp.objHeat = mobjCurrentHeat;
							TxClock();
							OTTC();
						}
						//if((mobjCurrentHeat.nHeatStage>=(int)CConst.HeatStages.hInTapping)&&
						//	(mobjCurrentHeat.nHeatStage<=(int)CConst.HeatStages.hInLF)&&
						//	(mobjCurrentHeat.objHeatLF.nPuNo!=0))
							//						TempEvalWithLF();
							TempEvalWithoutLF();//to change later,comments must be replaced
						//					else
						//						TempEvalWithoutLF();
					}
					else
						BackwardTemp();
				}
			}
			catch( Exception ex )
			{
				if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// This function calculates a needed temperature in each phase
		/// with a backward algorithm, considering all the factors that affect the temprature.
		/// </summary>
		/// <returns></returns>
		private void BackwardTemp()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) BackwardTemp Function Called" );

			mobjBackwardCalTemp.BackwardTempInit(objTsteelcodeList);
			mobjBackwardCalTemp.OnTurretTemp();
			mobjBackwardCalTemp.TRCCMtoCCMTemp();
			mobjBackwardCalTemp.TRSMUtoCCMTemp();
			mobjBackwardCalTemp.TRLFtoCCMTemp();
			mobjBackwardCalTemp.TRARtoCCMTemp();
			mobjBackwardCalTemp.InSMUTemp();
			mobjBackwardCalTemp.TRSMUtoSMUTemp();
			mobjBackwardCalTemp.TRLFtoSMUTemp();
			mobjBackwardCalTemp.TRARtoSMUTemp();
			mobjBackwardCalTemp.TREAFtoSMUTemp();
			mobjBackwardCalTemp.InLFTemp();
			mobjBackwardCalTemp.TRLFtoLFTemp();
			mobjBackwardCalTemp.BacktoLFfromCCMTemp();
			mobjBackwardCalTemp.BacktoLFfromSMUTemp();
			mobjBackwardCalTemp.TRARtoLFTemp();
			mobjBackwardCalTemp.TREAFtoLFTemp();
			mobjBackwardCalTemp.InARTemp();
			mobjBackwardCalTemp.TRARtoARTemp();
			mobjBackwardCalTemp.TREAFtoARTemp();
			mobjBackwardCalTemp.InEAFTemp();
		}
		/// <summary>
		/// It calculates the heat temperature at the time now using last
		/// temperature measurement.
		/// </summary>
		/// <returns></returns>
		private void TxClock()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) TxClock Function Called" );

			try
			{
				mobjClockCalTemp.TxClockInit( objTsteelcodeList);
				if( mobjCurrentHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR )
				{
					if( ( mobjCurrentHeat.tmLastTempTime < mobjCurrentHeat.objHeatAR.tmTrStart ) &&
						( mobjCurrentHeat.objHeatAR.GetPrePUType() == CConst.PUType.ARSTRRING ) )
					{
						mobjClockCalTemp.nStage = (int)CConst.HeatStages.hInTRtoAR;
						mobjClockCalTemp.tmPoint0 = mobjCurrentHeat.objHeatAR.tmTrStart;
						TimeSpan TN = mobjClockCalTemp.tmPoint0.Subtract( mobjCurrentHeat.tmLastTempTime );
						mobjCurrentHeat.fTxClockTemp -= ( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrARToAR;
						mobjCurrentHeat.tmLastTempTime = mobjCurrentHeat.objHeatAR.tmTrStart;
					}
				}

				else if( mobjCurrentHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
				{
					if( ( mobjCurrentHeat.tmLastTempTime < mobjCurrentHeat.objHeatLF.tmTrStart ) && (
						( mobjCurrentHeat.objHeatLF.GetPrePUType() == CConst.PUType.LF ) ||
						( mobjCurrentHeat.objHeatLF.GetPrePUType() == CConst.PUType.SMU ) ||
						( mobjCurrentHeat.objHeatLF.GetPrePUType() == CConst.PUType.CCM ) ) )
					{
						mobjClockCalTemp.nStage = (int)CConst.HeatStages.hInTRtoLF;
						mobjClockCalTemp.tmPoint0 = mobjCurrentHeat.objHeatLF.tmTrStart;
						TimeSpan TN = mobjClockCalTemp.tmPoint0.Subtract( mobjCurrentHeat.tmLastTempTime );
						
						switch( mobjCurrentHeat.objHeatLF.GetPrePUType() )
						{
							case CConst.PUType.LF:
								mobjCurrentHeat.fTxClockTemp -=( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToLF;
								break;

							case CConst.PUType.SMU:
								if( mobjCurrentHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU1 )
									mobjCurrentHeat.fTxClockTemp -= ( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToDH;
								else if( mobjCurrentHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU3 )
									mobjCurrentHeat.fTxClockTemp -= ( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToDS;
								else
									mobjCurrentHeat.fTxClockTemp -=( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToRH;
								break;

							case CConst.PUType.CCM:
								mobjCurrentHeat.fTxClockTemp -=( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
								break;
						}
						
						mobjCurrentHeat.tmLastTempTime = mobjCurrentHeat.objHeatLF.tmTrStart;
					}
				}

				else if( mobjCurrentHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
				{
					if( ( mobjCurrentHeat.tmLastTempTime < mobjCurrentHeat.objHeatSMU.tmTrStart ) &&
						( mobjCurrentHeat.objHeatSMU.GetPrePUType() == CConst.PUType.SMU ) )
					{
						mobjClockCalTemp.nStage = (int)CConst.HeatStages.hInTRtoSMU;
						mobjClockCalTemp.tmPoint0 = mobjCurrentHeat.objHeatSMU.tmTrStart;
						TimeSpan TN = mobjClockCalTemp.tmPoint0.Subtract( mobjCurrentHeat.tmLastTempTime );
						mobjCurrentHeat.fTxClockTemp -= ( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrSMUToSMU;
						mobjCurrentHeat.tmLastTempTime = mobjCurrentHeat.objHeatSMU.tmTrStart;
					}
				}
			
				else if( mobjCurrentHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )
				{
					if( ( mobjCurrentHeat.tmLastTempTime < mobjCurrentHeat.objHeatCCM.tmTrStart ) &&
						( mobjCurrentHeat.objHeatCCM.GetPrePUType() == CConst.PUType.CCM ) )
					{
						mobjClockCalTemp.nStage = (int)CConst.HeatStages.hInTRtoCCM;
						mobjClockCalTemp.tmPoint0 = mobjCurrentHeat.objHeatCCM.tmTrStart;
						TimeSpan TN = mobjClockCalTemp.tmPoint0.Subtract( mobjCurrentHeat.tmLastTempTime );
						mobjCurrentHeat.fTxClockTemp -= ( (int) TN.TotalMinutes ) * mobjClockCalTemp.objRawDBInfo.objTiTeLoParams.fTrCCMToCCM;
						mobjCurrentHeat.tmLastTempTime = mobjCurrentHeat.objHeatCCM.tmTrStart;
					}
				}
				else
				{
					mobjClockCalTemp.nStage = mobjCurrentHeat.nLastTempStage;
					mobjClockCalTemp.tmPoint0 = mobjCurrentHeat.tmLastTempTime;
				}
				mobjClockCalTemp.InEAFTx();
				mobjClockCalTemp.TREAFtoARTx();
				mobjClockCalTemp.ARtoARTx();
				mobjClockCalTemp.InARTx();
				mobjClockCalTemp.TREAFtoLFTx();
				mobjClockCalTemp.TRARtoLFTx();
				mobjClockCalTemp.BacktoLFfromSMUTx();
				mobjClockCalTemp.BacktoLFfromCCMTx();
				mobjClockCalTemp.LFtoLFTx();
				mobjClockCalTemp.InLFTx();
				mobjClockCalTemp.TREAFtoSMUTx();
				mobjClockCalTemp.ARtoSMUTx();
				mobjClockCalTemp.LFtoSMUTx();
				mobjClockCalTemp.SMUtoSMUTx();
				mobjClockCalTemp.InSMUTx();
				mobjClockCalTemp.TRARtoCCMTx();
				mobjClockCalTemp.TRLFtoCCMTx();
				mobjClockCalTemp.TRSMUtoCCMTx();
				mobjClockCalTemp.TRCCMtoCCMTx();
			}
			catch( Exception ex )
			{
				if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
		}
		/// <summary>
		/// It evaluates the heat temperature and sends alarms if
		/// necessary considering the LF in heat route.
		/// </summary>
		/// <returns></returns>
//		private void TempEvalWithLF()
//		{
//			int nDT=0;
//			int nArcTemp=0;
//			int nRange=0;
//			int nMaxArcTime=0;
//			int nEnergyIncreaseLF=0;
//			int nInLFTempDec=0;
//			DateTime tmClock=DateTime.Now;
//
//			if((CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4)!=0)
//				mpCommLayer.WriteLog("---->(PCSTTL)(CTiTeLoBusiness) TempEvalWithLF Function Called");
//
//			try
//			{
//				if(mobjCurrentHeat.fTxClockTemp<(int)mobjBackwardCalTemp.fTemp)
//				{
//					nDT=(int)(mobjBackwardCalTemp.fTemp-mobjCurrentHeat.fTxClockTemp);
//
//					if(!(nDT<mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLimit))
//					{
//						nDT-=mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLimit;
//						mobjCurrentHeat.nLFEndTx=mobjCurrentHeat.objHeatLF.nTarget_EndTemp-nDT;
//						nArcTemp=nDT;
//						mobjCurrentHeat.nLFArcTime=nArcTemp/mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nTempArcRate;
//
//						if(!(mobjCurrentHeat.nLFArcTime<mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nArcLimitTime))
//						{
//							if(mobjCurrentHeat.nHeatStage<(int)CConst.HeatStages.hInLF)
//							{
//								if(!mobjCurrentHeat.objHeatLF.bPreSeqEndTimeIsNull)
//								{
//									TimeSpan TN=mobjCurrentHeat.objHeatLF.tmStartTime.Subtract(mobjCurrentHeat.objHeatLF.tmPreSeqEndTime);
//									TimeSpan TS=mobjCurrentHeat.objHeatLF.tmStartTime.Subtract(tmClock);
//									nRange=Math.Min( (int) TN.TotalMinutes, (int) TS.TotalMinutes);
//								}
//								else
//									nRange=0;
//							}
//							else if(mobjCurrentHeat.nHeatStage==(int)CConst.HeatStages.hInLF)
//							{
//								if(!mobjCurrentHeat.objHeatLF.bNxSeqBegTimeIsNull)
//								{
//									TimeSpan TN=mobjCurrentHeat.objHeatLF.tmNxSeqBegTime.Subtract(mobjCurrentHeat.objHeatLF.tmEndTime);
//									nRange = (int) TN.TotalMinutes;
//								}
//								else
//									nRange=0;
//							}
//							nMaxArcTime=mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nArcLimitTime+nRange;
//
//							if(mobjCurrentHeat.nLFArcTime<nMaxArcTime)
//							{
//								mobjCurrentHeat.objHeatLF.nDuration+=mobjCurrentHeat.nLFArcTime-
//									mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nArcLimitTime;
//							}
//							else
//							{
//								mobjCurrentHeat.nLFArcTime=nMaxArcTime;
//								nArcTemp=mobjCurrentHeat.nLFArcTime*mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nTempArcRate;
//							}
//						}
//						else
//						{
//							//mobjCurrentHeat.nLFArcTime reported to operator
//						}
//						nDT-=nArcTemp;
//						nEnergyIncreaseLF=Math.Min(nDT,mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLFMaxEnergyIncrease);
//						nDT-=nEnergyIncreaseLF;
//						mobjCurrentHeat.nLFEndTx+=nArcTemp+nEnergyIncreaseLF;
//					}
//					else
//					{
//						// normal operation
//					}
//				}
//				else
//				{
//					nDT=(int)(mobjCurrentHeat.fTxClockTemp-mobjBackwardCalTemp.fTemp);
//
//					if(!(nDT<mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLimit))
//					{
//						nDT-=mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLimit;
//						mobjCurrentHeat.nLFEndTx=mobjCurrentHeat.objHeatLF.nTarget_EndTemp+nDT;
//
//						if(nDT<mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nMinLMFEndLFTemp)
//							nInLFTempDec=nDT;
//						else
//							nInLFTempDec=mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nMinLMFEndLFTemp;
//
//						nDT-=nInLFTempDec;
//						mobjCurrentHeat.nLFEndTx-=nInLFTempDec;
//					}
//					else
//					{
//						//normal operation
//					}
//				}
//				if(nDT!=0)
//				{
//					if(mobjCurrentHeat.fTxClockTemp<(int)mobjBackwardCalTemp.fTemp)
//					{
//						//ALARM!!! Heat is nDT degrees cold
//						GetAlarmInfo(nDT,CConst.EAlarmType.Cold);//nPUNo=0 in Telegram means alarm for heat at tx 
//					}
//					else
//					{
//						//ALARM!!! Heat is nDT degress hot
//						GetAlarmInfo(nDT,CConst.EAlarmType.Hot);
//					}
//				}
//				else
//				{
//					//mobjCurrentHeat.nLFArcTime reported to operator
//				}
//			}
//			catch(Exception ex)
//			{
//				if ((CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4)!=0)
//					mpCommLayer.WriteLog(ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error);
//			}
//		}
		/// <summary>
		/// It evaluates the heat temperature and sends alarms if necessary.
		/// </summary>
		/// <returns></returns>
		private void TempEvalWithoutLF()
		{
			int nDT = 0;

			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) TempEvalWithoutLF Function Called" );
			
			try
			{
				nDT = Math.Abs( (int) ( mobjBackwardCalTemp.objHeat.fBackTemp-mobjCurrentHeat.fTxClockTemp ) );
//p.shams 1395/09/6
//				if( !( nDT < mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLimit ) )
//				{
//					if( mobjCurrentHeat.fTxClockTemp < mobjBackwardCalTemp.objHeat.fBackTemp )
//						//ALARM!!! Heat is nDT degrees cold
//						mobjBackwardCalTemp.GetAlarmInfo( CConst.PUType.CCM, nDT,CConst.EAlarmType.Cold, CConst.AlarmPosition.PUBeg );
//					else
//						//ALARM!!! Heat is nDT degrees hot
//						mobjBackwardCalTemp.GetAlarmInfo( CConst.PUType.CCM, nDT,CConst.EAlarmType.Hot, CConst.AlarmPosition.PUBeg );
//				}
				// else normal Operation
				
			}
			catch( Exception ex )
			{
				if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error ) ;
			}
		}
		/// <summary>
		/// This function sends alarms to HMI for the heat being
		/// currently processed.
		/// </summary>
		/// <returns></returns>
		private void SendAlarm()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) SendAlarm Function Called" );

			try
			{
				mpCommLayer.SendTel( mobjTelTtHm001,CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon );

				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1 ) != 0 )
					mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness)Alarm sent to HMICommon successfully" );
				
			}
			catch( Exception ex )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1 ) != 0 )
				{
					mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness)Alarm was not sent to HMICommon successfully",
						(byte)CConst.LogPriority.Error );
					mpCommLayer.WriteLog( ex.Message,(byte)CConst.LogPriority.Error );
				}
			}
		}

		/// <summary>
		/// It is responsible for reading ,calculating and saving OTTC for GTL
		/// </summary>
		private void OTTC()
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) OTTC Function Called" );

			DateTime tmOTTC = DateTime.Now;

			try
			{
				if( mobjCurrentHeat.nHeatStage >= (byte)CConst.HeatStages.hInTapping )
					if( mobjCurrentHeat.objHeatLF.nPuNo == 0 )
					{
						if( mobjCurrentHeat.nHeatStage == (byte)CConst.HeatStages.hInTRtoCCM )
						{
							if( Math.Abs( mobjBackwardCalTemp.objHeat.fBackTemp - mobjCurrentHeat.fTxClockTemp ) > 
								mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLFLimit )
							{
								if( mobjBackwardCalTemp.objHeat.fBackTemp < mobjCurrentHeat.fTxClockTemp ) 
									tmOTTC = mobjCurrentHeat.objHeatCCM.tmStartTime.Add( new TimeSpan( 0,
										(int)( Math.Abs ( ( mobjBackwardCalTemp.objHeat.fBackTemp - mobjCurrentHeat.fTxClockTemp ) ) *
										mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToCCM ),0 ) );
								else
									tmOTTC = mobjCurrentHeat.objHeatCCM.tmStartTime.Subtract( new TimeSpan( 0,
										(int)( Math.Abs ( ( mobjBackwardCalTemp.objHeat.fBackTemp - mobjCurrentHeat.fTxClockTemp ) ) *
										mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToCCM ),0 ) );
							}
						}
						else if( GetPreMaxMinAlarm( mobjCurrentHeat,mobjCurrentHeat.objHeatCCM.nPrePuNo ) >
							mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.nLimit )
						{
							if( GetPreAlarmType( mobjCurrentHeat, mobjCurrentHeat.objHeatCCM.nPrePuNo ) ==
								CConst.EAlarmType.Hot )
								tmOTTC = mobjCurrentHeat.objHeatCCM.tmStartTime.Add( new TimeSpan( 0,
									GetPreMaxMinAlarm( mobjCurrentHeat,mobjCurrentHeat.objHeatCCM.nPrePuNo ) *
									(int)mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToCCM,0 ) );
							else
								tmOTTC = mobjCurrentHeat.objHeatCCM.tmStartTime.Subtract( new TimeSpan( 0,
									GetPreMaxMinAlarm( mobjCurrentHeat,mobjCurrentHeat.objHeatCCM.nPrePuNo ) *
									(int)mobjBackwardCalTemp.objRawDBInfo.objTiTeLoParams.fTrLFToCCM,0 ) );
						}

						
						//*********save(update) OTTC**********
						mobjEntityManager.SaveOTTC( tmOTTC,mobjCurrentHeat.lDailyLineNo );
					}
			}
			catch( Exception ex )
			{
				if ( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
		}
		/// <summary>
		/// return MaxMinAlarm for a heat at specified PU
		/// </summary>
		/// <param name="pobjHeat">Refrence of heat object</param>
		/// <param name="nPuNo">Number of specified PU</param>
		/// <returns></returns>
		private int GetPreMaxMinAlarm(DataLayer.CHeat pobjHeat, CConst.PUID nPrePuNo)
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) GetPreMaxMinAlarm Function Called" );

			int nPreMaxMinAlarm = 0;
			try
			{
				switch( nPrePuNo )
				{
					case CConst.PUID.EAF1:
					case CConst.PUID.EAF2:
					case CConst.PUID.EAF3:
					case CConst.PUID.EAF4:
					case CConst.PUID.EAF5:
					case CConst.PUID.EAF6:
					case CConst.PUID.EAF7:
					case CConst.PUID.EAF8:
						nPreMaxMinAlarm = pobjHeat.objHeatEAF.nMax_Min_Alarm;
						break;
					case CConst.PUID.AR1:
					case CConst.PUID.AR2:
					case CConst.PUID.AR3:
					case CConst.PUID.AR4:
					case CConst.PUID.AR5:
					case CConst.PUID.AR6:
					case CConst.PUID.AR7:
					case CConst.PUID.AR8:
						nPreMaxMinAlarm = pobjHeat.objHeatAR.nMax_Min_Alarm;
						break;
					case CConst.PUID.LF1:
					case CConst.PUID.LF2:
					case CConst.PUID.LF3:
					case CConst.PUID.LF4:
					case CConst.PUID.LF5:
					case CConst.PUID.LF6:
						//p.s 1395/06/31
					case CConst.PUID.LF7:
					case CConst.PUID.LF8:
						nPreMaxMinAlarm = pobjHeat.objHeatLF.nMax_Min_Alarm;
						break;
					case CConst.PUID.SMU1:
					case CConst.PUID.SMU2:
					case CConst.PUID.SMU3:

						nPreMaxMinAlarm = pobjHeat.objHeatSMU.nMax_Min_Alarm;
						break;
					case CConst.PUID.CCM1:
					case CConst.PUID.CCM2:
					case CConst.PUID.CCM3:
					case CConst.PUID.CCM4:
				 //P.S 1395/05/25
					case CConst.PUID.CCM5:
						nPreMaxMinAlarm = pobjHeat.objHeatCCM.nMax_Min_Alarm;
						break;
				}
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog( "(PCSTTL)(CTiTeLoBusiness)Error in GetPreMaxMinAlarm()",
					(byte)CConst.LogPriority.Error );
				mpCommLayer.WriteLog( ex.Message,(byte)CConst.LogPriority.Error );
			}

			return nPreMaxMinAlarm;
		}
		/// <summary>
		/// return MaxMinAlarm type for a heat at specified PU
		/// </summary>
		/// <param name="pobjHeat">Refrence of heat object</param>
		/// <param name="nPuNo">Number of specified PU</param>
		/// <returns></returns>
		private CConst.EAlarmType GetPreAlarmType(DataLayer.CHeat pobjHeat,CConst.PUID nPrePuNo)
		{
			if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoBusiness) GetPreAlarmType Function Called" );

			CConst.EAlarmType nAlarmType = CConst.EAlarmType.Cold;
			try
			{
				switch( nPrePuNo )
				{
					case CConst.PUID.EAF1:
					case CConst.PUID.EAF2:
					case CConst.PUID.EAF3:
					case CConst.PUID.EAF4:
					case CConst.PUID.EAF5:
					case CConst.PUID.EAF6:
					case CConst.PUID.EAF7:
					case CConst.PUID.EAF8:
						nAlarmType = pobjHeat.objHeatEAF.nAlarmType;
						break;
					case CConst.PUID.AR1:
					case CConst.PUID.AR2:
					case CConst.PUID.AR3:
					case CConst.PUID.AR4:
					case CConst.PUID.AR5:
					case CConst.PUID.AR6:
					case CConst.PUID.AR7:
					case CConst.PUID.AR8:
						nAlarmType = pobjHeat.objHeatAR.nAlarmType;
						break;
					case CConst.PUID.LF1:
					case CConst.PUID.LF2:
					case CConst.PUID.LF3:
					case CConst.PUID.LF4:
					case CConst.PUID.LF5:
					case CConst.PUID.LF6:
						//p.s 1395/06/31
					case CConst.PUID.LF7:
					case CConst.PUID.LF8:
						nAlarmType = pobjHeat.objHeatLF.nAlarmType;
						break;
					case CConst.PUID.SMU1:
					case CConst.PUID.SMU2:
					case CConst.PUID.SMU3:

						nAlarmType = pobjHeat.objHeatSMU.nAlarmType;
						break;
					case CConst.PUID.CCM1:
					case CConst.PUID.CCM2:
					case CConst.PUID.CCM3:
					case CConst.PUID.CCM4:
				 //P.S 1395/05/25
					case CConst.PUID.CCM5:
						nAlarmType = pobjHeat.objHeatCCM.nAlarmType;
						break;	
				}
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog( "(PCSTTL)(CTiTeLoBusiness)Error in GetPreAlarmType()",
					(byte)CConst.LogPriority.Error );
				mpCommLayer.WriteLog( ex.Message,(byte)CConst.LogPriority.Error );
			}

			return nAlarmType;
		}

		public CmnTelSteelShop.CTelMfHm002 FillTelMfHm002(string strMessage,int npriority)
		{

			
			CmnTelSteelShop.CTelMfHm002 objTelMfHm002= new CmnTelSteelShop.CTelMfHm002();
			try
			{
				//objTelMfHm002.nPriority = npriority;
				objTelMfHm002.strMessage = strMessage;
				objTelMfHm002.nMsgType = npriority;
				return objTelMfHm002;
			}
			catch(Exception e1)
			{
				return null;
			}
		}
		#endregion
	}
}
