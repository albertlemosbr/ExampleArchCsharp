// using Lojistas.Common.Domain.Base;
// using System.ComponentModel.DataAnnotations;
// using Microsoft.EntityFrameworkCore;
// using System;
// using ExclusiveApi.Domain.Entities.UserContext;
// using System.Xml.Serialization;
// using System.ComponentModel.DataAnnotations.Schema;

// public class UserInvoice : Auditable
// {
// 	public int Id { get; set; }

// 	[Required]
// 	[MaxLength(14)]
// 	public string Username { get; set; }

// 	[Required]
// 	[MaxLength(14)]
// 	public string Cnpj { get; set; }

// 	[Required]
// 	[Range(1, 12)]
// 	public int Month { get; set; }

// 	[Required]
// 	public int Year { get; set; }

// 	[Required]
// 	[Precision(18, 2)]
// 	public decimal TotalInvoicedAmount { get; set; }

// 	[Required]
// 	[ForeignKey("User")]
// 	public int UserId { get; set; }

// 	[Required]
// 	public InvoiceStatus Status { get; set; }

// 	[Required]
// 	public Guid InvoiceToken { get; set; }

// 	public DateTime? UpdatedAt { get; set; }


// 	public UserInvoice() { }

// 	public UserInvoice(string username, int month, int year, decimal totalInvoicedAmount, int userId, string cnpj, Guid invoiceToken)
// 	{
// 		Username = username;
// 		Month = month;
// 		Year = year;
// 		TotalInvoicedAmount = totalInvoicedAmount;
// 		UserId = userId;
// 		Status = InvoiceStatus.Pending;
// 		Cnpj = cnpj;
// 		InvoiceToken = invoiceToken;
// 	}

// 	public void ApproveInvoice()
// 	{
// 		Status = InvoiceStatus.Approved;
// 	}

// 	public void RejectInvoice()
// 	{
// 		Status = InvoiceStatus.Rejected;
// 	}
// }

// public enum InvoiceStatus
// {
// 	Pending,
// 	Approved,
// 	Rejected
// }