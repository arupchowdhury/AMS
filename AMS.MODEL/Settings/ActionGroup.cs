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
	public class ActionGroup : BaseClass
	{
		#region Properties 
		private Int64 _AGId;
		public Int64 AGId
		{
			get { return _AGId; }
			set { _AGId = value; }
		}
		[MaxLength(50)]
		private string _ActionGroupName;
		public string ActionGroupName
		{
			get { return _ActionGroupName; }
			set { _ActionGroupName = value; }
		}
		[MaxLength(50)]
		private string _DisplayName;
		public string DisplayName
		{
			get { return _DisplayName; }
			set { _DisplayName = value; }
		}

		#endregion
		#region Table Information 
		public override string TableName()
		{
			return "Settings.ActionGroup";
		}
		#endregion
		#region Table Parameter list Old 
		public override object[] SetParameter()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { _AGId, _ActionGroupName, _DisplayName };
				this.SpName = "[Settings].[spSaveActionGroup]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { _AGId, _ActionGroupName, _DisplayName };
				this.SpName = "[Settings].[spUpdateActionGroup]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { _AGId };
				this.SpName = "[Settings].[spDeleteActionGroup]";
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
				arr = new object[] { new Dictionary<String, object> { { "AGId", _AGId }, { "ActionGroupName", _ActionGroupName }, { "DisplayName", _DisplayName } } };
				this.SpName = "[Settings].[spSaveActionGroup]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "AGId", _AGId }, { "ActionGroupName", _ActionGroupName }, { "DisplayName", _DisplayName } } };
				this.SpName = "[Settings].[spUpdateActionGroup]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "AGId", _AGId } } };
				this.SpName = "[Settings].[spDeleteActionGroup]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new ActionGroup
			{
				_AGId = reader.GetInt64("AGId"),
				_ActionGroupName = reader.GetToString("ActionGroupName"),
				_DisplayName = reader.GetToString("DisplayName"),
			};
		}
		#endregion 	
	}
}
