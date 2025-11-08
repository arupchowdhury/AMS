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
	public class ApprovalSettings : BaseClass
	{
		#region Properties 
		private Int64? _Id;
		public Int64? Id
		{
			get { return _Id; }
			set { _Id = value; }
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
			return "Settings.ApprovalSettings";
		}
		#endregion

		#region Table Parameter list 
		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "Id", _Id }, { "DFId", _DFId }, { "AStageId", _AStageId }, { "CardCode", _CardCode }, { "Sequence", _Sequence }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Settings].[spSaveApprovalSettings]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "Id", _Id }, { "DFId", _DFId }, { "AStageId", _AStageId }, { "CardCode", _CardCode }, { "Sequence", _Sequence }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Settings].[spUpdateApprovalSettings]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "Id", _Id } } };
				this.SpName = "[Settings].[spDeleteApprovalSettings]";
			}
			return arr;
		}

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new ApprovalSettings
			{
				_Id = reader.GetInt64("Id"),
				_DFId = reader.GetInt64("DFId"),
				_AStageId = reader.GetInt64("AStageId"),
				_CardCode = reader.GetToString("CardCode"),
				_Sequence = reader.GetInt32("Sequence"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_UpdatedBy = reader.GetInt64("UpdatedBy"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
			};
		}
		#endregion
	}
}
