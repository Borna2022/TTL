using System;

namespace PCSTTL.DataLayer
{
	/// <summary>
	/// This class contains the heat data on a PU
	/// </summary>
	public class CHeatPU
	{
		#region Fields
		static private string mstrVersion = "1.0";
		private CCommLayer mpCommLayer;
		public DateTime tmStartTime;
		public DateTime tmEndTime;
		private int mnDuration;
		private int mnPuNo;
		public int nEstimated_BegTemp;
		public int nTarget_BegTemp;
		public int nEstimated_EndTemp;
		public int nTarget_EndTemp;
		public int nRunSeq;
		public int mnBegActualTemp;
		public int mnEndActualTemp;
		//		public DateTime tmNxSeqBegTime;//begin time of next seq in LF
//		public bool bPreSeqEndTimeIsNull;
//		public bool bNxSeqBegTimeIsNull;
		public int nMax_Min_Alarm;
		private CConst.PUID mnPrePuNo;// Number of Previous PU
		public DateTime tmTrStart;
		public CConst.EAlarmType nAlarmType;
		#endregion

		#region Propeties
		
		public int nDuration
		{
			get
			{
				TimeSpan TS = tmEndTime.Subtract( tmStartTime );
				return (int) TS.TotalMinutes;
			}
			set
			{
				mnDuration = value;
			}
		}
		public int nPuNo
		{
			get
			{
				return mnPuNo;
			}
			set
			{
				mnPuNo = Math.Abs( value );
			}
		}
		public CConst.PUID nPrePuNo
		{
			get
			{
				return mnPrePuNo;
			}
			set
			{
				mnPrePuNo = ( CConst.PUID )Math.Abs( (byte)value );
			}
		}

		public int nBegActualTemp
		{
			get
			{
				return mnBegActualTemp;
			}
			set
			{
				mnBegActualTemp = value ;
			}
		}
		public int nEndActualTemp
		{
			get
			{
				return mnEndActualTemp;
			}
			set
			{
				mnEndActualTemp = value ;
			}
		}
		#endregion

		#region Constructor
		public CHeatPU(CCommLayer pobjCommLayer)
		{
			mstrVersion = "CHeatPU Class Rev 1.0";
			mpCommLayer = pobjCommLayer;
			if( ( BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL3 ) != 0 )
				pobjCommLayer.WriteLog( "---->(PCSTTL)(CHeaPU) ver " + mstrVersion );
		}
		#endregion

		#region Methods
		/// <summary>
		/// Returns PU Type according to PU number
		/// </summary>
		/// <param name="PUno">PU Number</param>
		/// <returns></returns>
		public CConst.PUType GetPrePUType()
		{
			if( ( PCSTTL.BusinessLayer.CDebugInput.objDebugInput.eGroupPattern & CConst.EGroupPattern.TTLL4 ) != 0 )
				mpCommLayer.WriteLog( "---->(PCSTTL)(CHeatPU) GetPrePUType Function Called" );

			CConst.PUType PUType = 0;
			try
			{
				switch( mnPrePuNo )
				{
					case CConst.PUID.EAF1:
					case CConst.PUID.EAF2:
					case CConst.PUID.EAF3:
					case CConst.PUID.EAF4:
					case CConst.PUID.EAF5:
					case CConst.PUID.EAF6:
					case CConst.PUID.EAF7:
					case CConst.PUID.EAF8:
						PUType = CConst.PUType.EAF;
						break;
					case CConst.PUID.AR1:
					case CConst.PUID.AR2:
					case CConst.PUID.AR3:
					case CConst.PUID.AR4:
					case CConst.PUID.AR5:
					case CConst.PUID.AR6:
					case CConst.PUID.AR7:
					case CConst.PUID.AR8:
						PUType = CConst.PUType.ARSTRRING;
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
						PUType = CConst.PUType.LF;
						break;
					case CConst.PUID.SMU1:
					case CConst.PUID.SMU2:
					case CConst.PUID.SMU3:
						PUType = CConst.PUType.SMU;
						break;
					case CConst.PUID.CCM1:
					case CConst.PUID.CCM2:
					case CConst.PUID.CCM3:
					case CConst.PUID.CCM4:
						//p.s 1395/05/27
					case CConst.PUID.CCM5:
						PUType = CConst.PUType.CCM;
						break;
				}
			}
			catch( Exception ex )
			{
				if( ( CConst.EGroupPattern.TTLL4 & BusinessLayer.CDebugInput.objDebugInput.eGroupPattern ) != 0 )
					mpCommLayer.WriteLog( ex.Message+ex.StackTrace,(byte)CConst.LogPriority.Error );
			}
			return PUType;
		}
		#endregion
	}
}
