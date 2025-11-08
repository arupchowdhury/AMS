using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AMS.MODEL.Securities
{
	public class ActionPermission : BaseClass
	{
		#region Properties 
		private Int64? _SI;
		public Int64? SI
		{
			get { return _SI; }
			set { _SI = value; }
		}
		private Int64 _RefUserCode;
		public Int64 RefUserCode
		{
			get { return _RefUserCode; }
			set { _RefUserCode = value; }
		}
		private Int64 _RefActionCode;
		public Int64 RefActionCode
		{
			get { return _RefActionCode; }
			set { _RefActionCode = value; }
		}
		private bool _IsAuthorize;
		public bool IsAuthorize
		{
			get { return _IsAuthorize; }
			set { _IsAuthorize = value; }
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
		private Int64? _ModifiedBy;
		public Int64? ModifiedBy
		{
			get { return _ModifiedBy; }
			set { _ModifiedBy = value; }
		}
		private DateTime? _ModifiedDate;
		public DateTime? ModifiedDate
		{
			get { return _ModifiedDate; }
			set { _ModifiedDate = value; }
		}
		private Int32 _Seq;
		public Int32 Seq
		{
			get { return _Seq; }
			set { _Seq = value; }
		}

		#endregion
		#region Table Information 
		public override string TableName()
		{
			return "Securities.ActionPermission";
		}
		#endregion		
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new ActionPermission
			{
				_SI = reader.GetInt64("SI"),
				_RefUserCode = reader.GetInt64("RefUserCode"),
				_RefActionCode = reader.GetInt64("RefActionCode"),
				_IsAuthorize = reader.GetBoolean("IsAuthorize"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_ModifiedBy = reader.GetInt64("ModifiedBy"),
				_ModifiedDate = reader.GetDateTime("ModifiedDate"),
				_Seq=reader.GetInt32("Seq")
			};
		}
		#endregion	
	}
}