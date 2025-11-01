using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.Win32;


namespace PCSTTL
{
	public class CTargetAddr
	{
		#region Fields

		private string		mstrSchedulingAddr;
		private string		mstrRetimingAddr;
		private string		mstrReschedulingAddr;
		private string		mstrFollowupAddr;
		private string		mstrTTLAddr;
		private string		mstrMISTechManAddr;
//		private string		mstrCraneAddr;
		private string		mstrLadleAddr;
		private string		mstrTundishAddr;
		private string		mstrChargeCalAddr;
		private string		mstrScrapAddr;
		private string		mstrPowerDemandAddr;
		private string		mstrLabAddr;
		private string		mstrRawMaterialAddr;
		private string		mstrRestartAddr;
		private string		mstrPCSManagerAddr;
		private string		mstrPCSLoggerAddr;
		private string		mstrQCAddr;
		private string		mstrStopageMsgAddr;
		private string		mstrSerDetectAddr;
//		private string		mstrOrientDoctorAddr;


		private string[]	malHMISchedulingAddr;
		private string[]	malHMIRetimingAddr;
		private string[]	malHMIReschedulingAddr;
		private string[]	malHMIFollowupAddr;
		private string[]	malHMITTLAddr;
		private string[]	malHMIMisTechManAddr;
		private string[]	malHMICraneAddr;
		private string[]	malHMILadleAddr;
		private string[]	malHMITundishAddr;
		private string[]	malHMIChargeCalcAddr;
		private string[]	malHMIScrapAddr;
		private string[]	malHMIPowerDemandAddr;
		private string[]	malHMILabAddr;
		private string[]	malHMIRawMaterialAddr;
		private string[]	malHMIRestartAddr;
		private string[]	malHMICommonAddr;
		private string[]	malHMIQCAddr;
		private string[]	malHMIStopageMsgAddr;
		private string[]	malHMIOrientDoctorAddr;

		private string		mstrEAF1;
		private string		mstrEAF2;
		private string		mstrEAF3;
		private string		mstrEAF4;
		private string		mstrEAF5;
		private string		mstrEAF6;
		private string		mstrEAF7;
		private string		mstrEAF8;
		private string		mstrLF1;
		private string		mstrLF2;
		private string		mstrLF3;
		private string		mstrLF4;
		private string		mstrLF5;
		//p.s 1395/06/31
		private string		mstrLF7;
		private string		mstrLF8;
		private string		mstrLF6;
		private string		mstrAR1;
		private string		mstrAR2;
		private string		mstrAR3;
		private string		mstrAR4;
		private string		mstrAR5;
		private string		mstrAR6;
		private string		mstrAR7;
		private string		mstrAR8;
		private string		mstrCC1;
		private string		mstrCC2;
		private string		mstrCC3;
		private string		mstrCC4;
		//p.s 1395/05/25
		private string		mstrCC5;
		private string		mstrDH;
		private string		mstrDS;
		private string		mstrRH;
		private string		mstrMIS;
		private string		mstrPFN;

		private string			mstrConnection;    // Connection string for connecting to DB.
		private SqlConnection	mobjconnection;    // SqlConnection for connecting to DB.
		
		private string mstrErrorMsg;
		#endregion
		
		#region Constructor
		public CTargetAddr()
		{
//			malHMISchedulingAddr = new ArrayList();
//			malHMIRetimingAddr = new ArrayList();
//			malHMIReschedulingAddr = new ArrayList();
//			malHMIFollowupAddr = new ArrayList();
//			malHMITTLAddr = new ArrayList();
//			malHMIMisTechManAddr = new ArrayList();
//			malHMICraneAddr = new ArrayList();
//			malHMILadleAddr = new ArrayList();
//			malHMITundishAddr = new ArrayList();
//			malHMIChargeCalcAddr = new ArrayList();
//			malHMIScrapAddr = new ArrayList();
//			malHMIPowerDemandAddr = new ArrayList();
//			malHMILabAddr = new ArrayList();
//			malHMIRawMaterialAddr = new ArrayList();
//			malHMIRestartAddr = new ArrayList();
		}
		#endregion

		#region Properties

		public string strErrorMsg
		{
			get	{return mstrErrorMsg;}
		}

		public string	strSchedulingAddr
		{
			get	{return mstrSchedulingAddr;}
		}

		public string	strRetimingAddr
		{
			get{return mstrRetimingAddr;}
		}

		public string	strReschedulingAddr
		{
			get{return mstrReschedulingAddr;}
		}

