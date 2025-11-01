using System;
using System.Data;
using TtTelSteelShop;
using CmnTelSteelShop;
using System.Collections;


namespace PCSTTL.BusinessLayer
{
	/// <summary>
	/// This class holds the needed functions for calculating the temperature 
	/// of the heat in time now.
	/// </summary>
	public class CClockCalTemp
	{
		#region Fields
		private static string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;
		public DataLayer.CRawDBInfo objRawDBInfo;
		public DataLayer.CHeat objHeat;
		public DataLayer.CEntityManager objEntityMng;//A.F 880803
		public int nStage;
		public DateTime tmPoint0;//last temp measured time
		private DateTime mtmClock;//time of running forward
		public int nTmpAdjLETandPreHeat_LfExit ;
		public int nTmpAdjLETandPreHeat_Tap ;
		public int nTmpAdjLadleSkull_LfExit ;
		public int nTmpAdjLadleSkull_Tap ;
		public int nLadleThermalSts ;
		public ArrayList nSteelCodeList;
		

		#endregion

		#region Properties
		
		#endregion

		#region Constructor
		public CClockCalTemp(CCommLayer pobjCommLayer)
			
		{
			mstrVersion = "CClockCalTemp Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			objRawDBInfo = new DataLayer.CRawDBInfo( mpCommLayer );
			objHeat = new DataLayer.CHeat( mpCommLayer );
			objEntityMng = new PCSTTL.DataLayer.CEntityManager( mpCommLayer) ;
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)" + mstrVersion );
			//A.F Added 880802 --------------------------------
			objEntityMng = new PCSTTL.DataLayer.CEntityManager( mpCommLayer ) ;
			nTmpAdjLadleSkull_LfExit = 0 ;
			nTmpAdjLETandPreHeat_LfExit = 0 ;
			nTmpAdjLadleSkull_Tap = 0 ;
			nTmpAdjLETandPreHeat_Tap = 0 ;
			nLadleThermalSts = 0 ;
			//-----------------------------------
		}
		#endregion

