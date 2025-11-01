using System;

namespace PCSTTL
{
	/// <summary>
	/// Summary description for HtTmpParams.
	/// </summary>
	public class CHtTmpParams
	{
		#region Fields

		private DateTime	mtmDateTime;
		private long		mlMetLine;
		private long		mlDPLine;
		private int			mnSteelGrade;
		private short		mnLadleNo;
		private int			mnLfExit_Temp;
		private int			mnCCMArrive_Temp;
		private int			mnLiq_Temp;
		private short		mnSuperHeat;
		private short		mnCCMNo;
		private short		mnCastingDuration;
		private short		mnTmpAdj_CastingDur;
		private short		mnTundishSeq;
		private	short		mnTmpAdj_FirstOrFly;
		private short		mnTmpAdj_MiddleSeq;
		private short		mnTmpAdj_Tndsh_to_Ldl;
		private int			mnLadleEmptyDur;
		private int			mnLadlePrHtDur;
		private short		mnTmpAdj_LdlEmp_PrHt_LfExt;
		private int			mnLadleSkull;
		private short		mnTmpAdj_LdlSkl_LfExt;
		private short		mnLdleThrmlSts;
		private	int			mnLf_to_CCM_Dur;
		private short		mnTmpAdj_ArStr_OnTurret;

		#endregion Fields

		#region Properties

		public long			lMetLine
		{
			set{mlMetLine=value;}
			get{return mlMetLine;}
		}
		public long			lDPLine
		{
			set{mlDPLine=value;}
			get{return mlDPLine;}
		}
		/// <summary>
		///Now DateTime 
		/// </summary>
		public DateTime		tmDateTime
		{
			set{mtmDateTime=value;}
			get{return mtmDateTime;}
		}
		public int		nSteelGrade
		{
			set{mnSteelGrade=value;}
			get{return mnSteelGrade;}
		}		
		public short		nLadleNo
		{
			set{mnLadleNo=value;}
			get{return mnLadleNo;}
		}
		public int			nLfExit_Temp
		{
			set{mnLfExit_Temp=value;}
			get{return mnLfExit_Temp;}
		}
		public int			nCCMArrive_Temp
		{
			set{mnCCMArrive_Temp=value;}
			get{return mnCCMArrive_Temp;}
		}
		/// <summary>
		/// liquidise Temperature
		/// </summary>
		public int			nLiq_Temp
		{
			set{mnLiq_Temp=value;}
			get{return mnLiq_Temp;}
		}
		public short		nSuperHeat
		{
			set{mnSuperHeat=value;}
			get{return mnSuperHeat;}
		}
		public short		nCCMNo
		{
			set{mnCCMNo=value;}
			get{return mnCCMNo;}
		}
		public short		nCastingDuration
		{
			set{mnCastingDuration=value;}
			get{return mnCastingDuration;}
		}
		public short		nTmpAdj_CastingDur
		{
			set{mnTmpAdj_CastingDur=value;}
			get{return mnTmpAdj_CastingDur;}
		}
		public short		nTundishSeq
		{
			set{mnTundishSeq=value;}
			get{return mnTundishSeq;}
		}
		public	short		nTmpAdj_FirstOrFly
		{
			set{mnTmpAdj_FirstOrFly=value;}
			get{return mnTmpAdj_FirstOrFly;}
		}
		public short		nTmpAdj_MiddleSeq
		{
			set{mnTmpAdj_MiddleSeq=value;}
			get{return mnTmpAdj_MiddleSeq;}
		}
		public short		nTmpAdj_Tndsh_to_Ldl
		{
			set{mnTmpAdj_Tndsh_to_Ldl=value;}
			get{return mnTmpAdj_Tndsh_to_Ldl;}
		}
		public int			nLadleEmptyDur
		{
			set{mnLadleEmptyDur=value;}
			get{return mnLadleEmptyDur;}
		}
		public int			nLadlePrHtDur
		{
			set{mnLadlePrHtDur=value;}
			get{return mnLadlePrHtDur;}
		}
		public short		nTmpAdj_LdlEmp_PrHt_LfExt
		{
			set{mnTmpAdj_LdlEmp_PrHt_LfExt=value;}
			get{return mnTmpAdj_LdlEmp_PrHt_LfExt;}
		}
		public int			nLadleSkull
		{
			set{mnLadleSkull=value;}
			get{return mnLadleSkull;}
		}
		public short			nTmpAdj_LdlSkl_LfExt
		{
			set{mnTmpAdj_LdlSkl_LfExt=value;}
			get{return mnTmpAdj_LdlSkl_LfExt;}
		}
		public short	nLdleThrmlSts
		{
			set{mnLdleThrmlSts=value;}
			get{return mnLdleThrmlSts;}
		}
		public	int			nLf_to_CCM_Dur
		{
			set{mnLf_to_CCM_Dur=value;}
			get{return mnLf_to_CCM_Dur;}
		}
		public short		nTmpAdj_ArStr_OnTurret
		{
			set{mnTmpAdj_ArStr_OnTurret=value;}
			get{return mnTmpAdj_ArStr_OnTurret;}
		}

		#endregion Properties

		public CHtTmpParams()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
