using BGW.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.MODEL.Securities
{
	public class ActionList : BaseClass
	{
		private Int64 _ActionId;
		public Int64 ActionId
		{
			get { return _ActionId; }
			set { _ActionId = value; }
		}
		private string _ActionName;
		public string ActionName
		{
			get { return _ActionName; }
			set { _ActionName = value; }
		}
		private string _ControllerName;
		public string ControllerName
		{
			get { return _ControllerName; }
			set { _ControllerName = value; }
		}
		private string _DisplayName;
		public string DisplayName
		{
			get { return _DisplayName; }
			set { _DisplayName = value; }
		}
		private string _DisplayAction;
		public string DisplayAction
		{
			get { return _DisplayAction; }
			set { _DisplayAction = value; }
		}
		private bool _IsForm;
		public bool IsForm
		{
			get { return _IsForm; }
			set { _IsForm = value; }
		}
		private Int64 _FormId;
		public Int64 FormId
		{
			get { return _FormId; }
			set { _FormId = value; }
		}
		private Int64 _ParentId;
		public Int64 ParentId
		{
			get { return _ParentId; }
			set { _ParentId = value; }
		}
		private Int64 _ModuleId;
		public Int64 ModuleId
		{
			get { return _ModuleId; }
			set { _ModuleId = value; }
		}
		private bool _IsActive;
		public bool IsActive
		{
			get { return _IsActive; }
			set { _IsActive = value; }
		}
		private bool _IsVisible;
		public bool IsVisible
		{
			get { return _IsVisible; }
			set { _IsVisible = value; }
		}
		private string _FormName;
		public string FormName
		{
			get { return _FormName; }
			set { _FormName = value; }
		}		
		private Int64 _DeptId;
		public Int64 DeptId
		{
			get { return _DeptId; }
			set { _DeptId = value; }
		}

		public override string TableName()
		{
			return "Securities.ActionList";
		}
		public override object[] SetParameter()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { _ActionId, _ActionName, _ControllerName, _DisplayName, _DisplayAction, _IsForm, _FormId, _ParentId, _ModuleId, _IsActive, _IsVisible, _FormName };
				this.SpName = "[Securities].[spSaveActionList]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { _ActionId, _ActionName, _ControllerName, _DisplayName, _DisplayAction, _IsForm, _FormId, _ParentId, _ModuleId, _IsActive, _IsVisible, _FormName };
				this.SpName = "[Securities].[spUpdateActionList]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { _ActionId };
				this.SpName = "[Securities].[spDeleteActionList]";
			}
			return arr;
		}
		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "ActionId", _ActionId }, { "ActionName", _ActionName }, { "ControllerName", _ControllerName }, { "DisplayName", _DisplayName }, { "DisplayAction", _DisplayAction }, { "IsForm", _IsForm }, { "FormId", _FormId }, { "ParentId", _ParentId }, { "ModuleId", _ModuleId }, { "IsActive", _IsActive }, { "IsVisible", _IsVisible }, { "FormName", _FormName },{ "DeptId", _DeptId } } };
				this.SpName = "[Securities].[spSaveActionList]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "ActionId", _ActionId }, { "ActionName", _ActionName }, { "ControllerName", _ControllerName }, { "DisplayName", _DisplayName }, { "DisplayAction", _DisplayAction }, { "IsForm", _IsForm }, { "FormId", _FormId }, { "ParentId", _ParentId }, { "ModuleId", _ModuleId }, { "IsActive", _IsActive }, { "IsVisible", _IsVisible }, { "FormName", _FormName }, { "DeptId", _DeptId } } };
				this.SpName = "[Securities].[spUpdateActionList]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "ActionId", _ActionId } } };
				this.SpName = "[Securities].[spDeleteActionList]";
			}
			return arr;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new ActionList
			{
				_ActionId = reader.GetInt64("ActionId"),
				_ActionName = reader.GetToString("ActionName"),
				_ControllerName = reader.GetToString("ControllerName"),
				_DisplayName = reader.GetToString("DisplayName"),
				_DisplayAction = reader.GetToString("DisplayAction"),
				_IsForm = reader.GetBoolean("IsForm"),
				_FormId = reader.GetInt64("FormId"),
				_ParentId = reader.GetInt64("ParentId"),
				_ModuleId = reader.GetInt64("ModuleId"),
				_IsActive = reader.GetBoolean("IsActive"),
				_IsVisible = reader.GetBoolean("IsVisible"),
				_FormName = reader.GetToString("FormName"),
				_DeptId=reader.GetInt64("DeptId")
			};
		}
	}
}
