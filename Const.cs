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
		public enum ISRH :int
		{
			DH=0,
			RH,
			DS
		}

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
			EAF2=2,
			EAF3=3,
			EAF4=4,
			EAF5=5,
			EAF6=6,
			EAF7=7,
			EAF8=8,
			AR1=9,
			AR2=10,
			AR3=11,
			AR4=12,
			AR5=13,
			AR6=14,
			AR7=15,
			AR8=16,
			LF1=17,
			LF2=18,
			LF3=19,
			LF4=20,
			LF5=21,
			LF6=22,
			//p.s
			LF7=30,
			LF8=31,
			SMU1=23,
			SMU2=24,
			//p.s
			SMU3=32,
			CCM1=25,
			CCM2=26,
			CCM3=27,
			CCM4=28,
		//p.s 1395/05/26
			CCM5=29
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
		public enum MaterialsStd:short
		{
			CAOAl2O3 = 76,//1,
			FeSi = 53,
			FeMnHigh = 49,
			FeMnMedium = 66,
			FeMnLow = 50,
			Graphite = 84,
			GraphitePowder = 84,// similar to "Graphite"
			GraphiteRod = 82,
			AlRod = 69,
			LadleLime = 98,
			FeVa = 55,
			FeCr = 54,
			FeNb = 56,
			AlDrop =68,
			FeTi = 64 ,
			AlIngot = 73,
			FeMo = 62,
			FeP = 63,
			FeTI = 64,
			Cu = 61,
			Ni = 71,
			AlSpheral = 59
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
		//p.s 1395/05/27
		public const int _MaxCCMs = 5;
		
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
			RH,
			DS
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