		public string	strFollowupAddr
		{
			get{return mstrFollowupAddr;}
		}
		public string	strTTLAddr
		{
			get{return mstrTTLAddr;}
		}
		public string	strMISTechManAddr
		{
			get{return mstrMISTechManAddr;}
		}
//		public string	strCraneAddr
//		{
//			get{return mstrCraneAddr;}
//		}
		public string	strLadleAddr
		{
			get{return mstrLadleAddr;}
		}
		public string	strTundishAddr
		{
			get{return mstrTundishAddr;}
		}
		public string	strChargeCalAddr
		{
			get{return mstrChargeCalAddr;}
		}
		public string	strScrapAddr
		{
			get{return mstrScrapAddr;}
		}
		public string	strPowerDemandAddr
		{
			get{return mstrPowerDemandAddr;}
		}
		public string	strLabAddr
		{
			get{return mstrLabAddr;}
		}
		public string	strRawMaterialAddr
		{
			get{return mstrRawMaterialAddr;}
		}
		public string	strRestartAddr
		{
			get{return mstrRestartAddr;}
		}

		public string	strQCAddr
		{
			get{return mstrQCAddr;}
		}
		public string	strStopageMsgAddr
		{
			get{return mstrStopageMsgAddr;}
		}

		public string	strSerDetectAddr
		{
			get{return mstrSerDetectAddr;}
		}

//		public string	strOrientDoctorAddr
//		{
//			get{return mstrOrientDoctorAddr;}
//		}

		public string	strPCSManagerAddr
		{
			get{return mstrPCSManagerAddr;}
		}

		public string	strPCSLoggerAddr
		{
			get{return mstrPCSLoggerAddr;}
		}

		public string[]	alHMISchedulingAddr
		{
			get{return malHMISchedulingAddr;}
		}
		
		public string[]	alHMIRetimingAddr
		{
			get{return malHMIRetimingAddr;}
		}
		
		public string[]	alHMIReschedulingAddr
		{
			get{return malHMIReschedulingAddr;}
		}

		public string[]	alHMIFollowupAddr
		{
			get{return malHMIFollowupAddr;}
		}

		public string[]	alHMITTLAddr
		{
			get{return malHMITTLAddr;}
		}

		public string[]	alHMIMisTechManAddr
		{
			get{return malHMIMisTechManAddr;}
		}

		public string[]	alHMICraneAddr
		{
			get{return malHMICraneAddr;}
		}

		public string[]	alHMILadleAddr
		{
			get{return malHMILadleAddr;}
		}

		public string[]	alHMITundishAddr
		{
			get{return malHMITundishAddr;}
		}

		public string[]	alHMIChargeCalcAddr
		{
			get{return malHMIChargeCalcAddr;}
		}

		public string[]	alHMIPowerDemandAddr
		{
			get{return malHMIPowerDemandAddr;}
		}

		public string[]	alHMIScrapAddr
		{
			get{return malHMIScrapAddr;}
		}

		public string[]	alHMILabAddr
		{
			get{return malHMILabAddr;}
		}

		public string[]	alHMIRawMaterialAddr
		{
			get{return malHMIRawMaterialAddr;}
		}

		public string[]	alHMIRestartAddr
		{
			get{return malHMIRestartAddr;}
		}

		public string[]	alHMICommonAddr
		{
			get{return malHMICommonAddr;}
		}

		public string[]	alHMIQCAddr
		{
			get{return malHMIQCAddr;}
		}

		public string[]	alHMIStopageMsgAddr
		{
			get{return malHMIStopageMsgAddr;}
		}

		public string[]	alHMIOrientDoctorAddr
		{
			get{return malHMIOrientDoctorAddr;}
		}
		
		public string	strEAF1
		{
			get{return mstrEAF1;}
		}
		public string	strEAF2
		{
			get{return mstrEAF2;}
		}
		public string	strEAF3
		{
			get{return mstrEAF3;}
		}
		public string	strEAF4
		{
			get{return mstrEAF4;}
		}
		public string	strEAF5
		{
			get{return mstrEAF5;}
		}
		public string	strEAF6
		{
			get{return mstrEAF6;}
		}
		public string	strEAF7
		{
			get{return mstrEAF7;}
		}
		public string	strEAF8
		{
			get{return mstrEAF8;}
		}
		
