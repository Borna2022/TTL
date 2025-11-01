using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace PCSTTL.DataLayer
{
	/// <summary>
	/// This class contains all readed data from database
	/// </summary>
	public class CRawDBInfo
	{
		#region Fields
		private static string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;
		public CTiTeLoParams objTiTeLoParams;
		private CEntityManager mobjEntityManager;
		private DataTable mobjMaterialsTempFactor;
		private DataTable mobjMaterialsValue;
		private DataTable mobjStCodeTapAdditive;
		private DataTable mobjARFactors;
		/// <summary>
		/// list of steel grades with real DH Cycles
		/// ,added by A.F 9105
		/// </summary>
		public DataTable dt_StlGrd_DH_real;
		public DataTable dt_StlGrd_DS_real;

		#endregion

		#region Propeties
		#endregion

		#region Constructor
		public CRawDBInfo(CCommLayer pobjCommlayer)
		{
			mstrVersion = "CRawDBInfo Class Rev 1.0";
			mpCommLayer = pobjCommlayer;
			objTiTeLoParams = new CTiTeLoParams( mpCommLayer );
			mobjEntityManager = new CEntityManager( mpCommLayer );
			mobjMaterialsTempFactor = new DataTable();
			mobjMaterialsValue = new DataTable();
			mobjStCodeTapAdditive = new DataTable();
			dt_StlGrd_DH_real = mobjEntityManager.ReadSteelGrades_DH_RealCycle();
			dt_StlGrd_DS_real=mobjEntityManager.ReadSteelGrades_DS_RealCycle();
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)" + mstrVersion );

		}

		#endregion

		#region Methods
		/// <summary>
		/// This function reads the needed data from database
		/// </summary>
		/// <returns></returns>
		public bool Read()
		{
			bool bFlag=true;

			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CRawDBInfo) Read Function Called" );

			try
			{
				if( objTiTeLoParams.Read() )
				{
					mobjMaterialsTempFactor = mobjEntityManager.ReadMaterialsTempFactor();
					mobjMaterialsValue = mobjEntityManager.ReadMaterialsValue();
					mobjStCodeTapAdditive = mobjEntityManager.ReadStCodeTapAdditive();
					mobjARFactors = mobjEntityManager.ReadARFactors();
				}
			}
			catch( Exception e )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( e.Message+e.StackTrace,(byte)CConst.LogPriority.Error );
				bFlag = false;
			}
			return bFlag;
		}
		/// <summary>
		/// Extracts temp factor for materials from DataTable 
		/// for identifing DH from RH bIsRH=true
		/// </summary>
		/// <param name="MaterialId"></param>
		/// <param name="PUType"></param>
		/// <returns></returns>
		public float ExtractFactor(CConst.Materials nMaterialId,CConst.PUType nPUType,int bIsRH)
		{
			float fRetValue = 0;
			//bIsRH = true;

			try
			{
				foreach( DataRow dr in mobjMaterialsTempFactor.Rows )
				{
					if( ( CConst.Materials ) dr["Fmtf_MaterialId"] == nMaterialId )
						if( ( CConst.PUType ) dr["Fmtf_PUType"] == nPUType )
							if( Convert.ToInt32( dr["Fmtf_IsRH"] ) == bIsRH )
								fRetValue = (float) Convert.ToDouble( dr["Fmtf_TempFactor"] );
				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fRetValue;
		}

		public float ExtractFactor( CConst.Materials nMaterialId,CConst.PUType nPUType )
		{
			float fRetValue = 0;
			try
			{
				foreach( DataRow dr in mobjMaterialsTempFactor.Rows )
				{
					if( ( CConst.Materials ) dr["Fmtf_MaterialId"] == nMaterialId )
						if( ( CConst.PUType ) dr["Fmtf_PUType"] == nPUType )
							if( Convert.ToBoolean( dr["Fmtf_IsRH"] ) == false )
								fRetValue = (float) Convert.ToDouble( dr["Fmtf_TempFactor"] );
				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fRetValue;
		}
		public float ExtractFactor( CConst.MaterialsStd nMaterialId,CConst.PUType nPUType )
		{
			float fRetValue = 0;
			try
			{
				foreach( DataRow dr in mobjMaterialsTempFactor.Rows )
				{
					if( ( CConst.MaterialsStd )Convert.ToInt16(dr["Fmtf_MaterialId"]) == nMaterialId )
						if( ( CConst.PUType ) dr["Fmtf_PUType"] == nPUType )
							if( Convert.ToBoolean( dr["Fmtf_IsRH"] ) == false )
							{
								fRetValue = (float) Convert.ToDouble( dr["Fmtf_TempFactor"] );
								break;
							}
				}
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog( "Error in ExtractFactor(): "+ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fRetValue;
		}

		/// <summary>
		/// Extracts weight value for materials from DataTable
		/// for identifing DH from RH bIsRH=true
		/// </summary>
		/// <param name="nMaterialId"></param>
		/// <param name="nSteelCode"></param>
		/// <param name="nPUType"></param>
		/// <returns></returns>
		public float ExtractWeight(CConst.Materials nMaterialId,int nSteelCode,CConst.PUType nPUType,int bIsRH)
		{
			float fRetValue = 0;
		//	bIsRH = true;

			try
			{
				foreach( DataRow dr in mobjMaterialsValue.Rows )
				{
					if( ( CConst.Materials ) dr["Fmv_MaterialId"] == nMaterialId )
						if( ( CConst.PUType ) dr["Fmv_PUType"] == nPUType )
							if( Convert.ToInt16( dr["Fmv_SteelCode"] ) == nSteelCode )
								if( Convert.ToInt32( dr["Fmv_IsRH"] ) == bIsRH )
									fRetValue = (float) Convert.ToDouble( dr["Fmv_MaterialWeight"] );
				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fRetValue;

		}

		public float ExtractWeight(CConst.Materials nMaterialId,int nSteelCode,CConst.PUType nPUType)
		{
			float fRetValue = 0;
			try
			{
				foreach( DataRow dr in mobjMaterialsValue.Rows )
				{
					if( ( CConst.Materials ) dr["Fmv_MaterialId"] == nMaterialId )
						if( ( CConst.PUType ) dr["Fmv_PUType"] == nPUType )
							if( Convert.ToInt16( dr["Fmv_SteelCode"] ) == nSteelCode )
								if( Convert.ToBoolean( dr["Fmv_IsRH"] ) == false )
									fRetValue = (float) Convert.ToDouble( dr["Fmv_MaterialWeight"] );
				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fRetValue;

		}
		public float ExtractWeight(CConst.MaterialsStd nMaterialId,int nSteelCode,CConst.PUType nPUType)
		{
			float fRetValue = 0;
			try
			{
				foreach( DataRow dr in mobjStCodeTapAdditive.Rows )
				{
					if( ( CConst.MaterialsStd ) Convert.ToInt16(dr["Ftstad_MaterialCode"]) == nMaterialId )
						if( Convert.ToInt16( dr["Ftstad_SteelCode"] ) == nSteelCode )
						{
							fRetValue = (float) Convert.ToDouble( dr["Ftstad_WeightAdditive"] );
							break;
						}
				}
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog("Error in ExtractWeight(): "+ ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fRetValue;

		}

		/// <summary>
		/// Returns ARTime for specified PU
		/// for identifing DH from RH bIsRH=true
		/// </summary>
		/// <param name="nPUType"></param>
		/// <returns></returns>
		public int ExtractARTime(CConst.PUType nPUType,bool bIsRH)
		{
			int nARTime = 0;
			bIsRH = true;

			try
			{
				foreach( DataRow dr in mobjARFactors.Rows )
				{
					if(( (CConst.PUType) dr["Fta_PUTypeId"] == nPUType ) &&
						( Convert.ToBoolean( dr["Fta_IsRH"] ) == bIsRH ) )

						nARTime = Convert.ToInt32( dr["Ftmf_ARTime"] );

				}
			}
			catch( Exception ex )
			{
				mpCommLayer.WriteLog( "Error in ExtractARTime(): "+ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return nARTime;
		}

		public int ExtractARTime(CConst.PUType nPUType)
		{
			int nARTime = 0;
			try
			{
				foreach( DataRow dr in mobjARFactors.Rows )
				{
					if(( (CConst.PUType) dr["Fta_PUTypeId"] == nPUType ) &&
						( Convert.ToBoolean( dr["Fta_IsRH"] ) == false ) )

						nARTime = Convert.ToInt32( dr["Ftmf_ARTime"] );

				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return nARTime;
		}
		/// <summary>
		/// Returns ARFlow for specified PU
		/// for identifing DH from RH bIsRH=true
		/// </summary>
		/// <param name="nPUType"></param>
		/// <returns></returns>
		public float ExtractARFlow(CConst.PUType nPUType,bool bIsRH)
		{
			float fARFlow = 0;
			bIsRH = true;
			try
			{
				foreach( DataRow dr in mobjARFactors.Rows )
				{
					if(( (CConst.PUType) dr["Fta_PUTypeId"] == nPUType ) &&
						( Convert.ToBoolean( dr["Fta_IsRH"] ) == bIsRH ) )

						fARFlow = (float) Convert.ToDouble( dr["Ftmf_ARFlowRate"] );

				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fARFlow;
		}

		public float ExtractARFlow( CConst.PUType nPUType )
		{
			float fARFlow = 0;
			try
			{
				foreach( DataRow dr in mobjARFactors.Rows )
				{
					if(( (CConst.PUType) dr["Fta_PUTypeId"] == nPUType )&&
						( Convert.ToBoolean( dr["Fta_IsRH"] ) == false ) )

						fARFlow = (float) Convert.ToDouble( dr["Ftmf_ARFlowRate"] );

				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fARFlow;
		}
		/// <summary>
		/// Returns ARFactor for specified PU
		/// for identifing DH from RH bIsRH=true
		/// </summary>
		/// <param name="nPUType"></param>
		/// <returns></returns>
		public float ExtractARFactor(CConst.PUType nPUType,bool bIsRH)
		{
			float fARFactor = 0;
			bIsRH = true;

			try
			{
				foreach( DataRow dr in mobjARFactors.Rows )
				{
					if(( (CConst.PUType) dr["Fta_PUTypeId"] == nPUType ) &&
						( Convert.ToBoolean( dr["Fta_IsRH"] ) == bIsRH ) )

						fARFactor = (float) Convert.ToDouble( dr["Ftmf_ARFactor"] );

				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fARFactor;
		}

		public float ExtractARFactor(CConst.PUType nPUType)
		{
			float fARFactor = 0;

			try
			{
				foreach( DataRow dr in mobjARFactors.Rows )
				{
					if(( (CConst.PUType) dr["Fta_PUTypeId"] == nPUType ) &&
						( Convert.ToBoolean( dr["Fta_IsRH"] ) == false ) )

						fARFactor = (float) Convert.ToDouble( dr["Ftmf_ARFactor"] );

				}
			}
			catch( Exception ex )
			{
				if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL0 ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return fARFactor;
		}
		#endregion
	}
}
