using System;
using CmnTelSteelShop;
using IRISA.Telsoft;
using PmTelSteelShop;
using Microsoft.Win32;

namespace PCSTTL
{
	/// <summary>
	/// This class contains the 'main' function of model first of all
	/// it registers model function in 'PCSManager' then waits to get any telegram to process
	/// </summary>
	class CTiTeLoManager
	{
		#region Fields
		public static short nTTLRunning;//A.F 900923
		private static string mstrVersion = "1.0";
		private static CCommLayer mobjCommLayer;
		public static string strConnection;// connection string used anywhere in the project
		private static bool	bServerMode = false; // Master = true , Slave = false
		private static DataLayer.CGeneralEntity		objGeneralEntity;//object to setting model function waiting or processing in DB
		#endregion
								
		#region Methods
		/// <summary>
		/// This function is written to make the model compatible with server detector when the model
		/// is running at a client
		/// </summary>
		private static void CheckServerMode()
		{
			bServerMode = false;
			RegistryKey objRegKey  = Registry.LocalMachine.OpenSubKey("SOFTWARE");
			RegistryKey objSubRegKey = objRegKey.OpenSubKey("IRISA");
			objSubRegKey = objSubRegKey.OpenSubKey("Telsoft");
			string mstrComputerName = objSubRegKey.GetValue("LocalHostName").ToString();
			objSubRegKey.Close();
			objRegKey.Close();

			if((mstrComputerName.ToUpper() != "SERVER1") && (mstrComputerName.ToUpper() != "SERVER2"))
				bServerMode = true;
		}

		/// <summary>
		/// Set Master/ Slave mode 
		/// </summary>
		private static void ProcessTelSvMf001(CTelSvMf001 objTelServerMode )
		{
			if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0) != 0)
				mobjCommLayer.WriteLog("--->(Laboratory) Tel SvMf001(Set Master/ Slave mode) recieved");

			bServerMode = objTelServerMode.bMasterMode;
			mobjCommLayer.RefreshDB(bServerMode);
			if(bServerMode)
				objGeneralEntity.SetModelRunningMode(true);

			// Inform the PCS Manager by sending TelMfPm003
			CTelMfPm003 objTelMfPm003= new CmnTelSteelShop.CTelMfPm003();
			objTelMfPm003.bMasterMode = bServerMode;