		#region Methods
		/// <summary>
		/// It makes the variables initialization for temperature calculation
		/// </summary>
		public void TxClockInit(ArrayList SteelCodeList)
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TxClockInit Function Called" );
			nSteelCodeList=SteelCodeList;
			tmPoint0 = objHeat.tmLastTempTime;
			nStage = objHeat.nLastTempStage;
			mtmClock = DateTime.Now;
			objHeat.fTxClockTemp = objHeat.nLastTemp;
			//880802 added by A.F----------------------------------------------------------
			if( (objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.LF ) && 
				( objHeat.nHeatStage < (byte)(CConst.HeatStages.hInTRtoCCM )) )
			{
				if(objHeat.nLadleEmptyTime != 0)
				{
					nTmpAdjLETandPreHeat_LfExit = objEntityMng.GetTmpIncForLETandPreHeat(objHeat.nLadleEmptyTime ,objHeat.nLadelPreHeatingTime , CConst.PointforCalcTemp.LFExit , out nLadleThermalSts);
				}
				if(objHeat.nLadleSkull != 0)
				{
					nTmpAdjLadleSkull_LfExit = objEntityMng.GetTmpAdjForLadleSkull(objHeat.nLadleSkull , CConst.PointforCalcTemp.LFExit);
				}

			}
			if( objHeat.nHeatStage < (int)CConst.HeatStages.hInTapping )
			{
				if(objHeat.nLadleEmptyTime != 0)//880802 added by A.F
				{
					nTmpAdjLETandPreHeat_Tap = objEntityMng.GetTmpIncForLETandPreHeat(objHeat.nLadleEmptyTime ,objHeat.nLadelPreHeatingTime , CConst.PointforCalcTemp.Taping ,out nLadleThermalSts);
				}

				if(objHeat.nLadleSkull != 0)//880802 added by A.F
				{
					nTmpAdjLadleSkull_Tap = objEntityMng.GetTmpAdjForLadleSkull(objHeat.nLadleSkull , CConst.PointforCalcTemp.Taping);
				}
			}
			//----------------------------------------------------------------------------
			
		}
		/// <summary>
		/// It calculates the temperature of the heat after passing the EAF
		/// </summary>
		public void InEAFTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) InEAFTx Function Called" );

			float fRefractory = 0;

			try
			{
				if( nStage == (int)CConst.HeatStages.hInTapping )
				{

					objHeat.fTxClockTemp += objRawDBInfo.objTiTeLoParams.fKinTap +
						objRawDBInfo.objTiTeLoParams.fTapDur * objHeat.objHeatEAF.nDuration +
						objRawDBInfo.ExtractARFactor( CConst.PUType.EAF ) *
						objRawDBInfo.ExtractARFlow( CConst.PUType.EAF ) *
						objRawDBInfo.ExtractARTime( CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.Materials.CAOAl2O3,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.Materials.CAOAl2O3,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.Materials.FeSi,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.Materials.FeSi,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.Materials.FeMnHigh,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.Materials.FeMnHigh,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.Materials.Graphite,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.Materials.Graphite,objHeat.nSteelGrade,CConst.PUType.EAF ) +
						objRawDBInfo.ExtractFactor( CConst.Materials.Lime,CConst.PUType.EAF ) *
						objRawDBInfo.ExtractWeight( CConst.Materials.Lime,objHeat.nSteelGrade,CConst.PUType.EAF );
			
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

					objHeat.fTxClockTemp -= nTmpAdjLETandPreHeat_Tap ;
					
					objHeat.fTxClockTemp -= nTmpAdjLadleSkull_Tap ;

					objHeat.fTxClockTemp +=	/*objRawDBInfo.objTiTeLoParams.fLadleEmptySituation * objHeat.nLadleEmptyTime + 
						objRawDBInfo.objTiTeLoParams.fLadleSkull * objHeat.nLadleSkull +
						objRawDBInfo.objTiTeLoParams.fLadlePreHeating * objHeat.nLadelPreHeatingTime +	*/
						objRawDBInfo.objTiTeLoParams.fLadleWait * objHeat.nLadleWait + fRefractory +
						objRawDBInfo.objTiTeLoParams.fNewLadleTempDrop;
				}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the temperature of the heat after transferring
		/// from EAF to AR
		/// </summary>
		public void TREAFtoARTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TREAFtoARTx Function Called" );

			try
			{
				if( objHeat.objHeatAR.GetPrePUType() == CConst.PUType.EAF )
					if( nStage <= (int)CConst.HeatStages.hInTRtoAR )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoAR )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoAR )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatAR.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR )
							{
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );

								objHeat.fTxClockTemp += (float) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToAR;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatAR.tmStartTime.Subtract( objHeat.objHeatEAF.tmEndTime );

								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToAR;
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
		/// It calculates the temperature of the heat after transferring
		/// from AR to AR
		/// </summary>
		public void ARtoARTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) ARtoARTx Function Called" );

			try
			{
				if( ( nStage == (int)CConst.HeatStages.hInTRtoAR ) &&
					( objHeat.objHeatAR.GetPrePUType() == CConst.PUType.ARSTRRING ) )
					if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoAR )
					{	
						DateTime tmEndPoint = mtmClock;
							
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoAR )
						{
							TimeSpan TS = tmEndPoint.Subtract( tmPoint0 );
						
							objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToAR;
						}
						else
						{
							TimeSpan TN = objHeat.objHeatAR.tmStartTime.Subtract( objHeat.objHeatAR.tmTrStart );

							objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToAR;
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
		/// It calculates the temperature of the heat after passing the
		/// AR
		/// </summary>
		public void InARTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) InARTx Function Called" );

			float D = 0;
			
			try
			{
				if( objHeat.objHeatAR.nPuNo != 0 )
					if( nStage <= (int)CConst.HeatStages.hInAR )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInAR )
						{
							D = objRawDBInfo.objTiTeLoParams.fKinAR + objRawDBInfo.objTiTeLoParams.fARDur *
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

							objHeat.fTxClockTemp += D;
						}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the temperature of the heat after transferring
		/// from EAF to LF
		/// </summary>
		public void TREAFtoLFTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TREAFtoLFTx Function Called" );

			try
			{
				if( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.EAF )
					if( nStage <= (int)CConst.HeatStages.hInTRtoLF )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoLF )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoLF )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatLF.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
							{
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );
							
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToLF;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatEAF.tmEndTime );

								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToLF;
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
		/// It calculates the temperature of the heat after transferring
		/// from AR to LF
		/// </summary>
		public void TRARtoLFTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TRARtoLFTx Function Called" );

			try
			{
				if( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.ARSTRRING )
					if( nStage <= (int)CConst.HeatStages.hInTRtoLF )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoLF )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoLF )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatLF.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
							{
							
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );
							
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToLF;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatAR.tmEndTime );

								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToLF;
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
		/// It calculates the temperature of the heat after transferring
		/// from LF to SMU
		/// </summary>
		public void BacktoLFfromSMUTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) BacktoLFfromSMUTx Function Called" );

			try
			{
				if( ( nStage == (int)CConst.HeatStages.hInTRtoLF ) &&
					( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.SMU ) )
					if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoLF )
					{
					
						DateTime tmEndPoint = mtmClock;
							
						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
						{
							TimeSpan TN = tmEndPoint.Subtract( tmPoint0 );

							if( objHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU1 )
								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
						//p.s 1395/6/31
							else if( objHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU3 )
								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;

							else
								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;
						}
						else
						{
							TimeSpan TS = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatLF.tmTrStart );

							if( objHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU1 )
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
								//p.s 1395/6/31
							else if( objHeat.objHeatLF.nPrePuNo == CConst.PUID.SMU3 )
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;
							else
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;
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
		/// It calculates the temperature of the heat after transferring
		/// from LF to CCM
		/// </summary>
		public void BacktoLFfromCCMTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) BacktoLFfromCCMTx Function Called" );

			try
			{
				if( ( nStage == (int)CConst.HeatStages.hInTRtoLF) &&
					( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.CCM ) )
					if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoLF )
					{
					
						DateTime tmEndPoint = mtmClock;

						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
						{
							TimeSpan TN = tmEndPoint.Subtract( tmPoint0 );
							
							objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
						}
						else
						{
							TimeSpan TS = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatLF.tmTrStart );

							objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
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
		/// It calculates the temperature of the heat after transferring
		/// from LF to LF
		/// </summary>
		public void LFtoLFTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) LFtoLFTx Function Called" );

			try
			{
				if( ( nStage == (int)CConst.HeatStages.hInTRtoLF ) &&
					( objHeat.objHeatLF.GetPrePUType() == CConst.PUType.LF ) )
					if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoLF )
					{
					
						DateTime tmEndPoint = mtmClock;

						if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoLF )
						{
							TimeSpan TN = tmEndPoint.Subtract( tmPoint0 );
							
							objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToLF;
						}
						else
						{
							TimeSpan TS = objHeat.objHeatLF.tmStartTime.Subtract( objHeat.objHeatLF.tmTrStart );

							objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToLF;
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
		/// It calculates the temperature of the heat after passing the LF
		/// </summary>
		public void InLFTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) InLFTx Function Called" );

			try
			{
				if( objHeat.objHeatLF.nPuNo != 0 )
					if( nStage <= (int)CConst.HeatStages.hInLF )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInLF )
						{
						
							DateTime tmPoint;
							DateTime tmEndPoint = objHeat.objHeatLF.tmEndTime;
							float D;
					
							if( nStage == (int)CConst.HeatStages.hInLF )
								tmPoint = tmPoint0;
							else 
								tmPoint = objHeat.objHeatLF.tmStartTime;

							TimeSpan TS = tmEndPoint.Subtract( tmPoint );

							D=  objRawDBInfo.objTiTeLoParams.fKinLF + objRawDBInfo.objTiTeLoParams.fLFPowerOnFactor *
								objRawDBInfo.objTiTeLoParams.nLFPowerOn + objRawDBInfo.ExtractARFactor( CConst.PUType.LF ) *
								objRawDBInfo.ExtractARFlow( CConst.PUType.LF ) * objRawDBInfo.ExtractARTime( CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.GraphitePowder,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.GraphitePowder,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.GraphiteRod,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.GraphiteRod,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeSi,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeSi,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeMnHigh,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeMnHigh,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.AlRod,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.AlRod,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.Lime,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.Lime,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeVa,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeVa,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeCr,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeCr,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.ExtractFactor( CConst.Materials.FeNb,CConst.PUType.LF ) *
								objRawDBInfo.ExtractWeight( CConst.Materials.FeNb,objHeat.nSteelGrade,CConst.PUType.LF ) +
								objRawDBInfo.objTiTeLoParams.fLFDur * (int) TS.TotalMinutes;

							objHeat.fTxClockTemp += D;
												
						}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		
		/// <summary>
		/// It calculates the temperature of the heat after transferring
		/// from EAF to RH
		/// </summary>
		public void TREAFtoSMUTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TREAFtoSMUTx Function Called" );

			try
			{
				if( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.EAF )
					if( nStage <= (int)CConst.HeatStages.hInTRtoSMU )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoSMU )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;
							
							if( nStage == (int)CConst.HeatStages.hInTRtoSMU )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatSMU.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
							{
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );

								if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToDH;
								else if(objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS)
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToDS;

								else
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToRH;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatEAF.tmEndTime );

								if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToDH;
								else if(objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS)
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToDS;
								else
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrEAFToRH;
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
		/// It calculates the temperature of the heat after transferring
		/// from AR to RH
		/// </summary>
		public void ARtoSMUTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) ARtoSMUTx Function Called" );

			try
			{
				if( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.ARSTRRING )
					if( nStage <= (int)CConst.HeatStages.hInTRtoSMU )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoSMU )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;
							
							if( nStage == (int)CConst.HeatStages.hInTRtoSMU )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatSMU.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
							{
							
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );

								if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToDH;
									//p.s 1395/06/31
								else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToDS;
								else
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToRH;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatAR.tmEndTime );

								if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToDH;
									//p.s 1395/06/31
								else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToDS;
								else
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToRH;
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
		/// It calculates the temperature of the heat after transferring
		/// from Lf to RH
		/// </summary>
		public void LFtoSMUTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) LFtoSMUTx Function Called" );

			try
			{
				if( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.LF )
					if( nStage <= (int)CConst.HeatStages.hInTRtoSMU )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoSMU )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoSMU )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatSMU.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoSMU )
							{
							
								TimeSpan TS=tmEndPoint.Subtract(tmPoint);

								if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
								//p.s 1395/06/31
								else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;
								else
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;

								objHeat.fTxClockTemp -= nTmpAdjLETandPreHeat_LfExit ;							
								objHeat.fTxClockTemp -= nTmpAdjLadleSkull_LfExit ;

							}
							else
							{
								TimeSpan TN = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatLF.tmEndTime );

								if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDH;
									//p.s 1395/06/31
								else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS )
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToDS;
								else
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToRH;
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
		/// It calculates the temperature of the heat after transferring
		/// from SMU to SMU
		/// </summary>
		public void SMUtoSMUTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) SMUtoSMUTx Function Called" );

			try
			{
				if( ( nStage == (int)CConst.HeatStages.hInTRtoSMU ) &&
					( objHeat.objHeatSMU.GetPrePUType() == CConst.PUType.SMU ) )
					if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoSMU )
					{
					
						DateTime tmEndPoint = mtmClock;

						if( objHeat.nHeatStage ==(int)CConst.HeatStages.hInTRtoSMU )
						{
							TimeSpan TN = tmEndPoint.Subtract( tmPoint0 );
							
							objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrSMUToSMU;
						}
						else
						{
							TimeSpan TS = objHeat.objHeatSMU.tmStartTime.Subtract( objHeat.objHeatSMU.tmTrStart );
		
							objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrSMUToSMU;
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
		/// It calculates the temperature of the heat after passing the SMU
		/// </summary>
		public void InSMUTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) InSMUTx Function Called" );

			try
			{
				if( objHeat.objHeatSMU.nPuNo != 0 )
					if( nStage <= (int)CConst.HeatStages.hInSMU )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInSMU )
						{
							
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;
							float D = 0;
							
							if( nStage == (int)CConst.HeatStages.hInSMU )
								tmPoint = tmPoint0;
							else 
								tmPoint = objHeat.objHeatSMU.tmStartTime;

							tmEndPoint = objHeat.objHeatSMU.tmEndTime;
							TimeSpan TS = tmEndPoint.Subtract( tmPoint );

							if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DH )
							{
								int nDHCycle = 0;
//								switch( objHeat.nSteelGrade )
//								{
//									case 1121:
//									case 1122:
//									case 1322:
//										nDHCycle = 70;
//										break;
//									default:
//										nDHCycle = 20;
//										break;
//								}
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
								D = nDHCycle * objRawDBInfo.objTiTeLoParams.fDHCycle + objRawDBInfo.objTiTeLoParams.fKinDH +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeSi,CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeSi,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
									objRawDBInfo.ExtractFactor( CConst.Materials.Graphite,CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
									objRawDBInfo.ExtractWeight( CConst.Materials.Graphite,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium,CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
									objRawDBInfo.ExtractFactor( CConst.Materials.AlDrop,CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.AlDrop,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeVa,CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeVa,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DH) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeNb,CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeNb,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeMo,CConst.PUType.SMU ,(int)CConst.ISRH.DH) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeMo,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeTi,CConst.PUType.SMU,(int)CConst.ISRH.DH ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeTi,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DH ) +
									objRawDBInfo.objTiTeLoParams.fDHDur * (int) TS.TotalMinutes +
									objRawDBInfo.ExtractARFactor( CConst.PUType.SMU ) * objRawDBInfo.ExtractARFlow( CConst.PUType.SMU )*
									objRawDBInfo.ExtractARTime( CConst.PUType.SMU );
								
							}
							else if( objHeat.objHeatSMU.nPuNo == (int)CConst.SMUType.DS)
							{
								int nDSCycle = 0;
//								switch( objHeat.nSteelGrade )
//								{
//									case 1121:
//									case 1122:
//									case 1322:
//										nDSCycle = 70;
//										break;
//									default:
//										nDSCycle = 20;
//										break;
//								}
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
								D = nDSCycle * objRawDBInfo.objTiTeLoParams.fDSCycle + objRawDBInfo.objTiTeLoParams.fKinDS +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeSi,CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeSi,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
									objRawDBInfo.ExtractFactor( CConst.Materials.Graphite,CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.Graphite,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeMnMedium,CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeMnMedium,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
									objRawDBInfo.ExtractFactor( CConst.Materials.AlDrop,CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
									objRawDBInfo.ExtractWeight( CConst.Materials.AlDrop,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeVa,CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeVa,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeNb,CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeNb,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeMo,CConst.PUType.SMU ,(int)CConst.ISRH.DS) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeMo,objHeat.nSteelGrade,CConst.PUType.SMU ,(int)CConst.ISRH.DS) +
									objRawDBInfo.ExtractFactor( CConst.Materials.FeTi,CConst.PUType.SMU,(int)CConst.ISRH.DS ) *
									objRawDBInfo.ExtractWeight( CConst.Materials.FeTi,objHeat.nSteelGrade,CConst.PUType.SMU,(int)CConst.ISRH.DS ) +
									objRawDBInfo.objTiTeLoParams.fDSDur * (int) TS.TotalMinutes +
									objRawDBInfo.ExtractARFactor( CConst.PUType.SMU ) * objRawDBInfo.ExtractARFlow( CConst.PUType.SMU )*
									objRawDBInfo.ExtractARTime( CConst.PUType.SMU );

							}
							//else *********for calculating RH
								
							
							objHeat.fTxClockTemp += D;
						}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		/// <summary>
		/// It calculates the temperature of the heat after transferring
		/// from AR to CCM
		/// </summary>
		public void TRARtoCCMTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TRARtoCCMTx Function Called" );

			try
			{
				if( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.ARSTRRING )
					if( nStage <= (int)CConst.HeatStages.hInTRtoCCM )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoCCM )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoCCM )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatCCM.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )
							{
							
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );
							
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToCCM;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( objHeat.objHeatAR.tmEndTime );

								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrARToCCM;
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
		/// It calculates the temperature of the heat after transferring
		/// from LF to CCM
		/// </summary>
		public void TRLFtoCCMTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TRLFtoCCMTx Function Called" );

			try
			{
				if( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.LF )
					if( nStage <= (int)CConst.HeatStages.hInTRtoCCM )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoCCM )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoCCM )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatCCM.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )
							{
							
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );
							
								objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( objHeat.objHeatLF.tmEndTime );

								objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrLFToCCM;
							}

							objHeat.fTxClockTemp -= nTmpAdjLETandPreHeat_LfExit ;							
							objHeat.fTxClockTemp -= nTmpAdjLadleSkull_LfExit ;

						}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		
		/// <summary>
		/// It calculates the temperature of the heat after transferring
		/// from SMU to CCM
		/// </summary>
		public void TRSMUtoCCMTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TRSMUtoCCMTx Function Called" );

			try
			{
				if( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.SMU )
					if( nStage <= (int)CConst.HeatStages.hInTRtoCCM )
						if( objHeat.nHeatStage >= (int)CConst.HeatStages.hInTRtoCCM )
						{
							DateTime tmPoint = mtmClock;
							DateTime tmEndPoint = tmPoint;

							if( nStage == (int)CConst.HeatStages.hInTRtoCCM )
								tmPoint = tmPoint0;
							else
								tmPoint = objHeat.objHeatCCM.tmTrStart;

							if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )
							{
		
								TimeSpan TS = tmEndPoint.Subtract( tmPoint );
						
								if( objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU1 )
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrDHToCCM;
									//p.s 1395/06/31
								else if(objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU3)
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrDSToCCM;
								else
									objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrRHToCCM;
							}
							else
							{
								TimeSpan TN = objHeat.objHeatCCM.tmStartTime.Subtract( objHeat.objHeatSMU.tmEndTime );

								if( objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU1 )
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrDHToCCM;
									//p.s 1395/06/31
								else if(objHeat.objHeatCCM.nPrePuNo == CConst.PUID.SMU3)
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrDSToCCM;
								else
									objHeat.fTxClockTemp += (int) TN.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrRHToCCM;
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
		/// It calculates the temperature of the heat after transferring
		/// from CCM to CCM
		/// </summary>
		public void TRCCMtoCCMTx()
		{
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CClockCalTemp) TRCCMtoCCMTx Function Called" );

			try
			{
				if( objHeat.nHeatStage == (int)CConst.HeatStages.hInTRtoCCM )
					if( ( nStage == (int)CConst.HeatStages.hInTRtoCCM ) &&
						( objHeat.objHeatCCM.GetPrePUType() == CConst.PUType.CCM ) )
					{
						DateTime tmEndPoint = mtmClock;

						TimeSpan TS = tmEndPoint.Subtract( tmPoint0 );
					
						objHeat.fTxClockTemp += (int) TS.TotalMinutes * objRawDBInfo.objTiTeLoParams.fTrCCMToCCM;
					}
			}
			catch( Exception e )
			{
				if( ( CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
			}

		}
		
		#endregion
	}
}
