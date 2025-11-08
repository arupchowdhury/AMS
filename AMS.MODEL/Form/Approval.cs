using BGW.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AMS.MODEL.Form
{
	public class Approval : BaseClass
	{
		#region Properties 
		private Int64 _Id;
		public Int64 Id
		{
			get { return _Id; }
			set { _Id = value; }
		}
		private Int64 _AppIdRef;
		public Int64 AppIdRef
		{
			get { return _AppIdRef; }
			set { _AppIdRef = value; }
		}
		private Int64? _SettingsId;
		public Int64? SettingsId
		{
			get { return _SettingsId; }
			set { _SettingsId = value; }
		}
		private Int64 _DFId;
		public Int64 DFId
		{
			get { return _DFId; }
			set { _DFId = value; }
		}
		private Int64 _AStageId;
		public Int64 AStageId
		{
			get { return _AStageId; }
			set { _AStageId = value; }
		}
		[MaxLength(20)]
		private string _CardCode;
		public string CardCode
		{
			get { return _CardCode; }
			set { _CardCode = value; }
		}
		private Int32? _Sequence;
		public Int32? Sequence
		{
			get { return _Sequence; }
			set { _Sequence = value; }
		}
		private bool _AppStatus;
		public bool AppStatus
		{
			get { return _AppStatus; }
			set { _AppStatus = value; }
		}
		private Int64? _CreatedBy;
		public Int64? CreatedBy
		{
			get { return _CreatedBy; }
			set { _CreatedBy = value; }
		}
		private DateTime? _CreatedDate;
		public DateTime? CreatedDate
		{
			get { return _CreatedDate; }
			set { _CreatedDate = value; }
		}
		private Int64? _UpdatedBy;
		public Int64? UpdatedBy
		{
			get { return _UpdatedBy; }
			set { _UpdatedBy = value; }
		}
		private DateTime? _UpdatedDate;
		public DateTime? UpdatedDate
		{
			get { return _UpdatedDate; }
			set { _UpdatedDate = value; }
		}

		#endregion
		#region Table Information 
		public override string TableName()
		{
			return "Form.Approval";
		}
		#endregion		
		#region Table Parameter list 
		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "Id", _Id }, { "AppIdRef", _AppIdRef }, { "SettingsId", _SettingsId }, { "DFId", _DFId }, { "AStageId", _AStageId }, { "CardCode", _CardCode }, { "Sequence", _Sequence }, { "AppStatus", _AppStatus }, { "CreatedBy", _CreatedBy }, { "CreatedDate", _CreatedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Form].[spSaveApproval]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "Id", _Id }, { "AppIdRef", _AppIdRef }, { "SettingsId", _SettingsId }, { "DFId", _DFId }, { "AStageId", _AStageId }, { "CardCode", _CardCode }, { "Sequence", _Sequence }, { "AppStatus", _AppStatus }, { "CreatedBy", _CreatedBy }, { "CreatedDate", _CreatedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Form].[spUpdateApproval]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "Id", _Id } } };
				this.SpName = "[Form].[spDeleteApproval]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new Approval
			{
				_Id = reader.GetInt64("Id"),
				_AppIdRef = reader.GetInt64("AppIdRef"),
				_SettingsId = reader.GetInt64("SettingsId"),
				_DFId = reader.GetInt64("DFId"),
				_AStageId = reader.GetInt64("AStageId"),
				_CardCode = reader.GetToString("CardCode"),
				_Sequence = reader.GetInt32("Sequence"),
				_AppStatus = reader.GetBoolean("AppStatus"),
				_CreatedBy = reader.GetInt64("CreatedBy"),
				_CreatedDate = reader.GetDateTime("CreatedDate"),
				_UpdatedBy = reader.GetInt64("UpdatedBy"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
			};
		}
		#endregion 	
	}
}
