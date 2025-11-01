using System;
using IRISA.Telsoft;
using Logger;
using CmnTelSteelShop;


namespace PCSTTL
{
	/// <summary>
	/// Summary description for CGateway.
	/// </summary>
	public class CCommLayer
	{
		#region Fields

		private CTargetAddr				mobjTargetAddr;
		private CClientHarbor			mobjHarbor;			// harbor of the model function
		private Logger.CLogSession		mobjLog;		    // Harbor of the logger

		private string					mstrAppName;
		private string					mstrHarborName;
		private string					mstrErrorMsg;
		#endregion

		#region Properties
		public CClientHarbor objHarbor
		{
			get{return mobjHarbor;}
		}

		public string strErrorMsg
		{
			get{return mstrErrorMsg; }
		}

	
		#endregion

		#region Constructor
		public CCommLayer(CCmnConst.EFunctionsList eTargetAddr)
		{
			mobjHarbor = null;

			switch (eTargetAddr)
			{
				case CmnTelSteelShop.CCmnConst.EFunctionsList.SimTester:
					mstrAppName = "SimTester";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.ChargeCalculation:
					mstrAppName = "ChargeCalc";
					break;
//				case CmnTelSteelShop.CCmnConst.EFunctionsList.CraneManagement:
//					mstrAppName = "Crane";
//					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Followup:
					mstrAppName = "Followup";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Laboratory:
					mstrAppName = "Lab";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.LadleManagement:
					mstrAppName = "Ladle";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.MISTechMan:
					mstrAppName = "MisTechMan";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager:
					mstrAppName = "PCSManager";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.PowerDemand:
					mstrAppName = "PowerDemand";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.RawMaterial:
					mstrAppName = "RawMaterial";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Rescheduling:
					mstrAppName = "Rescheduling";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Restart:
					mstrAppName = "Restart";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Retiming:
					mstrAppName = "Retiming";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Scheduling:
					mstrAppName = "Scheduling";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.ScrapManagement:
					mstrAppName = "Scrap";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic:
					mstrAppName = "TTL";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.Tundish:
					mstrAppName = "Tundish";
					break;
				case CmnTelSteelShop.CCmnConst.EFunctionsList.ServerDetector:
					mstrAppName = "ServerDetector";
					break;
				default:
					mstrAppName = string.Empty;
					break;
			}

			mstrHarborName = "hb" + mstrAppName;
		
			mobjLog = new Logger.CLogSession();
		}
		#endregion

		#region Methods

		public bool InitTelsoft()
		{
			bool bRetVal = true;
			try
			{
				mobjTargetAddr = new CTargetAddr();
				if( mobjTargetAddr.ReadTargetAddr(true))
				{
					// Create the Application
					CApplication.InitApplication(mstrAppName); 
					
					// Create the Harbor with network visibility
					mobjHarbor = new CClientHarbor(mstrHarborName,EHarborVisibility.Network);

					Logger.CLogSession.InitLogSystem( mobjTargetAddr.strPCSLoggerAddr);
				}
				else
				{
					bRetVal = false;
				}

			}
			catch(Exception e)
			{
				Console.WriteLine(e.Message);
				return false;
			}
			return bRetVal;
		}

		private bool Broadcast( string[] AddressList, CTelegram tel )
		{
#if false
			mobjHarbor.PostTo( string.Join( ",", AddressList ), tel );
#else
			object strLastErrorMsg = null;
			bool bRetVal = true;


			for(int nCnt = 0; nCnt < AddressList.Length; nCnt++)
			{
				try
				{
					if(AddressList[nCnt] != null)
						mobjHarbor.PostTo(AddressList[nCnt],tel);
				}
				catch(Exception e)
				{
					AddressList[nCnt] = null;
					strLastErrorMsg = e.Message;
					bRetVal = false;
				}
			}
			return bRetVal;

//			if( strLastErrorMsg != null )
//				throw new Exception( (string)strLastErrorMsg );
#endif
		}

