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
	public class FormList : BaseClass
	{
		#region Properties 
		private Int64 _FormId;
		public Int64 FormId
		{
			get { return _FormId; }
			set { _FormId = value; }
		}
		[MaxLength(20)]
		private string _FormName;
		public string FormName
		{
			get { return _FormName; }
			set { _FormName = value; }
		}
		private Int64 _FormGorup;
		public Int64 FormGorup
		{
			get { return _FormGorup; }
			set { _FormGorup = value; }
		}
		private bool _Confidencial;
		public bool Confidencial
		{
			get { return _Confidencial; }
			set { _Confidencial = value; }
		}

		#endregion
		#region Table Information 
		public override string TableName()
		{
			return "Settings.FormList";
		}
		#endregion
		#region Table Parameter list Old 
		

		#endregion
		#region Table Parameter list 
		

		#endregion
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new FormList
			{
				_FormId = reader.GetInt64("FormId"),
				_FormName = reader.GetToString("FormName"),
				_FormGorup = reader.GetInt64("FormGorup"),
				_Confidencial = reader.GetBoolean("Confidencial"),
			};
		}
		#endregion 	
	}
}
