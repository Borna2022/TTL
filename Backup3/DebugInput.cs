using System;

namespace PCSTTL.BusinessLayer
{
	/// <summary>
	/// This function set information to debug model function.
	/// These data will be given by recieved telegram and send to logger for saving by telegram
	/// </summary>
	public class CDebugInput
	{
		#region Fields
		public static CDebugInput objDebugInput; 
		public CConst.EGroupPattern eGroupPattern;
		#endregion

		#region Properties
		#endregion

		#region Constructor
		static CDebugInput()
		{
			objDebugInput = new CDebugInput();
		}
		public CDebugInput()
		{
		}
		#endregion
	}
}
