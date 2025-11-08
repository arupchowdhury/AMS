using BGW.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AMS.MODEL.Settings
{
	public class ApprovalGroup : BaseClass
	{
		#region Properties 
		private Int64 _GroupCode;
		public Int64 GroupCode
		{
			get { return _GroupCode; }
			set { _GroupCode = value; }
		}
		[MaxLength(15)]
		private string _GroupName;
		public string GroupName
		{
			get { return _GroupName; }
			set { _GroupName = value; }
		}
		private bool _Confidencial;
		public bool Confidencial
		{
			get { return _Confidencial; }
			set { _Confidencial = value; }
		}
		[MaxLength(20)]
		private string _Icon;
		public string Icon
		{
			get { return _Icon; }
			set { _Icon = value; }
		}
		#endregion
		#region Table Information 
		public override string TableName()
		{
			return "Settings.ApprovalGroup";
		}
		#endregion
		#region Table Parameter list Old 
		public override object[] SetParameter()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { _GroupCode, _GroupName, _Confidencial, _Icon };
				this.SpName = "[Settings].[spSaveApprovalGroup]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { _GroupCode, _GroupName, _Confidencial, _Icon };
				this.SpName = "[Settings].[spUpdateApprovalGroup]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { _GroupCode };
				this.SpName = "[Settings].[spDeleteApprovalGroup]";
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
				arr = new object[] { new Dictionary<String, object> { { "GroupCode", _GroupCode }, { "GroupName", _GroupName }, { "Confidencial", _Confidencial }, { "Icon", _Icon } } };
				this.SpName = "[Settings].[spSaveApprovalGroup]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "GroupCode", _GroupCode }, { "GroupName", _GroupName }, { "Confidencial", _Confidencial }, { "Icon", _Icon } } };
				this.SpName = "[Settings].[spUpdateApprovalGroup]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "GroupCode", _GroupCode } } };
				this.SpName = "[Settings].[spDeleteApprovalGroup]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new ApprovalGroup
			{
				_GroupCode = reader.GetInt64("GroupCode"),
				_GroupName = reader.GetToString("GroupName"),
				_Confidencial = reader.GetBoolean("Confidencial"),
				_Icon = reader.GetToString("Icon"),
			};
		}
		#endregion 	
	}
}