		public string	strLF1
		{
			get{return mstrLF1;}
		}
		public string	strLF2
		{
			get{return mstrLF2;}
		}
		public string	strLF3
		{
			get{return mstrLF3;}
		}
		public string	strLF4
		{
			get{return mstrLF4;}
		}
		public string	strLF5
		{
			get{return mstrLF5;}
		}
		public string	strLF6
		{
			get{return mstrLF6;}
		}
		//p.s 395/06/31
		public string	strLF7
		{
			get{return mstrLF7;}
		}
		public string	strLF8
		{
			get{return mstrLF8;}
		}
		public string	strAR1
		{
			get{return mstrAR1;}
		}
		public string	strAR2
		{
			get{return mstrAR2;}
		}
		public string	strAR3
		{
			get{return mstrAR3;}
		}
		public string	strAR4
		{
			get{return mstrAR4;}
		}
		public string	strAR5
		{
			get{return mstrAR5;}
		}
		public string	strAR6
		{
			get{return mstrAR6;}
		}
		public string	strAR7
		{
			get{return mstrAR7;}
		}
		public string	strAR8
		{
			get{return mstrAR8;}
		}
		public string	strCC1
		{
			get{return mstrCC1;}
		}
		public string	strCC2
		{
			get{return mstrCC2;}
		}
		public string	strCC3
		{
			get{return mstrCC3;}
		}
		public string	strCC4
		{
			get{return mstrCC4;}
		}
		//P.S 1395/05/25
		public string strCC5
		{
			get { return mstrCC5; }
		}
		public string	strDH
		{
			get{return mstrDH;}
		}
		public string	strDS
		{
			get{return mstrDS;}
		}
		public string	strRH
		{
			get{return mstrRH;}
		}
		public string	strMIS
		{
			get{return mstrMIS;}
		}
		public string	strPFN
		{
			get{return mstrPFN;}
		}

		#endregion

