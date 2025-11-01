using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace PCSTTL.DataLayer
{
	/// <summary>
	/// This class holds all necessary constant parameters 
	/// needed for time temperature logic function
	/// </summary>
	public class CTiTeLoParams
	{
		#region Fields
		private static string mstrVersion = "1.0";
		public float fLadleEmptySituation;
		//public int nLFMaxEnergyIncrease;
		//public int[] nFirstOrFly;
		//p.s 1395/06/10
		public int[] nCCM1_FirstOrFly;
		public int[] nCCM2_FirstOrFly;
		public int[] nCCM3_FirstOrFly;
		public int[] nCCM4_FirstOrFly;
		public int[] nCCM5_FirstOrFly;
		public int[,] nTempDrop_MiddleSeq;
		public int nCDI;
		public int nCDD;
		public int nSH;
		public int nTLT;
		public float fLadleRefAlomina;
		public float fLadleRefDolomit;
		public float fLadleRefMagnesite;
		public float fLadleRefSpeanel;
		public float fLadleSkull;
		public float fKinRH;
		public float fKinDH;
		public float fKinDS;
		public float fKinLF;
		public float fKinTap;
		public float fNewLadleTempDrop;
		//public int nTempArcRate;
		//public int nArcLimitTime;
		public float fKinAR;
		public int nMaxTapSMUEndTemp;
		public int nMinTapSMUEndTemp;
		public int nMaxTapLFEndTemp;
		public int nMinTapLFEndTemp;
		public int nMaxLMFBegSMUTemp;
		public int nMinLMFBegSMUTemp;
		public int nMaxLMFEndSMUTemp;
		public int nMinLMFEndSMUTemp;
		public int nMaxLMFBegLFTemp;
		public int nMinLMFBegLFTemp;
		public int nMaxLMFEndLFTemp;
		public int nMinLMFEndLFTemp;
		public int nLimit;
		public float fLadlePreHeating;
		public float fLadleWait;
		public int nLFPowerOn;
		public float fDHCycle;
		public float fDSCycle;
		public float fTapDur;
		public float fTrEAFToLF;
		public float fTrEAFToAR;
		public float fTrEAFToDH;
		public float fTrEAFToDS;
		public float fTrEAFToRH;
		public float fTrARToAR;
		public float fTrARToLF;
		public float fTrARToDH;
		public float fTrARToRH;
		public float fTrARToCCM;
		public float fTrLFToLF;
		public float fTrLFToDH;
		public float fTrLFToDS;
		public float fTrLFToRH;
	    public float fTrARToDS;
		public float fTrLFToCCM;
		public float fTrSMUToSMU;
		public float fTrDHToCCM;
		public float fTrDSToCCM;
		public float fTrCCMToCCM;
		public float fTrRHToCCM;
		public float fARDur;
		public float fLFDur;
		public float fDHDur;
		public float fDSDur;
		public float fRHDur;
		public float fLFPowerOnFactor;
		public int nEAFLimit;
		public int nLFLimit;
		public int nStrringLimit;
		public int nSMULimit;
		public int nDSLimit;
		/// <summary>
		/// Max Tap temperature for heats have SteelGrades with real DH cycle
		/// </summary>
		public int nMaxTapDHTemp;
		/// <summary>
		/// Min Tap temperature for heats have SteelGrades with real DH cycle
		/// </summary>
		/// //p.shams
		public int nMaxTapEnd_DS;
		public int nMinTapEnd_DS;
		public int nMaxDSBeg_DS;
		public int nMinDSBeg_DS;
		public int nMaxDSEnd_DS;
		public int nMinDSEnd_DS;

//p.shams
		public int nMaxBeg_DH;
		public int nMinBeg_DH;
		public int nMaxEnd_DH;
		public int nMinEnd_DH;
//p.shams
		public int nMaxBeg_RH;
		public int nMinBeg_RH;
		public int nMaxEnd_RH;
		public int nMinEnd_RH;
		public int nMinTapDHTemp;
		public int nMinTapRHTemp;
		public int nMaxTapRHTemp;

//		public int nMaxTapEnd_RH;
//		public int nMinTapEnd_RH;
		public int nSuperHeat_LFArrive_LFCycle; //A.F 951029 
		public int nSuperHeat_DHArrive_DHCycle; //A.F 951106 
		public int nSuperHeat_DSArrive_DSCycle; //A.F 951106 
		public int nSuperHeat_RHArrive_RHCycle; //A.F 951106 
		public int nSuperHeat_DHArrive_AR_LDHCycle; //A.F 951106 


		private CCommLayer mpCommLayer;
		#endregion

		#region Properties
		#endregion

		#region Constructor
		public CTiTeLoParams(CCommLayer pobjCommLayer)
		{
			mstrVersion = "CTiTeloParams Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			//nFirstOrFly = new int[(int)PCSTTL.CConst._MAXSTEELGROUP];
			//p.s 1395/06/10
			nCCM1_FirstOrFly = new int[(int)PCSTTL.CConst._MAXSTEELGROUP];
			nCCM3_FirstOrFly = new int[(int)PCSTTL.CConst._MAXSTEELGROUP];
			nCCM4_FirstOrFly = new int[(int)PCSTTL.CConst._MAXSTEELGROUP];
			nCCM5_FirstOrFly = new int[(int)PCSTTL.CConst._MAXSTEELGROUP];
			nCCM2_FirstOrFly = new int[(int)PCSTTL.CConst._MAXSTEELGROUP];
			nTempDrop_MiddleSeq = new int[(int)PCSTTL.CConst._MAXSTEELGROUP , (int)PCSTTL.CConst._MaxCCMs];

			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)" + mstrVersion );
		}
		#endregion

		#region Methods
		/// <summary>
		/// It reads all TiTeLo parameters
		/// </summary>
		/// <returns></returns>
		public bool Read()
		{
			SqlCommand objScmd;
			SqlCommand objScmdFactor;
		    SqlDataReader objSdr;
			SqlDataAdapter objSda;
			bool bFlag = true;
			
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CTiTeLoParams) Read Function Called" );

			SqlConnection objScnn = new SqlConnection( CTiTeLoManager.strConnection );
			objScmd = new SqlCommand( "",objScnn );
			objScmd.CommandType = CommandType.StoredProcedure;
			objScmd.CommandText = "usp_ReadTiTeLoParams";

			objScmdFactor = new SqlCommand( "",objScnn );
			objScmdFactor.CommandType = CommandType.StoredProcedure;
			objScmdFactor.CommandText = "usp_TtReadMaterialsTempFactor";

			objSda = new SqlDataAdapter( objScmdFactor );

			try
			{
				objScnn.Open();
				objSdr = objScmd.ExecuteReader();

				while( objSdr.Read() )
				{
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadleEmptySituation") ) )
						fLadleEmptySituation = (float)(Convert.ToDouble(objSdr["Ftp_LadleEmptySituation"]));

//					if(!objSdr.IsDBNull(objSdr.GetOrdinal("Ftp_LFMaxEnergyIncrease")))
//						nLFMaxEnergyIncrease=Convert.ToInt32(objSdr["Ftp_LFMaxEnergyIncrease"]);

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_CDI") ) )
						nCDI = Convert.ToInt32( objSdr["Ftp_CDI"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_CDD") ) )
						nCDD = Convert.ToInt32( objSdr["Ftp_CDD"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SHTemp") ) )
						nSH = Convert.ToInt32( objSdr["Ftp_SHTemp"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TLT") ) )
						nTLT = Convert.ToInt32( objSdr["Ftp_TLT"] );

//					if(!objSdr.IsDBNull(objSdr.GetOrdinal("Ftp_ArcLimitTime")))
//						nArcLimitTime=Convert.ToInt32(objSdr["Ftp_ArcLimitTime"]);

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadleRefAlomina") ) )
						fLadleRefAlomina = (float)( Convert.ToDouble( objSdr["Ftp_LadleRefAlomina"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadleRefDolomit") ) )
						fLadleRefAlomina = (float)( Convert.ToDouble( objSdr["Ftp_LadleRefDolomit"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadleRefMagnesite") ) )
						fLadleRefMagnesite = (float)( Convert.ToDouble( objSdr["Ftp_LadleRefMagnesite"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadleRefSpeanel") ) )
						fLadleRefSpeanel = (float)( Convert.ToDouble( objSdr["Ftp_LadleRefSpeanel"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LaldeSkull") ) )
						fLadleSkull = (float)( Convert.ToDouble( objSdr["Ftp_LaldeSkull"] ) );

//					if(!objSdr.IsDBNull(objSdr.GetOrdinal("Ftp_TempArcRate")))
//						nTempArcRate=Convert.ToInt32(objSdr["Ftp_TempArcRate"]);

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_NewLadleTempDrop") ) )
						fNewLadleTempDrop = (float)( Convert.ToDouble( objSdr["Ftp_NewLadleTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_InDHTempDrop") ) )
						fKinDH = (float)( Convert.ToDouble( objSdr["Ftp_InDHTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_InDSTempDrop") ) )
						fKinDS = (float)( Convert.ToDouble( objSdr["Ftp_InDSTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_InRHTempDrop") ) )
						fKinRH = (float)( Convert.ToDouble(objSdr["Ftp_InRHTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_InLFTempDrop") ) )
						fKinLF = (float)( Convert.ToDouble( objSdr["Ftp_InLFTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal( "Ftp_InTapTempDrop" ) ) )
						fKinTap = (float)( Convert.ToDouble( objSdr["Ftp_InTapTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_InARTempDrop") ) )
						fKinAR = (float)( Convert.ToDouble( objSdr["Ftp_InARTempDrop"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxTapEnd_SMU") ) )
						nMaxTapSMUEndTemp = Convert.ToInt32( objSdr["Ftp_MaxTapEnd_SMU"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinTapEnd_SMU") ) )
						nMinTapSMUEndTemp = Convert.ToInt32( objSdr["Ftp_MinTapEnd_SMU"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxTapEnd_LF") ) )
						nMaxTapLFEndTemp = Convert.ToInt32( objSdr["Ftp_MaxTapEnd_LF"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinTapEnd_LF") ) )
						nMinTapLFEndTemp = Convert.ToInt32( objSdr["Ftp_MinTapEnd_LF"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUBeg_SMU") ) )
						nMaxLMFBegSMUTemp = Convert.ToInt32( objSdr["Ftp_MaxArSMUBeg_SMU"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUBeg_SMU") ) )
						nMinLMFBegSMUTemp = Convert.ToInt32(objSdr["Ftp_MinArSMUBeg_SMU"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUEnd_SMU") ) )
						nMaxLMFEndSMUTemp = Convert.ToInt32( objSdr["Ftp_MaxArSMUEnd_SMU"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUEnd_SMU") ) )
						nMinLMFEndSMUTemp = Convert.ToInt32( objSdr["Ftp_MinArSMUEnd_SMU"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUBeg_LF") ) )
						nMaxLMFBegLFTemp = Convert.ToInt32( objSdr["Ftp_MaxArSMUBeg_LF"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUBeg_LF") ) )
						nMinLMFBegLFTemp = Convert.ToInt32( objSdr["Ftp_MinArSMUBeg_LF"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUEnd_LF") ) )
						nMaxLMFEndLFTemp = Convert.ToInt32( objSdr["Ftp_MaxArSMUEnd_LF"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUEnd_LF") ) )
						nMinLMFEndLFTemp = Convert.ToInt32( objSdr["Ftp_MinArSMUEnd_LF"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_Limit") ) )
						nLimit = Convert.ToInt32( objSdr["Ftp_Limit"] );
					//p.shams
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_EAFLimit") ) )
						nEAFLimit = Convert.ToInt32( objSdr["Ftp_EAFLimit"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LFLimit") ) )
						nLFLimit = Convert.ToInt32( objSdr["Ftp_LFLimit"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_StrringLimit") ) )
						nStrringLimit = Convert.ToInt32( objSdr["Ftp_StrringLimit"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SMULimit") ) )
						nSMULimit = Convert.ToInt32( objSdr["Ftp_SMULimit"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_DSLimit") ) )
						nDSLimit = Convert.ToInt32( objSdr["Ftp_DSLimit"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadlePreheating") ) )
						fLadlePreHeating = (float)( Convert.ToDouble( objSdr["Ftp_LadlePreheating"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LadleWait") ) )
						fLadleWait = (float)( Convert.ToDouble(objSdr["Ftp_LadleWait"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LFPowerOn") ) )
						nLFPowerOn = Convert.ToInt32( objSdr["Ftp_LFPowerOn"] );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_DHCycle") ) )
						fDHCycle = (float)( Convert.ToDouble(objSdr["Ftp_DHCycle"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_DSCycle") ) )
						fDSCycle = (float)( Convert.ToDouble(objSdr["Ftp_DSCycle"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TapDurFactor") ) )
						fTapDur = (float)( Convert.ToDouble( objSdr["Ftp_TapDurFactor"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrEAFToLF") ) )
						fTrEAFToLF = (float)( Convert.ToDouble( objSdr["Ftp_TrEAFToLF"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrEAFToAR") ) )
						fTrEAFToAR = (float)( Convert.ToDouble( objSdr["Ftp_TrEAFToAR"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrEAFToDH") ) )
						fTrEAFToDH = (float)( Convert.ToDouble( objSdr["Ftp_TrEAFToDH"] ) );
				

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrEAFToDS") ) )
						fTrEAFToDS = (float)( Convert.ToDouble( objSdr["Ftp_TrEAFToDS"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrEAFToRH") ) )
						fTrEAFToRH = (float)( Convert.ToDouble( objSdr["Ftp_TrEAFToRH"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrARToAR") ) )
						fTrARToAR = (float)( Convert.ToDouble(objSdr["Ftp_TrARToAR"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrARToLF") ) )
						fTrARToLF = (float)( Convert.ToDouble(objSdr["Ftp_TrARToLF"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrARToDH") ) )
						fTrARToDH = (float)( Convert.ToDouble(objSdr["Ftp_TrARToDH"] ) );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrARToDS") ) )
						fTrARToDS = (float)( Convert.ToDouble(objSdr["Ftp_TrARToDS"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrARToRH") ) )
						fTrARToRH = (float)( Convert.ToDouble( objSdr["Ftp_TrARToRH"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrARToCCM") ) )
						fTrARToCCM = (float)( Convert.ToDouble( objSdr["Ftp_TrARToCCM"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrLFToLF") ) )
						fTrLFToLF = (float)( Convert.ToDouble( objSdr["Ftp_TrLFToLF"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrLFToDH") ) )
						fTrLFToDH = (float)( Convert.ToDouble(objSdr["Ftp_TrLFToDH"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrLFToDS") ) )
						fTrLFToDS = (float)( Convert.ToDouble(objSdr["Ftp_TrLFToDS"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrLFToRH") ) )
						fTrLFToRH = (float)( Convert.ToDouble(objSdr["Ftp_TrLFToRH"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrLFToCCM") ) )
						fTrLFToCCM = (float)( Convert.ToDouble(objSdr["Ftp_TrLFToCCM"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrSMUToSMU") ) )
						fTrSMUToSMU = (float)( Convert.ToDouble( objSdr["Ftp_TrSMUToSMU"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrDHToCCM") ) )
						fTrDHToCCM = (float)( Convert.ToDouble( objSdr["Ftp_TrDHToCCM"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrDSToCCM") ) )
						fTrDSToCCM = (float)( Convert.ToDouble( objSdr["Ftp_TrDSToCCM"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrCCMToCCM") ) )
						fTrCCMToCCM = (float)( Convert.ToDouble( objSdr["Ftp_TrCCMToCCM"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_TrRHToCCM") ) )
						fTrRHToCCM = (float)( Convert.ToDouble( objSdr["Ftp_TrRHToCCM"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_ARDurFactor") ) )
						fARDur = (float)( Convert.ToDouble( objSdr["Ftp_ARDurFactor"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LFDurFactor") ) )
						fLFDur = (float)( Convert.ToDouble( objSdr["Ftp_LFDurFactor"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_DHDurFactor") ) )
						fDHDur = (float)( Convert.ToDouble( objSdr["Ftp_DHDurFactor"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_DSDurFactor") ) )
						fDSDur = (float)( Convert.ToDouble( objSdr["Ftp_DSDurFactor"] ) );


					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_RHDurFactor") ) )
						fRHDur = (float)( Convert.ToDouble( objSdr["Ftp_RHDurFactor"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_LFPowerOnFactor") ) )
						fLFPowerOnFactor = (float)( Convert.ToDouble( objSdr["Ftp_LFPowerOnFactor"] ) );

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxTapEnd_DH") ) )
						nMaxTapDHTemp = Convert.ToInt32( objSdr["Ftp_MaxTapEnd_DH"] ) ;

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinTapEnd_DH") ) )
						nMinTapDHTemp = Convert.ToInt32( objSdr["Ftp_MinTapEnd_DH"] ) ;
//p.shams
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUBeg_DH") ) )
						nMaxBeg_DH = Convert.ToInt32( objSdr["Ftp_MaxArSMUBeg_DH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUBeg_DH") ) )
						nMinBeg_DH = Convert.ToInt32( objSdr["Ftp_MinArSMUBeg_DH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUEnd_DH") ) )
						nMaxEnd_DH = Convert.ToInt32( objSdr["Ftp_MaxArSMUEnd_DH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUEnd_DH") ) )
						nMinEnd_DH = Convert.ToInt32( objSdr["Ftp_MinArSMUEnd_DH"] ) ;



//p.shams

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinTapEnd_RH") ) )
						nMinTapRHTemp = Convert.ToInt32( objSdr["Ftp_MinTapEnd_RH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxTapEnd_RH") ) )
						nMaxTapRHTemp = Convert.ToInt32( objSdr["Ftp_MaxTapEnd_RH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUBeg_RH") ) )
						nMaxBeg_RH = Convert.ToInt32( objSdr["Ftp_MaxArSMUBeg_RH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUBeg_RH") ) )
						nMinBeg_RH = Convert.ToInt32( objSdr["Ftp_MinArSMUBeg_RH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUEnd_RH") ) )
						nMaxEnd_RH = Convert.ToInt32( objSdr["Ftp_MaxArSMUEnd_RH"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUEnd_RH") ) )
						nMinEnd_RH = Convert.ToInt32( objSdr["Ftp_MinArSMUEnd_RH"] ) ;






//p.shams

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxTapEnd_DS") ) )
						nMaxTapEnd_DS = Convert.ToInt32( objSdr["Ftp_MaxTapEnd_DS"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinTapEnd_DS") ) )
						nMinTapEnd_DS = Convert.ToInt32( objSdr["Ftp_MinTapEnd_DS"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUBeg_DS") ) )
						nMaxDSBeg_DS = Convert.ToInt32( objSdr["Ftp_MaxArSMUBeg_DS"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUBeg_DS") ) )
						nMinDSBeg_DS = Convert.ToInt32( objSdr["Ftp_MinArSMUBeg_DS"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MaxArSMUEnd_DS") ) )
						nMaxDSEnd_DS = Convert.ToInt32( objSdr["Ftp_MaxArSMUEnd_DS"] ) ;
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_MinArSMUEnd_DS") ) )
						nMinDSEnd_DS = Convert.ToInt32( objSdr["Ftp_MinArSMUEnd_DS"] ) ;
					//A.F 951029
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SuperHeat_LFArrive_LFCycle") ) )
						nSuperHeat_LFArrive_LFCycle = Convert.ToInt32( objSdr["Ftp_SuperHeat_LFArrive_LFCycle"] ) ;

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SuperHeat_DHArrive_DHCycle") ) )
						nSuperHeat_DHArrive_DHCycle = Convert.ToInt32( objSdr["Ftp_SuperHeat_DHArrive_DHCycle"] ) ;

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SuperHeat_DHArrive_DHCycle") ) )
						nSuperHeat_DHArrive_DHCycle = Convert.ToInt32( objSdr["Ftp_SuperHeat_DHArrive_AR_LDHCycle"] ) ;

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SuperHeat_RHArrive_RHCycle") ) )
						nSuperHeat_RHArrive_RHCycle = Convert.ToInt32( objSdr["Ftp_SuperHeat_RHArrive_RHCycle"] ) ;

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SuperHeat_DSArrive_DSCycle") ) )
						nSuperHeat_DSArrive_DSCycle = Convert.ToInt32( objSdr["Ftp_SuperHeat_DSArrive_DSCycle"] ) ;

					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftp_SuperHeat_DSArrive_DSCycle") ) )
						nSuperHeat_DHArrive_AR_LDHCycle = Convert.ToInt32( objSdr["Ftp_SuperHeat_DHArrive_AR_LDHCycle"] ) ;
				}
				
				objSdr.Close();
				
				objScmd.CommandText = "usp_TtReadParams2";
				objSdr = objScmd.ExecuteReader();
				//p.s 1395/06/10
				//To retrieving index,consider index must be index+1 because steelgroup starts from 1
				for( int i = 0; objSdr.Read(); i++ )
				{
					//if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_FirstOrFlyTempDrop") ) )
					//	nFirstOrFly[i] = Convert.ToInt32( objSdr["Ftsg_FirstOrFlyTempDrop"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_CCM1_FirstOrFlyTempDrop") ) )
						nCCM1_FirstOrFly[i] = Convert.ToInt32( objSdr["Ftsg_CCM1_FirstOrFlyTempDrop"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_CCM3_FirstOrFlyTempDrop") ) )
						nCCM3_FirstOrFly[i] = Convert.ToInt32( objSdr["Ftsg_CCM3_FirstOrFlyTempDrop"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_CCM4_FirstOrFlyTempDrop") ) )
						nCCM4_FirstOrFly[i] = Convert.ToInt32( objSdr["Ftsg_CCM4_FirstOrFlyTempDrop"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_CCM5_FirstOrFlyTempDrop") ) )
						nCCM5_FirstOrFly[i] = Convert.ToInt32( objSdr["Ftsg_CCM5_FirstOrFlyTempDrop"] );
				}
				objSdr.Close();
				objScmd.CommandText = "usp_TtReadParams2_CCM2";
				objSdr = objScmd.ExecuteReader();

				//To retrieving index,consider index must be index+1 because steelgroup starts from 1
				for( int i = 0; objSdr.Read(); i++ )
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_CCM2_FirstOrFlyTempDrop") ) )
						nCCM2_FirstOrFly[i] = Convert.ToInt32( objSdr["Ftsg_CCM2_FirstOrFlyTempDrop"] );

				objSdr.Close();
				objScmd.CommandText = "usp_TtReadTempDrop_MiddleSeq";
				objSdr = objScmd.ExecuteReader();

				for( int i = 0; objSdr.Read(); i++ )
				{
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_MiddleSeqTempDrop_CCM1") ) )
						nTempDrop_MiddleSeq[i,0] = Convert.ToInt32( objSdr["Ftsg_MiddleSeqTempDrop_CCM1"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_MiddleSeqTempDrop_CCM2") ) )
						nTempDrop_MiddleSeq[i,1] = Convert.ToInt32( objSdr["Ftsg_MiddleSeqTempDrop_CCM2"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_MiddleSeqTempDrop_CCM3") ) )
						nTempDrop_MiddleSeq[i,2] = Convert.ToInt32( objSdr["Ftsg_MiddleSeqTempDrop_CCM3"] );
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_MiddleSeqTempDrop_CCM4") ) )
						nTempDrop_MiddleSeq[i,3] = Convert.ToInt32( objSdr["Ftsg_MiddleSeqTempDrop_CCM4"] );
					//p.s 1395/05/27
					if( !objSdr.IsDBNull( objSdr.GetOrdinal("Ftsg_MiddleSeqTempDrop_CCM5") ) )
						nTempDrop_MiddleSeq[i,4] = Convert.ToInt32( objSdr["Ftsg_MiddleSeqTempDrop_CCM5"] );
				}
				
				objSdr.Close();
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
		#endregion
	}
}
