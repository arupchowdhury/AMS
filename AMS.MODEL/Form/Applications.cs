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
	public class Applications : BaseClass
	{
		#region Properties 
		private Int64 _AppId;
		public Int64 AppId
		{
			get { return _AppId; }
			set { _AppId = value; }
		}
		private Int64 _FormId;
		public Int64 FormId
		{
			get { return _FormId; }
			set { _FormId = value; }
		}
		private Int64 _DeptId;
		public Int64 DeptId
		{
			get { return _DeptId; }
			set { _DeptId = value; }
		}
		[MaxLength(20)]
		private string _UserCode;
		public string UserCode
		{
			get { return _UserCode; }
			set { _UserCode = value; }
		}
		private Int64? _DeptWiseFormId;
		public Int64? DeptWiseFormId
		{
			get { return _DeptWiseFormId; }
			set { _DeptWiseFormId = value; }
		}
		private DateTime _AppDate;
		public DateTime AppDate
		{
			get { return _AppDate; }
			set { _AppDate = value; }
		}
		private Int32? _AppStatus;
		public Int32? AppStatus
		{
			get { return _AppStatus; }
			set { _AppStatus = value; }
		}
		[MaxLength(1000)]
		private string _UpdateUrl;
		public string UpdateUrl
		{
			get { return _UpdateUrl; }
			set { _UpdateUrl = value; }
		}
		[MaxLength(1000)]
		private string _ApprovalUrl;
		public string ApprovalUrl
		{
			get { return _ApprovalUrl; }
			set { _ApprovalUrl = value; }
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
			return "Form.Applications";
		}
		#endregion		
		#region Table Parameter list 
		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "AppId", _AppId }, { "FormId", _FormId }, { "DeptId", _DeptId }, { "UserCode", _UserCode }, { "DeptWiseFormId", _DeptWiseFormId }, { "AppDate", _AppDate }, { "AppStatus", _AppStatus }, { "UpdateUrl", _UpdateUrl }, { "ApprovalUrl", _ApprovalUrl }, { "CreatedBy", _CreatedBy }, { "CreatedDate", _CreatedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Form].[spSaveApplications]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "AppId", _AppId }, { "FormId", _FormId }, { "DeptId", _DeptId }, { "UserCode", _UserCode }, { "DeptWiseFormId", _DeptWiseFormId }, { "AppDate", _AppDate }, { "AppStatus", _AppStatus }, { "UpdateUrl", _UpdateUrl }, { "ApprovalUrl", _ApprovalUrl }, { "CreatedBy", _CreatedBy }, { "CreatedDate", _CreatedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Form].[spUpdateApplications]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "AppId", _AppId } } };
				this.SpName = "[Form].[spDeleteApplications]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new Applications
			{
				_AppId = reader.GetInt64("AppId"),
				_FormId = reader.GetInt64("FormId"),
				_DeptId = reader.GetInt64("DeptId"),
				_UserCode = reader.GetToString("UserCode"),
				_DeptWiseFormId = reader.GetInt64("DeptWiseFormId"),
				_AppDate = reader.GetDateTime("AppDate"),
				_AppStatus = reader.GetInt32("AppStatus"),
				_UpdateUrl = reader.GetToString("UpdateUrl"),
				_ApprovalUrl = reader.GetToString("ApprovalUrl"),
				_CreatedBy = reader.GetInt64("CreatedBy"),
				_CreatedDate = reader.GetDateTime("CreatedDate"),
				_UpdatedBy = reader.GetInt64("UpdatedBy"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
			};
		}
		#endregion 	
	}
}