		#region Methods
		/// <summary>
		/// Read the target addr( HostName + '\' + Application Name + '.' + Harbor Name) 
		/// </summary>
		/// <returns></returns>
		public bool ReadTargetAddr(bool bServerMode)
		{
			try
			{
				// Added By Ebi
				/*870505--Commented by A.F to solve Registry problem
				RegistryKey objRegKey  = Registry.LocalMachine.OpenSubKey("SOFTWARE");
				RegistryKey objSubRegKey = objRegKey.OpenSubKey("IRISA");
				objSubRegKey  = objSubRegKey.OpenSubKey("DBPath");
				*/
//				mstrConnection   = "workstation id=PCS-Server;packet size=4096;user id=sa;password=pcs;data source=VSQLSRV;persist security info=True;initial catalog=PCSDB;;Max Pool Size=500;Connect Timeout=30;Connection Reset=yes" ;
				mstrConnection = CConst.ConnectionString;
							//objSubRegKey.GetValue("ConnectionString").ToString();
				/*
				objSubRegKey.Close();
				objRegKey.Close();
				*/
				mobjconnection = new SqlConnection(mstrConnection);

				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.ChargeCalculation);
//				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.CraneManagement);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Followup);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Laboratory);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LadleManagement);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.MISTechMan);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.PCSLogger);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.PowerDemand);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.RawMaterial);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Rescheduling);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Restart);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Retiming);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Scheduling);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.ScrapManagement);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.Tundish);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.QualityControl);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.ServerDetector);


				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIChargeCalc);
//				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMICrane);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIFollowup);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMILab);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMILadle);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIMisTechMan);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIPowerDemand);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRawMaterial);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRescheduling);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRestart);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRetiming);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIScheduling);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIScrap);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMITTL);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMITundish);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIQC);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.HMIStopage);

				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF1);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF2);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF3);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF4);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF5);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF6);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF7);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.EAF8);
				
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR1);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR2);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR3);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR4);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR5);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR6);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR7);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.AR8);
			
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF1);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF2);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF3);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF4);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF5);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF6);
				//p.s 1395/06/31
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF7);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.LF8);
	
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.CC1);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.CC2);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.CC3);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.CC4);
				//p.S 1395/05/25
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.CC5);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.DH);
				//p.s 1395/06/31
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.DS);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.RH);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.MIS);
				GetFromDB(bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList.PFN);
			}
			catch(SqlException e)
			{
				mstrErrorMsg = e.Message;
				return false;
			}
		

			return true;
		}

		private static void ObtainAddresses( ref string[] TargetList, ArrayList ScannedList )
		{
			if( ScannedList.Count == 0 )
				return;

			for(int i=ScannedList.Count-1; i>=0; i--)
				if( ScannedList[i] == null )
					ScannedList.RemoveAt( i );
			TargetList = new string[ ScannedList.Count ];
			ScannedList.CopyTo( TargetList );
		}

		static void SetEmptyList(ref string[] List )
		{
			if( List == null )
				List = new string[0];
		}


		private bool GetFromDB(bool bServerMode, CmnTelSteelShop.CCmnConst.EFunctionsList FuncId)
		{
			SqlDataReader dr;

			ArrayList	lalHMISchedulingAddr = new ArrayList();
			ArrayList	lalHMIRetimingAddr = new ArrayList();
			ArrayList	lalHMIReschedulingAddr = new ArrayList();
			ArrayList	lalHMIFollowupAddr = new ArrayList();
			ArrayList	lalHMITTLAddr = new ArrayList();
			ArrayList	lalHMIMisTechManAddr = new ArrayList();
			ArrayList	lalHMICraneAddr = new ArrayList();
			ArrayList	lalHMILadleAddr = new ArrayList();
			ArrayList	lalHMITundishAddr = new ArrayList();
			ArrayList	lalHMIChargeCalcAddr = new ArrayList();
			ArrayList	lalHMIScrapAddr = new ArrayList();
			ArrayList	lalHMIPowerDemandAddr = new ArrayList();
			ArrayList	lalHMILabAddr = new ArrayList();
			ArrayList	lalHMIRawMaterialAddr = new ArrayList();
			ArrayList	lalHMIRestartAddr = new ArrayList();
			ArrayList	lalHMICommonAddr = new ArrayList();
			ArrayList	lalHMIQCAddr = new ArrayList();
			ArrayList	lalHMIStopageMsgAddr = new ArrayList();
			ArrayList	lalHMIOrientDoctorAddr = new ArrayList();

			try
			{
				#region CommandDefinition

				SqlCommand cmd; 
				if(bServerMode)
					cmd = new SqlCommand("usp_GetHarborAddr",mobjconnection);
				else
					cmd = new SqlCommand("usp_GetHarborAddrSlave",mobjconnection);

				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@PartnerId",SqlDbType.SmallInt);
				cmd.Parameters["@PartnerId"].Direction = ParameterDirection.Input;

				#endregion CommandDefinition

				#region ParametersAssignment

				cmd.Parameters["@PartnerId"].Value = FuncId.GetHashCode();

				#endregion ParametersAssignment

				#region DBConnection

				
				mobjconnection.Open(); // Note :If the server does not exeist an error will ocuur
				dr = cmd.ExecuteReader();
				for(; dr.Read() ;)
				{
					switch(FuncId)
					{
							// Read the PCS logger addr
						case CmnTelSteelShop.CCmnConst.EFunctionsList.PCSLogger:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrPCSLoggerAddr = @"LocalHost\PCSLogger.hbPCSLogger";
							// mstrPCSLoggerAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

							// Read the scheduling target addr (for example)
						case CmnTelSteelShop.CCmnConst.EFunctionsList.Scheduling:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrSchedulingAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.Followup:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrFollowupAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.ChargeCalculation:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrChargeCalAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

							//						case CmnTelSteelShop.CCmnConst.EFunctionsList.CraneManagement:
							//							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
							//								mstrCraneAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							//							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.Laboratory:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLabAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.LadleManagement:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLadleAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.MISTechMan:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrMISTechManAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrPCSManagerAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.PowerDemand:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrPowerDemandAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.RawMaterial:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrRawMaterialAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.Rescheduling:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrReschedulingAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.Restart:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrRestartAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.Retiming:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrRetimingAddr= Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.ScrapManagement:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrScrapAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrTTLAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.Tundish:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrTundishAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.QualityControl:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrQCAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.StopageMsg:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrStopageMsgAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.ServerDetector:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrSerDetectAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;

							//						case CmnTelSteelShop.CCmnConst.EFunctionsList.OrientDoctor :
							//							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
							//								mstrOrientDoctorAddr = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							//							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIChargeCalc:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIChargeCalcAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
							//						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMICrane:
							//							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
							//								lalHMICraneAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							//							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIFollowup:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIFollowupAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMILab:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMILabAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMILadle:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMILadleAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIMisTechMan:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIMisTechManAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIPowerDemand:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIPowerDemandAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRawMaterial:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIRawMaterialAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRescheduling:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIReschedulingAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRestart:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIRestartAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIRetiming:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIRetimingAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIScheduling:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMISchedulingAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIScrap:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIScrapAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMITTL:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMITTLAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMITundish:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMITundishAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMICommon:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMICommonAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIQC:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIQCAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIStopage:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								lalHMIStopageMsgAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							break;

							//						case CmnTelSteelShop.CCmnConst.EFunctionsList.HMIOrientDoctor :
							//							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
							//								lalHMIOrientDoctorAddr.Add(Convert.ToString(dr["Ftth_TelsoftHarborAddr"]));
							//							break;

						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF1:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF1 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF2:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF2 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF3:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF3 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF4:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF4 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF5:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF5 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF6:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF6 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF7:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF7 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.EAF8:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrEAF8 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR1:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR1 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR2:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR2 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR3:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR3 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR4:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR4 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR5:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR5 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR6:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR6 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR7:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR7 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.AR8:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrAR8 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.CC1:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrCC1 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.CC2:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrCC2 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.CC3:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrCC3 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.CC4:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrCC4 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
							//p.s 1395/05/25
						case CmnTelSteelShop.CCmnConst.EFunctionsList.CC5:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrCC5 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF1:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF1 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF2:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF2 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF3:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF3 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF4:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF4 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF5:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF5 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF6:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF6 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
							//p.s 1395/06/31
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF7:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF7 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.LF8:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrLF8 = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.DH:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrDH = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
							
						case CmnTelSteelShop.CCmnConst.EFunctionsList.DS:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrDS = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.RH:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrRH = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.MIS:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrMIS = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
						case CmnTelSteelShop.CCmnConst.EFunctionsList.PFN:
							if (!dr.IsDBNull(dr.GetOrdinal("Ftth_TelsoftHarborAddr")))
								mstrPFN = Convert.ToString(dr["Ftth_TelsoftHarborAddr"]);
							break;
				
						default:
							break;
					}
				}
				dr.Close();
				#endregion DBConnection

				#region Convert ArrayLists to string[] arrays
				ObtainAddresses(ref malHMISchedulingAddr, lalHMISchedulingAddr);
				ObtainAddresses(ref malHMIRetimingAddr, lalHMIRetimingAddr);
				ObtainAddresses(ref malHMIReschedulingAddr, lalHMIReschedulingAddr);
				ObtainAddresses(ref malHMIFollowupAddr, lalHMIFollowupAddr);
				ObtainAddresses(ref malHMITTLAddr, lalHMITTLAddr);
				ObtainAddresses(ref malHMIMisTechManAddr, lalHMIMisTechManAddr);
				ObtainAddresses(ref malHMICraneAddr, lalHMICraneAddr);
				ObtainAddresses(ref malHMILadleAddr, lalHMILadleAddr);
				ObtainAddresses(ref malHMITundishAddr, lalHMITundishAddr);
				ObtainAddresses(ref malHMIChargeCalcAddr, lalHMIChargeCalcAddr);
				ObtainAddresses(ref malHMIScrapAddr, lalHMIScrapAddr);
				ObtainAddresses(ref malHMIPowerDemandAddr, lalHMIPowerDemandAddr);
				ObtainAddresses(ref malHMILabAddr, lalHMILabAddr);
				ObtainAddresses(ref malHMIRawMaterialAddr, lalHMIRawMaterialAddr);
				ObtainAddresses(ref malHMIRestartAddr, lalHMIRestartAddr);
				ObtainAddresses(ref malHMICommonAddr, lalHMICommonAddr);
				ObtainAddresses(ref malHMIQCAddr, lalHMIQCAddr );
				ObtainAddresses(ref malHMIStopageMsgAddr, lalHMIStopageMsgAddr);
				ObtainAddresses(ref malHMIOrientDoctorAddr, lalHMIOrientDoctorAddr);
				
				
				#endregion

				#region Fill Empty Lists
				SetEmptyList(ref malHMISchedulingAddr);
				SetEmptyList(ref malHMIRetimingAddr);
				SetEmptyList(ref malHMIReschedulingAddr);
				SetEmptyList(ref malHMIFollowupAddr);
				SetEmptyList(ref malHMITTLAddr);
				SetEmptyList(ref malHMIMisTechManAddr);
				SetEmptyList(ref malHMICraneAddr);
				SetEmptyList(ref malHMILadleAddr);
				SetEmptyList(ref malHMITundishAddr);
				SetEmptyList(ref malHMIChargeCalcAddr);
				SetEmptyList(ref malHMIScrapAddr);
				SetEmptyList(ref malHMIPowerDemandAddr);
				SetEmptyList(ref malHMILabAddr);
				SetEmptyList(ref malHMIRawMaterialAddr);
				SetEmptyList(ref malHMIRestartAddr);
				SetEmptyList(ref malHMICommonAddr);
				SetEmptyList(ref malHMIQCAddr);
				SetEmptyList(ref malHMIStopageMsgAddr);
				SetEmptyList(ref malHMIOrientDoctorAddr);
				#endregion

			}
			catch(SqlException e)
			{
				mstrErrorMsg = e.Message;
				return false;
			}
			finally
			{
				mobjconnection.Close();
			}

			return true;
		}

		
		#endregion

	}
}