		public bool SendTel(CTelegram pDeliverTel, CmnTelSteelShop.CCmnConst.EFunctionsList eTargetAddr)
		{
			// PmTelSteelShop.CTelPmHm001 objTel = new PmTelSteelShop.CTelPmHm001();
			bool bRet  = true;
			//int  nCnt = 0;
			try
			{
				switch (eTargetAddr)
				{
					case CmnTelSteelShop.CCmnConst.EFunctionsList.ChargeCalculation:
						mobjHarbor.PostTo(mobjTargetAddr.strChargeCalAddr,pDeliverTel);
						break;
//					case CmnTelSteelShop.CCmnConst.EFunctionsList.CraneManagement:
//						mobjHarbor.PostTo(mobjTargetAddr.strCraneAddr,pDeliverTel);
//						break;

					case CmnTelSteelShop.CCmnConst.EFunctionsList.Followup:
						mobjHarbor.PostTo(mobjTargetAddr.strFollowupAddr,pDeliverTel);
						break;

					case CmnTelSteelShop.CCmnConst.EFunctionsList.Laboratory:
						mobjHarbor.PostTo(mobjTargetAddr.strLabAddr,pDeliverTel);
						break;

					case CmnTelSteelShop.CCmnConst.EFunctionsList.LadleManagement:
						mobjHarbor.PostTo(mobjTargetAddr.strLadleAddr,pDeliverTel);
						break;

					case CmnTelSteelShop.CCmnConst.EFunctionsList.MISTechMan:
						mobjHarbor.PostTo(mobjTargetAddr.strMISTechManAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager:
						mobjHarbor.PostTo(mobjTargetAddr.strPCSManagerAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.PowerDemand:
						mobjHarbor.PostTo(mobjTargetAddr.strPowerDemandAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.RawMaterial:
						mobjHarbor.PostTo(mobjTargetAddr.strRawMaterialAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.Rescheduling:
						mobjHarbor.PostTo(mobjTargetAddr.strReschedulingAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.Restart:
						mobjHarbor.PostTo(mobjTargetAddr.strRestartAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.Retiming:
						mobjHarbor.PostTo(mobjTargetAddr.strRetimingAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.Scheduling:
						mobjHarbor.PostTo(mobjTargetAddr.strSchedulingAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.ScrapManagement:
						mobjHarbor.PostTo(mobjTargetAddr.strScrapAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic:
						mobjHarbor.PostTo(mobjTargetAddr.strTTLAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.Tundish:
						mobjHarbor.PostTo(mobjTargetAddr.strTundishAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.QualityControl:
						mobjHarbor.PostTo(mobjTargetAddr.strQCAddr,pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.StopageMsg:
						mobjHarbor.PostTo(mobjTargetAddr.strStopageMsgAddr,pDeliverTel);
						break;

					case CmnTelSteelShop.CCmnConst.EFunctionsList.ServerDetector:
						mobjHarbor.PostTo(mobjTargetAddr.strSerDetectAddr,pDeliverTel);
						break;

//					case CmnTelSteelShop.CCmnConst.EFunctionsList.OrientDoctor:
//						mobjHarbor.PostTo(mobjTargetAddr.strOrientDoctorAddr,pDeliverTel);
//						break;

					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIChargeCalc:
						bRet = Broadcast( mobjTargetAddr.alHMIChargeCalcAddr, pDeliverTel );
						break;
//					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMICrane:
//						bRet = Broadcast( mobjTargetAddr.alHMICraneAddr, pDeliverTel );
//						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIFollowup:
						bRet = Broadcast( mobjTargetAddr.alHMIFollowupAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMILab:
						bRet = Broadcast( mobjTargetAddr.alHMILabAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMILadle:
						bRet = Broadcast( mobjTargetAddr.alHMILadleAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIMisTechMan:
						bRet = Broadcast( mobjTargetAddr.alHMIMisTechManAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIPowerDemand:
						bRet = Broadcast( mobjTargetAddr.alHMIPowerDemandAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRawMaterial:
						bRet = Broadcast( mobjTargetAddr.alHMIRawMaterialAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRescheduling:
						bRet = Broadcast( mobjTargetAddr.alHMIReschedulingAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRestart:
						bRet = Broadcast( mobjTargetAddr.alHMIRestartAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRetiming:
						bRet = Broadcast( mobjTargetAddr.alHMIRetimingAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIScheduling:
						bRet = Broadcast( mobjTargetAddr.alHMISchedulingAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIScrap:
						bRet = Broadcast( mobjTargetAddr.alHMIScrapAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMITTL:
						bRet = Broadcast( mobjTargetAddr.alHMITTLAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMITundish:
						bRet = Broadcast( mobjTargetAddr.alHMITundishAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon:
						bRet = Broadcast( mobjTargetAddr.alHMICommonAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIQC:
						bRet = Broadcast( mobjTargetAddr.alHMIQCAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIStopage:
						bRet = Broadcast( mobjTargetAddr.alHMIStopageMsgAddr, pDeliverTel );
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF1:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF1, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF2:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF2, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF3:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF3, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF4:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF4, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF5:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF5, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF6:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF6, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF7:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF7, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF8:
						mobjHarbor.PostTo(mobjTargetAddr.strEAF8, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR1:
						mobjHarbor.PostTo(mobjTargetAddr.strAR1, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR2:
						mobjHarbor.PostTo(mobjTargetAddr.strAR2, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR3:
						mobjHarbor.PostTo(mobjTargetAddr.strAR3, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR4:
						mobjHarbor.PostTo(mobjTargetAddr.strAR4, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR5:
						mobjHarbor.PostTo(mobjTargetAddr.strAR5, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR6:
						mobjHarbor.PostTo(mobjTargetAddr.strAR6, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR7:
						mobjHarbor.PostTo(mobjTargetAddr.strAR7, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.AR8:
						mobjHarbor.PostTo(mobjTargetAddr.strAR8, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF1:
						mobjHarbor.PostTo(mobjTargetAddr.strLF1, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF2:
						mobjHarbor.PostTo(mobjTargetAddr.strLF2, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF3:
						mobjHarbor.PostTo(mobjTargetAddr.strLF3, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF4:
						mobjHarbor.PostTo(mobjTargetAddr.strLF4, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF5:
						mobjHarbor.PostTo(mobjTargetAddr.strLF5, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF6:
						mobjHarbor.PostTo(mobjTargetAddr.strLF6, pDeliverTel);
						break;
						//p.s 1395/06/31
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF7:
						mobjHarbor.PostTo(mobjTargetAddr.strLF7, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.LF8:
						mobjHarbor.PostTo(mobjTargetAddr.strLF8, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.CC1:
						mobjHarbor.PostTo(mobjTargetAddr.strCC1, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.CC2:
						mobjHarbor.PostTo(mobjTargetAddr.strCC2, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.CC3:
						mobjHarbor.PostTo(mobjTargetAddr.strCC3, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.CC4:
						mobjHarbor.PostTo(mobjTargetAddr.strCC4, pDeliverTel);
						break;
						//p.s 1395/05/25
					case CmnTelSteelShop.CCmnConst.EFunctionsList.CC5:
						mobjHarbor.PostTo(mobjTargetAddr.strCC5, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.DH:
						mobjHarbor.PostTo(mobjTargetAddr.strDH, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.DS:
						mobjHarbor.PostTo(mobjTargetAddr.strDS, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.RH:
						mobjHarbor.PostTo(mobjTargetAddr.strRH, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.MIS:
						mobjHarbor.PostTo(mobjTargetAddr.strMIS, pDeliverTel);
						break;
					case CmnTelSteelShop.CCmnConst.EFunctionsList.PFN:
						mobjHarbor.PostTo(mobjTargetAddr.strPFN, pDeliverTel);
						break;
					default:
						bRet = false;
						break;
				}
				return true;
			}
			catch(Exception e)
			{
				mstrErrorMsg = e.Message;
				bRet = false;
			}

			return bRet;
		}

		public void WriteLog(string strLog)
		{
			try
			{
				Logger.CLogSession.nPriority = 0;
				mobjLog.WriteLine(strLog);
			}
			catch{}

		}

		public void WriteLog(string strLog , int nLogPriority)
		{
			try
			{
				Logger.CLogSession.nPriority = nLogPriority;
				mobjLog.WriteLine(strLog);
			}
			catch{}
		}

		/// <summary>
		/// This function updates the list of harbors adresses for this model function
		/// </summary>
		/// <returns></returns>
		public bool RefreshDB(bool bServerMode)
		{
			return (mobjTargetAddr.ReadTargetAddr(bServerMode));
		}

		public bool RefreshDB()
		{
			return (mobjTargetAddr.ReadTargetAddr(true)); // read the master addresses
		}

		#endregion
	}
}
