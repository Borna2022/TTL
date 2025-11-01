using System;
using DebugLevel;
using System.Data;

namespace PCSTTL
{
	/// <summary>
	/// This class contains constants
	/// </summary>
	public class CConst
	{
		#region Fields
		public static string ConnectionString;

		#endregion Fields

		#region Enum Declaration

		#region GroupPattern
		[Flags]public enum EGroupPattern:ulong
		{
			/// <summary>
			/// Debugging Levels
			/// </summary>
			[DebugLevel("Urgent Error")]
			TTLL0 = 0x01,//Urgent Error 
			[DebugLevel("Main Structure")]
			TTLL1 = 0x02,//Main Structure
			[DebugLevel("Database Error")]
			TTLL2 = 0x04,//DataBase Error
			[DebugLevel("Class Constructor")]
			TTLL3 = 0x08,//Class constructor
			[DebugLevel("Functions Detail")]
			TTLL4 = 0x10,//Functions Detail
			[DebugLevel("ComLayer Level")]
			CommLayerL1 = 0x20//ComLayer Level
		}
		#endregion

		#region PUType
		public enum PUType:byte
		{
			EAF = 1,
			ARSTRRING,
			LF,
			SMU,
			CCM
		}
		#endregion

		#region PUID
		public enum PUID:byte
		{
			EAF1 = 1,
			EAF2,
			EAF3,
			EAF4,
			EAF5,
			EAF6,
			EAF7,
			EAF8,
			AR1,
			AR2,
			AR3,
			AR4,
			AR5,
			AR6,
			AR7,
			AR8,
			LF1,
			LF2,
			LF3,
			LF4,
			LF5,
			LF6,
			SMU1,
			SMU2,
			CCM1,
			CCM2,
			CCM3,
			CCM4
		}
		#endregion

		#region AlarmType
		public enum EAlarmType:byte
		{
			Cold,
			Hot
		}
		#endregion

		#region LogPriority
		public enum LogPriority:byte
		{
			Warning = 1,
			Error
		}
		#endregion

		#region ElementIds
		public enum ElementIds
		{
			C = 1,
			Si,
			Mn,
			P,
			S,
			Cu,
			Ni,
			Cr,
			Al = 12
		};
		#endregion

		#region Additive and Ferro
		public enum Materials:byte
		{
			CAOAl2O3 = 1,
			FeSi,
			FeMnHigh,
			FeMnMedium,
			Graphite,
			GraphitePowder,
			GraphiteRod,
			AlRod,
			Lime,
			FeVa,
			FeCr,
			FeNb,
			AlDrop,
			FeTi,
			AlIngot,
			FeMo
		}
		#endregion

		#region Ladle Refractory
		public enum LadleRefractory:byte
		{
			Alomina = 1,
			Dolomit,
			Magnesite,
			Speanel
		}
		#endregion

		#region Constant Values Declaration
		
		public const int _MAXSTEELGROUP = 5;
		public const int _CDI = 3;
		public const int _CDD = -5;
		public const int _SH = 25;
		public const int _TLT = 25;
		public const int _MaxCCMs = 4;
		
		#endregion

		#region HeatStages
		public enum HeatStages:byte
		{
			hnScheduled,
			hScheduled,
			hChargeCalculated,
			hInChargeMelt,
			hInRefining,
			hInTapping,
			hInTRtoAR,
			hInAR,
			hInTRtoLF,
			hInLF,
			hInTRtoSMU,
			hInSMU,
			hInTRtoCCM,
			hInCasting,
			hCasted
		}
		#endregion

		#region Model Function ID
		public enum ModelId:byte
		{
			ModelId = 14
		}
		#endregion

		#region SMU Type
		public enum SMUType
		{
			DH=1,
			RH
		}
		#endregion

		#region Alarm Position
		public enum AlarmPosition
		{
			PUEnd=0,
			PUBeg=1
		}
		#endregion

		#region PointforCalcTemp
		public  enum PointforCalcTemp
		{
			Taping = 1,
			LFExit = 2
		}
		#endregion PointforCalcTemp

		#region Argon Strring on Turret
		public enum ArStrOnTurrt:short
		{
			Extra_Cold_Ladle = 1,
			Ultra_Cold_Ladle = 2,
			Fly_Frist_Heat	 = 3,
			_30_LfExittoGateOpen_45	=4
		}
		#endregion Argon Strring on Turret

		#region Ladle Thermal Status
		public enum Ladle_Thermal_Sts
		{
			Hot		   = 1,
			Warm	   = 2,
			Cold	   = 3,
			Extra_Cold = 4,
			Ultra_Cold = 5,
		}
		#endregion Ladle Thermal Status

		#region Constructor
		static CConst()
		{
			try
			{
				DataSet dstPCS_Parameters = new DataSet();
				dstPCS_Parameters.ReadXml(@"D:\IRISAPCS\PCS_Parameters.xml");
				ConnectionString = dstPCS_Parameters.Tables["Characters"].Rows[0]["ConnectionString"].ToString();
			}
			catch(Exception ex)
			{
				string str=ex.Message;
			}
		}

		#endregion Constructor

		#endregion

	}
}
