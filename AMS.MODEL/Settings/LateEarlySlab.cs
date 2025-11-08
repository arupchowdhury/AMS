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
	public class LateEarlySlab : BaseClass
	{
		#region Properties 
		private Int64? _Id;
		public Int64? Id
		{
			get { return _Id; }
			set { _Id = value; }
		}
		[MaxLength(50)]
		private string _LateF;
		public string LateF
		{
			get { return _LateF; }
			set { _LateF = value; }
		}
		[MaxLength(50)]
		private string _LateT;
		public string LateT
		{
			get { return _LateT; }
			set { _LateT = value; }
		}
		private Decimal? _LateDuration;
		public Decimal? LateDuration
		{
			get { return _LateDuration; }
			set { _LateDuration = value; }
		}
		[MaxLength(50)]
		private string _EarlyF;
		public string EarlyF
		{
			get { return _EarlyF; }
			set { _EarlyF = value; }
		}
		[MaxLength(50)]
		private string _EarlyT;
		public string EarlyT
		{
			get { return _EarlyT; }
			set { _EarlyT = value; }
		}
		private Decimal? _EarlyDuration;
		public Decimal? EarlyDuration
		{
			get { return _EarlyDuration; }
			set { _EarlyDuration = value; }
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
			return "Settings.LateEarlySlab";
		}
		#endregion		
		#region Table Parameter Mapping 
		public override object MapParameter(IDataReader reader)
		{
			return new LateEarlySlab
			{
				_Id = reader.GetInt64("Id"),
				_LateF = reader.GetToString("LateF"),
				_LateT = reader.GetToString("LateT"),
				_LateDuration = reader.GetDecimal("LateDuration"),
				_EarlyF = reader.GetToString("EarlyF"),
				_EarlyT = reader.GetToString("EarlyT"),
				_EarlyDuration = reader.GetDecimal("EarlyDuration"),
				_AddedBy = reader.GetInt64("AddedBy"),
				_AddedDate = reader.GetDateTime("AddedDate"),
				_UpdatedBy = reader.GetInt64("UpdatedBy"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
			};
		}
		#endregion 	
	}
}
