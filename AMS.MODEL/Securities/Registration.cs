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
	public class Registration : BaseClass
	{
		private Int64? _Id;
		public Int64? Id
        {
			get { return _Id; }
			set { _Id = value; }
        }
		private string _CardCode;
		[Required]
		public string CardCode
		{
			get { return _CardCode; }
			set { _CardCode = value; }
		}
		private Int64 _Dept;
		[Required]
		public Int64 Dept
		{
			get { return _Dept; }
			set { _Dept = value; }
		}
		private string _Email;
		[Required]
		public string Email
		{
			get { return _Email; }
			set { _Email = value; }
		}
		private string _ParentCode;
		public string ParentCode
		{
			get { return _ParentCode; }
			set { _ParentCode = value; }
		}
		private Int32 _UserType;
		public Int32 UserType
		{
			get { return _UserType; }
			set { _UserType = value; }
		}
		private string _Password;
		[Required]
		public string Password
		{
			get { return _Password; }
			set { _Password = value; }
		}
		private string _ConfirmPassword;
		[Required]
		public string ConfirmPassword
		{
			get { return _ConfirmPassword; }
			set { _ConfirmPassword = value; }
		}
		private string _CreatedBy;
		public string CreatedBy
		{
			get { return _CreatedBy; }
			set { _CreatedBy = value; }
		}
		private DateTime? _CreatedDate;
		public DateTime? CreatedDate
		{
			get { return _CreatedDate; }
			set { _CreatedDate = value; }
		}
		private string _UpdatedBy;
		public string UpdatedBy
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


		public override string TableName()
		{
			return "Securities.Registration";
		}

		public override object[] SetParm()
		{
			object[] arr = { };
			if (this.SetAdded)
			{
				arr = new object[] { new Dictionary<String, object> { { "CardCode", _CardCode }, { "Dept", _Dept }, { "Email", _Email }, { "ParentCode", _ParentCode }, { "UserType", _UserType }, { "Password", _Password }, { "ConfirmPassword", _ConfirmPassword}, { "CreatedBy", _CreatedBy }, { "CreatedDate", _CreatedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Securities].[spSaveRegistration]";
			}
			else if (this.SetUpdated)
			{
				arr = new object[] { new Dictionary<String, object> { { "CardCode", _CardCode }, { "Dept", _Dept }, { "Email", _Email }, { "ParentCode", _ParentCode }, { "UserType", _UserType }, { "Password", _Password }, { "ConfirmPassword", _ConfirmPassword }, { "CreatedBy", _CreatedBy }, { "CreatedDate", _CreatedDate }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate } } };
				this.SpName = "[Securities].[spUpdateRegistration]";
			}
			else if (this.SetDeleted)
			{
				arr = new object[] { new Dictionary<String, object> { { "CardCode", _CardCode } } };
				this.SpName = "[Securities].[spDeleteRegistration]";
			}
			return arr;
		}
		public override object MapParameter(IDataReader reader)
		{
			return new Registration
			{
				_CardCode = reader.GetToString("CardCode"),
				_Dept = reader.GetInt64("Dept"),
				_Email = reader.GetToString("Email"),
				_ParentCode = reader.GetToString("ParentCode"),
				_UserType = reader.GetInt32("UserType"),
				_Password=reader.GetToString("Password"),
				_ConfirmPassword=reader.GetToString("ConfirmPassword"),
				_CreatedBy = reader.GetToString("CreatedBy"),
				_CreatedDate = reader.GetDateTime("CreatedDate"),
				_UpdatedBy = reader.GetToString("UpdatedBy"),
				_UpdatedDate = reader.GetDateTime("UpdatedDate"),
			};
		}
	}
}
