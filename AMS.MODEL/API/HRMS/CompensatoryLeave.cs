using BGW.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AMS.MODEL.API.HRMS
{
	public class CompensatoryLeave : BaseClass
	{
		#region Properties 
		private Int64 _SI;
		public Int64 SI
		{
			get { return _SI; }
			set { _SI = value; }
		}
		[MaxLength(10)]
		private string _CardCode;
		public string CardCode
		{
			get { return _CardCode; }
			set { _CardCode = value; }
		}
		[MaxLength(50)]
		private string _CardName;
		public string CardName
		{
			get { return _CardName; }
			set { _CardName = value; }
		}
		[MaxLength(50)]
		private string _Designation;
		public string Designation
		{
			get { return _Designation; }
			set { _Designation = value; }
		}
		[MaxLength(50)]
		private string _Division;
		public string Division
		{
			get { return _Division; }
			set { _Division = value; }
		}
		private DateTime _AttendDate;
		[Browsable(true)]
		//[DisplayName("Active Date")]
		[DataType(DataType.Date)]
		[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = StaticInfo._DateformatebdPropDB)]
		public DateTime AttendDate
		{
			get { return _AttendDate; }
			set { _AttendDate = value; }
		}
		[MaxLength(20)]
		private string _DayNme;
		public string DayNme
		{
			get { return _DayNme; }
			set { _DayNme = value; }
		}
		private string _YearName;
		public string YearName
		{
			get { return _YearName; }
			set { _YearName = value; }
		}
		[MaxLength(1)]
		private string _ShiftName;
		public string ShiftName
		{
			get { return _ShiftName; }
			set { _ShiftName = value; }
		}
		[MaxLength(50)]
		private string _TimeInAct;
		public string TimeInAct
		{
			get { return _TimeInAct; }
			set { _TimeInAct = value; }
		}
		[MaxLength(50)]
		private string _TimeOtAct;
		public string TimeOtAct
		{
			get { return _TimeOtAct; }
			set { _TimeOtAct = value; }
		}
		[MaxLength(4)]
		private string _AttendStatus;
		public string AttendStatus
		{
			get { return _AttendStatus; }
			set { _AttendStatus = value; }
		}
		private Decimal? _OT;
		public Decimal? OT
		{
			get { return _OT; }
			set { _OT = value; }
		}
		private Decimal? _OTWeekEnd;
		public Decimal? OTWeekEnd
		{
			get { return _OTWeekEnd; }
			set { _OTWeekEnd = value; }
		}
		private Decimal? _AttendOTExtra;
		public Decimal? AttendOTExtra
		{
			get { return _AttendOTExtra; }
			set { _AttendOTExtra = value; }
		}
		private Decimal? _LateAct;
		public Decimal? LateAct
		{
			get { return _LateAct; }
			set { _LateAct = value; }
		}
		private Decimal? _EarlyOutAct;
		public Decimal? EarlyOutAct
		{
			get { return _EarlyOutAct; }
			set { _EarlyOutAct = value; }
		}
		private Decimal? _AttendLeaveUsed;
		public Decimal? AttendLeaveUsed
		{
			get { return _AttendLeaveUsed; }
			set { _AttendLeaveUsed = value; }
		}
		[MaxLength(100)]
		private string _AttendComment;
		public string AttendComment
		{
			get { return _AttendComment; }
			set { _AttendComment = value; }
		}
		[MaxLength(50)]
		private string _DefaultIn;
		public string DefaultIn
		{
			get { return _DefaultIn; }
			set { _DefaultIn = value; }
		}
		[MaxLength(50)]
		private string _DefaultOut;
		public string DefaultOut
		{
			get { return _DefaultOut; }
			set { _DefaultOut = value; }
		}
		[MaxLength(50)]
		private string _InRound;
		public string InRound
		{
			get { return _InRound; }
			set { _InRound = value; }
		}
		[MaxLength(50)]
		private string _OutRound;
		public string OutRound
		{
			get { return _OutRound; }
			set { _OutRound = value; }
		}
		private Decimal? _LateRound;
		public Decimal? LateRound
		{
			get { return _LateRound; }
			set { _LateRound = value; }
		}
		private Decimal? _EarlyRound;
		public Decimal? EarlyRound
		{
			get { return _EarlyRound; }
			set { _EarlyRound = value; }
		}
		private bool _ApplicatonStatus;
		public bool ApplicatonStatus
		{
			get { return _ApplicatonStatus; }
			set { _ApplicatonStatus = value; }
		}
		private Int64? _AddedBy;
		public Int64? AddedBy
		{
			get { return _AddedBy; }
			set { _AddedBy = value; }
		}
		private DateTime? _AddedDate;
		public DateTime? AddedDate
		{
			get { return _AddedDate; }
			set { _AddedDate = value; }
		}
		private Int64? _UpdatedBY;
		public Int64? UpdatedBY
		{
			get { return _UpdatedBY; }
			set { _UpdatedBY = value; }
		}
		private DateTime? _UpdatedDate;
		public DateTime? UpdatedDate
		{
			get { return _UpdatedDate; }
			set { _UpdatedDate = value; }
		}
		private bool _Publish;
		public bool Publish
		{
			get { return _Publish; }
			set { _Publish = value; }
		}
		private Int32? _Squ;
		public Int32? Squ
		{
			get { return _Squ; }
			set { _Squ = value; }
		}

		#endregion
		#region Table Information 
		public override string TableName()
		{
			return "HRMS.CompensatoryLeave";
		}
		#endregion
		#region Table Parameter list Old 
		public override object[] SetParameter()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { _SI, _CardCode, _CardName, _Designation, _Division, _AttendDate, _DayNme, _YearName, _ShiftName, _TimeInAct, _TimeOtAct, _AttendStatus, _OT, _OTWeekEnd, _AttendOTExtra, _LateAct, _EarlyOutAct, _AttendLeaveUsed, _AttendComment, _DefaultIn, _DefaultOut, _InRound, _OutRound, _LateRound, _EarlyRound, _ApplicatonStatus, _AddedBy, _AddedDate, _UpdatedBY, _UpdatedDate, _Publish, _Squ };
				this.SpName = "[HRMS].[spSaveCompensatoryLeave]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { _SI, _CardCode, _CardName, _Designation, _Division, _AttendDate, _DayNme, _YearName, _ShiftName, _TimeInAct, _TimeOtAct, _AttendStatus, _OT, _OTWeekEnd, _AttendOTExtra, _LateAct, _EarlyOutAct, _AttendLeaveUsed, _AttendComment, _DefaultIn, _DefaultOut, _InRound, _OutRound, _LateRound, _EarlyRound, _ApplicatonStatus, _AddedBy, _AddedDate, _UpdatedBY, _UpdatedDate, _Publish, _Squ };
				this.SpName = "[HRMS].[spUpdateCompensatoryLeave]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { _SI };
				this.SpName = "[HRMS].[spDeleteCompensatoryLeave]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter list 
		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "SI", _SI }, { "CardCode", _CardCode }, { "CardName", _CardName }, { "Designation", _Designation }, { "Division", _Division }, { "AttendDate", _AttendDate }, { "DayNme", _DayNme }, { "YearName", _YearName }, { "ShiftName", _ShiftName }, { "TimeInAct", _TimeInAct }, { "TimeOtAct", _TimeOtAct }, { "AttendStatus", _AttendStatus }, { "OT", _OT }, { "OTWeekEnd", _OTWeekEnd }, { "AttendOTExtra", _AttendOTExtra }, { "LateAct", _LateAct }, { "EarlyOutAct", _EarlyOutAct }, { "AttendLeaveUsed", _AttendLeaveUsed }, { "AttendComment", _AttendComment }, { "DefaultIn", _DefaultIn }, { "DefaultOut", _DefaultOut }, { "InRound", _InRound }, { "OutRound", _OutRound }, { "LateRound", _LateRound }, { "EarlyRound", _EarlyRound }, { "ApplicatonStatus", _ApplicatonStatus }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate }, { "UpdatedBY", _UpdatedBY }, { "UpdatedDate", _UpdatedDate }, { "Publish", _Publish }, { "Squ", _Squ } } };
				this.SpName = "[HRMS].[spSaveCompensatoryLeave]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "SI", _SI }, { "CardCode", _CardCode }, { "CardName", _CardName }, { "Designation", _Designation }, { "Division", _Division }, { "AttendDate", _AttendDate }, { "DayNme", _DayNme }, { "YearName", _YearName }, { "ShiftName", _ShiftName }, { "TimeInAct", _TimeInAct }, { "TimeOtAct", _TimeOtAct }, { "AttendStatus", _AttendStatus }, { "OT", _OT }, { "OTWeekEnd", _OTWeekEnd }, { "AttendOTExtra", _AttendOTExtra }, { "LateAct", _LateAct }, { "EarlyOutAct", _EarlyOutAct }, { "AttendLeaveUsed", _AttendLeaveUsed }, { "AttendComment", _AttendComment }, { "DefaultIn", _DefaultIn }, { "DefaultOut", _DefaultOut }, { "InRound", _InRound }, { "OutRound", _OutRound }, { "LateRound", _LateRound }, { "EarlyRound", _EarlyRound }, { "ApplicatonStatus", _ApplicatonStatus }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate }, { "UpdatedBY", _UpdatedBY }, { "UpdatedDate", _UpdatedDate }, { "Publish", _Publish }, { "Squ", _Squ } } };
				this.SpName = "[HRMS].[spUpdateCompensatoryLeave]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "SI", _SI } } };
				this.SpName = "[HRMS].[spDeleteCompensatoryLeave]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new CompensatoryLeave
			{
				_SI = reader.GetInt64("SI"),
				_CardCode = reader.GetToString("CardCode"),
				_CardName = reader.GetToString("CardName"),
				_Designation = reader.GetToString("Designation"),
				_Division = reader.GetToString("Division"),
				_AttendDate = reader.GetDateTime("AttendDate"),
				_DayNme = reader.GetToString("DayNme"),
				_YearName = reader.GetToString("YearName"),
				_ShiftName = reader.GetToString("ShiftName"),
				_TimeInAct = reader.GetToString("TimeInAct"),
				_TimeOtAct = reader.GetToString("TimeOtAct"),
				_AttendStatus = reader.GetToString("AttendStatus"),
				_OT = reader.GetDecimal("OT"),
				_OTWeekEnd = reader.GetDecimal("OTWeekEnd"),
				_AttendOTExtra = reader.GetDecimal("AttendOTExtra"),
				_LateAct = reader.GetDecimal("LateAct"),
				_EarlyOutAct = reader.GetDecimal("EarlyOutAct"),
				_AttendLeaveUsed = reader.GetDecimal("AttendLeaveUsed"),
				_AttendComment = reader.GetToString("AttendComment"),
				_DefaultIn = reader.GetToString("DefaultIn"),
				_DefaultOut = reader.GetToString("DefaultOut"),
				_InRound = reader.GetToString("InRound"),
				_OutRound = reader.GetToString("OutRound"),
				_LateRound = reader.GetDecimal("LateRound"),
				_EarlyRound = reader.GetDecimal("EarlyRound"),
				_ApplicatonStatus = reader.GetBoolean("ApplicatonStatus"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_UpdatedBY = reader.GetInt64("UpdatedBY"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
				_Publish = reader.GetBoolean("Publish"),
				_Squ = reader.GetInt32("Squ"),
			};
		}
		public object MapParameter_API(IDataReader reader)
		{
			return new CompensatoryLeave
			{
				//_SI = reader.GetInt64("SI"),
				_CardCode = reader.GetToString("EMP_CARD_NO"),
				_CardName = reader.GetToString("EMP_NAME"),
				_Designation = reader.GetToString("DESIGNATION_NAME"),
				_Division = reader.GetToString("DIVISION_NAME"),
				_AttendDate = reader.GetDateTime("ATTEN_DATEIN"),
				_DayNme = reader.GetToString("DayName"),
				_YearName = reader.GetToString("Year"),
				_ShiftName = reader.GetToString("SHIFT_NAME"),
				_TimeInAct = reader.GetToString("ATTEN_TIMEIN"),
				_TimeOtAct = reader.GetToString("ATTEN_TIMEOUT"),
				_AttendStatus = reader.GetToString("ATTEN_STATUS"),
				_OT = reader.GetDecimal("ATTEN_OT_TOTAL"),
				_OTWeekEnd = reader.GetDecimal("ATTEN_OT_WEEKEND"),
				_AttendOTExtra = reader.GetDecimal("ATTEN_OT_EXTRA"),
				_LateAct = reader.GetDecimal("ATTEN_LATE"),
				_EarlyOutAct = reader.GetDecimal("ATTEN_EARLY_OUT"),
				_AttendLeaveUsed = reader.GetDecimal("ATTEN_CPL_LEAVE_USED"),
				_AttendComment = reader.GetToString("Atten_Comments"),
				//_DefaultIn = reader.GetToString("DefaultIn"),
				//_DefaultOut = reader.GetToString("DefaultOut"),
				//_InRound = reader.GetToString("InRound"),
				//_OutRound = reader.GetToString("OutRound"),
				//_LateRound = reader.GetDecimal("LateRound"),
				//_EarlyRound = reader.GetDecimal("EarlyRound"),
				//_ApplicatonStatus = reader.GetBoolean("ApplicatonStatus"),
				//_AddedBy = reader.GetInt64("AddedBy"),
				//_AddedDate = reader.GetDateTime("AddedDate"),
				//_UpdatedBY = reader.GetInt64("UpdatedBY"),
				//_UpdatedDate = reader.GetDateTime("UpdatedDate"),
				//_Publish = reader.GetBoolean("Publish"),
				_Squ = reader.GetInt32("Seq"),
			};
		}
		#endregion
	}
}