			if(mobjCommLayer.SendTel(objTelMfPm003 ,CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager))
			{
				if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0) != 0)
					mobjCommLayer.WriteLog("--->(TTL) Tel MfPm003(Respone to Set Server Mode) sent to PCS Manager");
			}
			else
			{
				if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0) != 0)
					mobjCommLayer.WriteLog("--->(TTL) MfPm003(Respone to Set Server Mode) could not be sent to PCS Manager");
			}
		}

		/// <summary>
		/// This function registers the TiTeLo model function to PCSManager
		/// </summary>
		/// <returns></returns>
		private static void Register()
		{
			CTelMfPm001 objSendTel  = new CmnTelSteelShop.CTelMfPm001();
			objSendTel.eModelId = CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic;

			try
			{
				if( bServerMode)
				{
					mobjCommLayer.SendTel(objSendTel,CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager);
					mobjCommLayer.SendTel(objSendTel,CmnTelSteelShop.CCmnConst.EFunctionsList.ServerDetector);
				
				}
				else
				{
					mobjCommLayer.objHarbor.PostTo(@"LocalHost\PcsManager.hbPcsManager",objSendTel);
					mobjCommLayer.objHarbor.PostTo(@"LocalHost\ServerDetector.hbServerDetector",objSendTel);	
				}
				if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0) != 0)
					mobjCommLayer.WriteLog("--->(TTL) Registered successfully");
			}
			catch(Exception ex )
			{
				if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0) != 0)
				{	
					mobjCommLayer.WriteLog("--->(TTL) Could not be registered successfully");
					mobjCommLayer.WriteLog(ex.Message+ex.StackTrace);
				}
			}

		}
		/// <summary>
		/// This function unregisters the TiTeLo model function to PCSManager
		/// </summary>
		/// <returns></returns>
		private static void Unregister()
		{
			CTelMfPm002 objTelMfPm002 = new CTelMfPm002();
#if DEBUG
			//mobjCommLayer.WriteLog("---->(PCSTTL) UnRegister called");
#endif
			try
			{
				//sending unregister telegram to PCSManager
				mobjCommLayer.SendTel(objTelMfPm002,CmnTelSteelShop.CCmnConst.EFunctionsList.PCSManager);

				if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1)!=0)
					mobjCommLayer.WriteLog("---->(PCSTTL) unregistered in PCSManager successfully");
				
			}
			catch(Exception ex)
			{
				if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1)!=0)
				{
					mobjCommLayer.WriteLog("---->(PCSTTL) was not unregistered in PCSManager successfully",
						(byte)CConst.LogPriority.Error);
					mobjCommLayer.WriteLog(ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error);
				}
			}
		}
		#endregion

		#region Model Function StartPoint
		/// <summary>
		/// It registers model function to PCSManager and is responsible to do
		/// the needed tasks after recieving telegram.
		/// </summary>
		[STAThread]
		static void Main(string[] args)
		{
			#region Initializing Fields

			bool bIsTiTeLoRunning = true;
			CTelegram objRecTel;

			PCSTTL.BusinessLayer.CTiTeLoBusiness objTiTeLoBusiness;

			//Setting Debugging Level
			BusinessLayer.CDebugInput.objDebugInput.eGroupPattern= 0/*CConst.EGroupPattern.CommLayerL1 |
				CConst.EGroupPattern.TTLL0 | CConst.EGroupPattern.TTLL1 | CConst.EGroupPattern.TTLL2|
				CConst.EGroupPattern.TTLL3 | CConst.EGroupPattern.TTLL4*/;

			
			
			#endregion

			try
			{
				CheckServerMode();
				
				//Getting ConnectionString
				/*870505--commented by A.F to solve Registry problem
				RegistryKey objRegKey  = Registry.LocalMachine.OpenSubKey("SOFTWARE");
				RegistryKey objSubRegKey = objRegKey.OpenSubKey("IRISA");
				objSubRegKey  = objSubRegKey.OpenSubKey("DBPath");
				*/
//				strConnection   = "workstation id=PCS-Server;packet size=4096;user id=sa;password=pcs;data source=VSQLSRV;persist security info=True;initial catalog=PCSDB;;Max Pool Size=500;Connect Timeout=30;Connection Reset=yes" ;
				strConnection = CConst.ConnectionString;
				//objSubRegKey.GetValue("ConnectionString").ToString();
				/*
				objSubRegKey.Close();
				objRegKey.Close();
				*/

				mobjCommLayer = new CCommLayer(CmnTelSteelShop.CCmnConst.EFunctionsList.TimeTemperatureLogic);
				
				if(mobjCommLayer.InitTelsoft())
				{
					if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1)!=0)
						mobjCommLayer.WriteLog( "---->(PCSTTL)Main Function Ver"+mstrVersion+" Called" );

					objTiTeLoBusiness = new PCSTTL.BusinessLayer.CTiTeLoBusiness(mobjCommLayer);
					objGeneralEntity = new PCSTTL.DataLayer.CGeneralEntity(mobjCommLayer);

					mobjCommLayer.RefreshDB(bServerMode);
					Register();
					nTTLRunning = 5;
					if( bServerMode )
					{
						if(!(objGeneralEntity.SetModelRunningMode(true)))
						{	
							if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1)!=0)
								mobjCommLayer.WriteLog("(PCSTTL)Updating RunningModeFlag in database was not successful",
									(byte)CConst.LogPriority.Warning);
						}
					}
					
					#region Getting Telegram Loop

					while(bIsTiTeLoRunning)
					{
						try
						{
							if( mobjCommLayer.objHarbor.WaitForTelegram(100)!=0 )
							{
								objRecTel = mobjCommLayer.objHarbor.ReadTelegram();

								if( bServerMode )
								{
									if( !(objGeneralEntity.SetModelProcessingMode(true)) )
									{
										if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern &
											CConst.EGroupPattern.TTLL1)!=0)
											mobjCommLayer.WriteLog("(PCSTTL)Updating ProcessingModeFlag in database was not successful",
												(byte)CConst.LogPriority.Warning);
									}
								}

								switch( objRecTel.nTelegramId )
								{
										//telegram for TTL from HMI
										//if DailyLineNo specified run for specified DailyLineNo
										//else run for any heat under product
									case (uint)TtTelSteelShop.CTtConst.ETelegramId.TelHmTt001:
										if( bServerMode )
										{
											objTiTeLoBusiness.bHeatTempRegister = true;
											if((objRecTel as TtTelSteelShop.CTelHmTt001).lDailyLineNo==0)
												objTiTeLoBusiness.TiTeLoTotal();
											else
												objTiTeLoBusiness.TiTeLoSingle( (objRecTel as TtTelSteelShop.CTelHmTt001).lDailyLineNo );
										}
										break;

										// telegram for TTL from Retiming Model
									case (uint)RtTelSteelShop.CRtConst.ETelegramId.TelRtTt001:
										if( bServerMode )
											if(nTTLRunning == 5)
											{
												objTiTeLoBusiness.bHeatTempRegister = true;
												nTTLRunning = 0;
											}
											objTiTeLoBusiness.TiTeLoTotal();
											nTTLRunning ++;
										break;

										//telegram from PCSManager for shutting down the model
									case (uint)PmTelSteelShop.CPmConst.EPmTelegramId.TelPmMf001:
										Unregister();
										bIsTiTeLoRunning=false;

										if( bServerMode )
										{
											if(!(objGeneralEntity.SetModelRunningMode(false)))
											{
												if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern &
													CConst.EGroupPattern.TTLL1)!=0)
													mobjCommLayer.WriteLog("(PCSTTL)Updating RunningModeFlag in database was not successful",
														(byte)CConst.LogPriority.Warning);
											}
										}
										break;

										//setting debugging level telegram
									case (uint)PmTelSteelShop.CPmConst.EPmTelegramId.TelPmMf002:
										BusinessLayer.CDebugInput.objDebugInput.eGroupPattern=( CConst.EGroupPattern )
											(objRecTel as CTelPmMf002).lDebugLevel;
										break;

										//Refresh Commlayer DataBase
									case (uint)PmTelSteelShop.CPmConst.EPmTelegramId.TelPmMf004:
										if(!mobjCommLayer.RefreshDB())
										{
											if(( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1)!=0)
												mobjCommLayer.WriteLog("--->(TTL) Refresh Data Base was not successful",(byte)CConst.LogPriority.Warning);
										}
										else
										{
											if(( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL1)!=0)
												mobjCommLayer.WriteLog("(Charge Calculation) Refresh Data Base was successful");
										}
										break;
									case (int)CPmConst.EPmTelegramId.TelSvMf001:
										ProcessTelSvMf001(objRecTel as CTelSvMf001);
										break;
								}
							
								if( bServerMode )
								{
									if(!(objGeneralEntity.SetModelProcessingMode(false)))
									{
										if((BusinessLayer.CDebugInput.objDebugInput.eGroupPattern &
											CConst.EGroupPattern.TTLL1)!=0)
											mobjCommLayer.WriteLog("(PCSTTL)Updating ProcessingModeFlag in database was not successful",
												(byte)CConst.LogPriority.Warning);
									}
								}
							}
						}
						catch( Exception ex )
						{
							if((PCSTTL.BusinessLayer.CDebugInput.objDebugInput.eGroupPattern &
								PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
								mobjCommLayer.WriteLog(ex.Message+ex.StackTrace,
									(byte)PCSTTL.CConst.LogPriority.Error);
						}
					}
			
					#endregion
				}					
			}
			catch(Exception ex)
			{
				if((PCSTTL.BusinessLayer.CDebugInput.objDebugInput.eGroupPattern &
					PCSTTL.CConst.EGroupPattern.TTLL0)!=0)
					mobjCommLayer.WriteLog(ex.Message+ex.StackTrace,(byte)PCSTTL.CConst.LogPriority.Error);
			}
		}

		#endregion
	}
}
		
	

