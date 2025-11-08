using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.Securities
{
	public class Module : BaseClass
	{
		private Int64? _ModuleId;
		public Int64? ModuleId
		{
			get { return _ModuleId; }
			set { _ModuleId = value; }
		}
		private string _ModuleName;
		public string ModuleName
		{
			get { return _ModuleName; }
			set { _ModuleName = value; }
		}
		private Int32? _AuthorizationGroup;
		public Int32? AuthorizationGroup
		{
			get { return _AuthorizationGroup; }
			set { _AuthorizationGroup = value; }
		}
		private string _DisplayName;
		public string DisplayName
		{
			get { return _DisplayName; }
			set { _DisplayName = value; }
		}
		private string _IconName;
		public string IconName
		{
			get { return _IconName; }
			set { _IconName = value; }
		}
		public override string TableName()
		{
			return "Securities.Module";
		}
		public override object[] SetParameter()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { _ModuleId, _ModuleName, _AuthorizationGroup, _DisplayName, _IconName };
				this.SpName = "[Securities].[spSaveModule]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { _ModuleId, _ModuleName, _AuthorizationGroup, _DisplayName, _IconName };
				this.SpName = "[Securities].[spUpdateModule]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { _ModuleId };
				this.SpName = "[Securities].[spDeleteModule]";
			}
			return arr;
		}
		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "ModuleId", _ModuleId }, { "ModuleName", _ModuleName }, { "AuthorizationGroup", _AuthorizationGroup }, { "DisplayName", _DisplayName }, { "IconName", _IconName } } };
				this.SpName = "[Securities].[spSaveModule]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "ModuleId", _ModuleId }, { "ModuleName", _ModuleName }, { "AuthorizationGroup", _AuthorizationGroup }, { "DisplayName", _DisplayName }, { "IconName", _IconName } } };
				this.SpName = "[Securities].[spUpdateModule]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "ModuleId", _ModuleId } } };
				this.SpName = "[Securities].[spDeleteModule]";
			}
			return arr;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new Module
			{
				_ModuleId = reader.GetInt64("ModuleId"),
				_ModuleName = reader.GetToString("ModuleName"),
				_AuthorizationGroup = reader.GetInt32("AuthorizationGroup"),
				_DisplayName = reader.GetToString("DisplayName"),
				_IconName = reader.GetToString("IconName"),
			};
		}
	}
}
