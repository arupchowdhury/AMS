using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AMS.MODEL.Settings
{
	public class DeptWiseForm : BaseClass
	{
		#region Properties 
		private Int64? _Id;
		public Int64? Id
		{
			get { return _Id; }
			set { _Id = value; }
		}
		private Int64? _DeptId;
		public Int64? DeptId
		{
			get { return _DeptId; }
			set { _DeptId = value; }
		}
		private Int64 _FormId;
		public Int64 FormId
		{
			get { return _FormId; }
			set { _FormId = value; }
		}
		private bool _IsTrue;
		public bool IsTrue
		{
			get { return _IsTrue; }
			set { _IsTrue = value; }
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
			return "Settings.DeptWiseForm";
		}
		#endregion

		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new DeptWiseForm
			{
				_Id = reader.GetInt64("Id"),
				_DeptId = reader.GetInt64("DeptId"),
				_FormId = reader.GetInt64("FormId"),
				_IsTrue = reader.GetBoolean("IsTrue"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_UpdatedBy = reader.GetInt64("UpdatedBy"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
			};
		}
		#endregion
	}
}
