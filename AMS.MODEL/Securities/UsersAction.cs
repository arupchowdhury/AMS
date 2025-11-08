using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.Securities
{
	using BGW.DAL;
	using System;
	using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Data;
    using System.Linq;
	using System.Text;
	using System.Threading.Tasks;
	namespace AMS.MODEL.Securities
	{
		public class UsersAction : BaseClass
		{
			#region Properties 
			private Int64? _Id;
			public Int64? Id
			{
				get { return _Id; }
				set { _Id = value; }
			}
			[MaxLength(30)]
			private string _UserCode;
			public string UserCode
			{
				get { return _UserCode; }
				set { _UserCode = value; }
			}
			private Int64 _FormId;
			public Int64 FormId
			{
				get { return _FormId; }
				set { _FormId = value; }
			}
			private Int64 _ActionId;
			public Int64 ActionId
			{
				get { return _ActionId; }
				set { _ActionId = value; }
			}
			private bool _Authorize;
			public bool Authorize
			{
				get { return _Authorize; }
				set { _Authorize = value; }
			}
			private Int64 _DeptId;
			public Int64 DeptId
			{
				get { return _DeptId; }
				set { _DeptId = value; }
			}
			private Int64 _DepfWiseFormId;
			public Int64 DepfWiseFormId
			{
				get { return _DepfWiseFormId; }
				set { _DepfWiseFormId = value; }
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
			private Int64? _UpdateBy;
			public Int64? UpdateBy
			{
				get { return _UpdateBy; }
				set { _UpdateBy = value; }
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
				return "Securities.UsersAction";
			}
			#endregion
			#region Table Parameter list Old 
			

			#endregion
			#region Table Parameter list 
			public override object[] SetParm()
			{
				object[] arr = { };
				if (this.SetAdded)
				{
					arr = new object[] { new Dictionary<String, object> { { "Id", _Id }, { "UserCode", _UserCode }, { "FormId", _FormId }, { "ActionId", _ActionId }, { "Authorize", _Authorize }, { "DeptId", _DeptId }, { "DepfWiseFormId", _DepfWiseFormId }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate }, { "UpdateBy", _UpdateBy }, { "UpdatedDate", _UpdatedDate } } };
					this.SpName = "[Securities].[spSaveUsersAction]";
				}
				else if (this.SetUpdated)
				{
					arr = new object[] { new Dictionary<String, object> { { "Id", _Id }, { "UserCode", _UserCode }, { "FormId", _FormId }, { "ActionId", _ActionId }, { "Authorize", _Authorize }, { "DeptId", _DeptId }, { "DepfWiseFormId", _DepfWiseFormId }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate }, { "UpdateBy", _UpdateBy }, { "UpdatedDate", _UpdatedDate } } };
					this.SpName = "[Securities].[spUpdateUsersAction]";
				}
				else if (this.SetDeleted)
				{
					arr = new object[] { new Dictionary<String, object> { { "Id", _Id } } };
					this.SpName = "[Securities].[spDeleteUsersAction]";
				}
				return arr;
			}

			#endregion
			#region Table Parameter Mapping 
			public override object MapParameter(IDataReader reader)
			{
				return new UsersAction
				{
					_Id = reader.GetInt64("Id"),
					_UserCode = reader.GetToString("UserCode"),
					_FormId = reader.GetInt64("FormId"),
					_ActionId = reader.GetInt64("ActionId"),
					_Authorize = reader.GetBoolean("Authorize"),
					_DeptId = reader.GetInt64("DeptId"),
					_DepfWiseFormId = reader.GetInt64("DepfWiseFormId"),
					_AddedBy = reader.GetInt64("AddedBy"),
					_AddedDate = reader.GetDateTime("AddedDate"),
					_UpdateBy = reader.GetInt64("UpdateBy"),
					_UpdatedDate = reader.GetDateTime("UpdatedDate"),
				};
			}
			#endregion 	}
		}

	}
}
